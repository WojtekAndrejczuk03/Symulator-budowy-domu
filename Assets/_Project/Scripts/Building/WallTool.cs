using System.Collections.Generic;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Draws walls along grid edges: the first left click picks a grid vertex, the next click
    /// the end of a straight line along X or Z. Walls go only on empty edges next to the
    /// footprint; the preview shows them green, the rest of the line red. After a line is built
    /// the next one starts at its end, so walls can be drawn as a chain.
    /// Right click or Esc ends the chain.
    /// </summary>
    public class WallTool : MonoBehaviour, IBuildTool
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

        // The preview is slightly bigger than a wall, so it shows over an existing one.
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

        public string DisplayName => "Ściana";
        public bool IsDrawing => _isDrawing;

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null
                       && _segmentTemplate != null && _lengthLabel != null;
            if (!_isValid)
            {
                Debug.LogError("WallTool: brakuje referencji w scenie. Przebuduj scenę: " +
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
            if (_controller.Commands.Execute(new PlaceWallsCommand(_floor, _line.Edges())))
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
                }

                return;
            }

            FloorData floor = _controller.Building.GetFloor(_floor);
            float baseHeight = GridMath.FloorElevation(_floor);
            float thickness = GridSettings.WallThickness + PreviewGrow;
            var size = new Vector3(GridSettings.CellSize, GridSettings.WallHeight + PreviewGrow, thickness);

            int count = 0;
            foreach (EdgeId edge in _line.Edges())
            {
                Renderer segment = GetSegment(count++);
                Transform t = segment.transform;
                t.SetPositionAndRotation(
                    GridMath.EdgeCenter(edge, baseHeight + GridSettings.WallHeight / 2f),
                    GridMath.EdgeRotation(edge));
                t.localScale = size;
                segment.SetPropertyBlock(WallLine.CanPlaceWall(floor, edge) ? _validBlock : _invalidBlock);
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
            ShowLabel(middle + Vector3.up * (baseHeight + GridSettings.WallHeight + _labelHeight),
                $"{_line.LengthMeters:0.##} m");
        }

        // A thin post at a vertex: where the next click will start or end the line.
        private void ShowVertexMarker(Vector2Int vertex)
        {
            int floor = _isDrawing ? _floor : _cursor.ActiveFloor;
            float baseHeight = GridMath.FloorElevation(floor);
            Renderer marker = GetSegment(0);
            marker.transform.SetPositionAndRotation(
                GridMath.VertexPosition(vertex, baseHeight + GridSettings.WallHeight / 2f), Quaternion.identity);
            float side = GridSettings.WallThickness + PreviewGrow;
            marker.transform.localScale = new Vector3(side, GridSettings.WallHeight + PreviewGrow, side);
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
