using System.Collections.Generic;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Base of the tools that draw along grid edges: the first left click picks a grid vertex, the next
    /// click the end of a straight line along X or Z. The preview shows the edges that will be built on
    /// green, the rest of the line red. After a line is built the next one starts at its end, so lines
    /// can be drawn as a chain. Right click or Esc ends the chain.
    /// A tool can also work on a single edge, placed with one click (<see cref="PlacesSingleEdge"/>).
    /// </summary>
    public abstract class LineTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;

        [Header("Preview")]
        [SerializeField] private Renderer _segmentTemplate;
        [SerializeField] private TMP_Text _lengthLabel;
        [SerializeField] private Color _validColor = new Color(0.25f, 0.85f, 0.35f, 0.45f);
        [SerializeField] private Color _invalidColor = new Color(0.95f, 0.25f, 0.2f, 0.45f);
        [SerializeField] private float _labelHeight = 0.4f;

        // The preview is slightly bigger than the element, so it shows over an existing one.
        private const float PreviewGrow = 0.04f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private readonly List<Renderer> _segments = new List<Renderer>();
        private MaterialPropertyBlock _validBlock;
        private MaterialPropertyBlock _invalidBlock;

        private bool _isDrawing;
        private int _floor;
        private Vector2Int _start;
        private WallLine _line;

        // The click that captures the mouse must not start a line (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public abstract string DisplayName { get; }
        public bool IsDrawing => _isDrawing;

        protected BuildingData Building => _controller.Building;
        protected int ActiveFloor => _cursor.ActiveFloor;

        /// <summary>Height of the built element in meters.</summary>
        protected abstract float ElementHeight { get; }

        /// <summary>Thickness of the built element in meters.</summary>
        protected abstract float ElementThickness { get; }

        /// <summary>Height at which the element stands on a storey.</summary>
        protected abstract float BaseHeight(int floor);

        protected abstract bool CanPlace(int floor, EdgeId edge);

        protected abstract ICommand CreateCommand(int floor, IEnumerable<EdgeId> edges);

        /// <summary>True if one click places one element on the nearest edge instead of starting a line.</summary>
        protected virtual bool PlacesSingleEdge => false;

        protected virtual bool WorksOnFloor(int floor) => true;

        /// <summary>Text shown at the cursor before a line is started; null for none.</summary>
        protected virtual string Hint => null;

        /// <summary>Called every frame, before the mouse is handled.</summary>
        protected virtual void HandleKeys(Keyboard keyboard)
        {
        }

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null
                       && _segmentTemplate != null && _lengthLabel != null;
            if (!_isValid)
            {
                Debug.LogError($"{GetType().Name}: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            _validBlock = new MaterialPropertyBlock();
            _validBlock.SetColor(BaseColorId, _validColor);
            _invalidBlock = new MaterialPropertyBlock();
            _invalidBlock.SetColor(BaseColorId, _invalidColor);

            _segments.Add(_segmentTemplate);
            HidePreview();
        }

        private void OnEnable()
        {
            if (!_isValid)
            {
                enabled = false;
            }
        }

        // Switching tools or leaving build mode drops an unfinished line.
        private void OnDisable()
        {
            if (_isValid)
            {
                _isDrawing = false;
                HidePreview();
            }
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null || keyboard == null)
            {
                return;
            }

            HandleKeys(keyboard);
            if (!WorksOnFloor(_cursor.ActiveFloor))
            {
                HidePreview();
                if (_cursor.HasTarget)
                {
                    ShowHint(_cursor.HitPoint);
                }

                return;
            }

            if (PlacesSingleEdge)
            {
                UpdateSingleEdge(mouse);
                return;
            }

            Vector2Int vertex = GridMath.NearestVertex(_cursor.HitPoint);
            bool hasTarget = _cursor.HasTarget && GridMath.IsVertexInsidePlot(vertex);

            if (_isDrawing && (mouse.rightButton.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
            {
                _isDrawing = false;
            }
            else if (_cursorWasLocked && hasTarget && mouse.leftButton.wasPressedThisFrame)
            {
                if (_isDrawing) Commit();
                else Begin(vertex);
            }

            if (_isDrawing && hasTarget)
            {
                _line = WallLine.Between(_start, vertex);
            }

            UpdatePreview(hasTarget, vertex);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private void UpdateSingleEdge(Mouse mouse)
        {
            _isDrawing = false;
            HidePreview();
            if (!_cursor.HasTarget)
            {
                return;
            }

            int floor = _cursor.ActiveFloor;
            EdgeId edge = _cursor.Edge;
            if (_cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(CreateCommand(floor, new[] { edge }));
            }

            ShowSegment(0, floor, edge);
            ShowHint(GridMath.EdgeCenter(edge, BaseHeight(floor) + ElementHeight));
        }

        private void Begin(Vector2Int vertex)
        {
            _isDrawing = true;
            _floor = _cursor.ActiveFloor;
            _start = vertex;
            _line = WallLine.Between(vertex, vertex);
        }

        private void Commit()
        {
            // A line that places nothing is not an undo step; the line stays so it can be corrected.
            if (_controller.Commands.Execute(CreateCommand(_floor, _line.Edges())))
            {
                _start = _line.End;
                _line = WallLine.Between(_start, _start);
            }
        }

        private void UpdatePreview(bool hasTarget, Vector2Int vertex)
        {
            if (!_isDrawing)
            {
                HidePreview();
                if (hasTarget)
                {
                    ShowVertexMarker(vertex);
                    ShowHint(GridMath.VertexPosition(vertex, BaseHeight(_cursor.ActiveFloor) + ElementHeight));
                }

                return;
            }

            int count = 0;
            foreach (EdgeId edge in _line.Edges())
            {
                ShowSegment(count++, _floor, edge);
            }

            if (count == 0)
            {
                // Before the cursor moves away from the start, show where the line begins.
                HidePreview();
                ShowVertexMarker(_start);
                return;
            }

            for (int i = count; i < _segments.Count; i++)
            {
                _segments[i].gameObject.SetActive(false);
            }

            Vector3 middle = (GridMath.VertexPosition(_line.Start, 0f) + GridMath.VertexPosition(_line.End, 0f)) / 2f;
            ShowLabel(middle + Vector3.up * (BaseHeight(_floor) + ElementHeight + _labelHeight),
                $"{_line.LengthMeters:0.##} m");
        }

        private void ShowSegment(int index, int floor, EdgeId edge)
        {
            Renderer segment = GetSegment(index);
            segment.transform.SetPositionAndRotation(
                GridMath.EdgeCenter(edge, BaseHeight(floor) + ElementHeight / 2f), GridMath.EdgeRotation(edge));
            segment.transform.localScale = new Vector3(GridSettings.CellSize, ElementHeight + PreviewGrow,
                ElementThickness + PreviewGrow);
            segment.SetPropertyBlock(CanPlace(floor, edge) ? _validBlock : _invalidBlock);
        }

        private void ShowHint(Vector3 position)
        {
            if (Hint != null)
            {
                ShowLabel(position + Vector3.up * _labelHeight, Hint);
            }
        }

        // A thin post at a vertex: where the next click will start or end the line.
        private void ShowVertexMarker(Vector2Int vertex)
        {
            int floor = _isDrawing ? _floor : _cursor.ActiveFloor;
            Renderer marker = GetSegment(0);
            marker.transform.SetPositionAndRotation(
                GridMath.VertexPosition(vertex, BaseHeight(floor) + ElementHeight / 2f), Quaternion.identity);
            float side = ElementThickness + PreviewGrow;
            marker.transform.localScale = new Vector3(side, ElementHeight + PreviewGrow, side);
            marker.SetPropertyBlock(_validBlock);
        }

        private void ShowLabel(Vector3 position, string text)
        {
            Transform label = _lengthLabel.transform;
            label.position = position;
            label.rotation = Quaternion.LookRotation(position - _camera.transform.position);
            _lengthLabel.text = text;
            _lengthLabel.gameObject.SetActive(true);
        }

        private Renderer GetSegment(int index)
        {
            while (_segments.Count <= index)
            {
                Renderer copy = Instantiate(_segmentTemplate, _segmentTemplate.transform.parent);
                copy.name = $"{_segmentTemplate.name} {_segments.Count}";
                _segments.Add(copy);
            }

            Renderer segment = _segments[index];
            segment.gameObject.SetActive(true);
            return segment;
        }

        private void HidePreview()
        {
            // When the scene unloads, the preview objects may already be destroyed.
            foreach (Renderer segment in _segments)
            {
                if (segment != null)
                {
                    segment.gameObject.SetActive(false);
                }
            }

            if (_lengthLabel != null)
            {
                _lengthLabel.gameObject.SetActive(false);
            }
        }
    }
}
