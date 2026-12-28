using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Draws the foundation with rectangles: the first left click picks one corner,
    /// the second click the opposite corner. Ctrl on the second click subtracts the
    /// rectangle instead of adding it. Right click or Esc cancels. While drawing, guide
    /// lines extend the edges of the existing footprint. The tool builds only the slab;
    /// walls come from the wall tool. On the upper storey it edits the ceiling slab, which can
    /// only cover cells of the storey below.
    /// </summary>
    public class FoundationTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;

        [Header("Preview")]
        [SerializeField] private Renderer _preview;
        [SerializeField] private TMP_Text _dimensionsLabel;
        [SerializeField] private GuideLinesView _guides;
        [SerializeField] private Color _addColor = new Color(0.25f, 0.85f, 0.35f, 0.45f);
        [SerializeField] private Color _removeColor = new Color(0.95f, 0.25f, 0.2f, 0.45f);
        [SerializeField] private float _labelHeight = 0.5f;

        // Above the cursor's cell highlight, below its edge highlight.
        private const float PreviewOffset = 0.03f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private MaterialPropertyBlock _propertyBlock;
        private bool _isDrawing;
        private int _floor;
        private Vector2Int _start;
        private Vector2Int _end;

        // Guides of the footprint on the floor being drawn; refreshed when the building changes.
        private GuideLines _guideLines;
        private bool _hasFootprint;
        private CellRect _footprintBounds;

        // The click that captures the mouse must not start a rectangle, so clicks count
        // only if the mouse was already captured in the previous frame.
        private bool _cursorWasLocked;

        // False if the scene misses references; the tool then stays off.
        private bool _isValid;

        public string DisplayName => "Fundament";
        public bool IsDrawing => _isDrawing;

        private void Awake()
        {
            _isValid = HasAllReferences();
            if (!_isValid)
            {
                enabled = false;
                return;
            }

            _propertyBlock = new MaterialPropertyBlock();
            SetPreviewVisible(false);
        }

        // A scene built by an older version of the scene builder may miss newer references.
        private bool HasAllReferences()
        {
            bool ok = _controller != null && _cursor != null && _camera != null
                      && _preview != null && _dimensionsLabel != null && _guides != null;
            if (!ok)
            {
                Debug.LogError("FoundationTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
            }

            return ok;
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            if (_isValid)
            {
                _controller.Building.BuildingChanged += OnBuildingChanged;
            }
        }

        private void OnEnable()
        {
            if (!_isValid)
            {
                enabled = false;
            }
        }

        // Switching tools or leaving build mode drops an unfinished rectangle.
        private void OnDisable()
        {
            if (_isValid)
            {
                Cancel();
                SetPreviewVisible(false);
            }
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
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

            bool subtract = keyboard.ctrlKey.isPressed;

            if (_isDrawing && (mouse.rightButton.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
            {
                Cancel();
            }
            else if (_cursorWasLocked && _cursor.HasTarget && mouse.leftButton.wasPressedThisFrame)
            {
                if (_isDrawing) Commit(subtract);
                else Begin();
            }

            if (_isDrawing && _cursor.HasTarget)
            {
                _end = _cursor.Cell;
            }

            UpdatePreview(subtract);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private void Begin()
        {
            _isDrawing = true;
            _floor = _cursor.ActiveFloor;
            _start = _cursor.Cell;
            _end = _start;
            RefreshGuides();
        }

        // Undo / redo while drawing changes the footprint the guides come from.
        private void OnBuildingChanged(int floor)
        {
            if (_isDrawing && floor == _floor)
            {
                RefreshGuides();
            }
        }

        private void RefreshGuides()
        {
            FloorData floor = _controller.Building.GetFloor(_floor);
            _guideLines = GuideLines.FromCells(floor.Cells);
            _hasFootprint = CellRect.TryGetBounds(floor.Cells, out _footprintBounds);
        }

        private void Commit(bool subtract)
        {
            CellRect rect = CellRect.FromCorners(_start, _end);
            ICommand command = subtract
                ? EditFootprintCommand.Remove(_floor, rect.Cells())
                : EditFootprintCommand.Add(_floor,
                    Storeys.SupportedCells(_controller.Building, _floor, rect.Cells()));

            _controller.Commands.Execute(command);
            _isDrawing = false;
        }

        private void Cancel()
        {
            _isDrawing = false;
        }

        private void UpdatePreview(bool subtract)
        {
            SetPreviewVisible(_isDrawing);
            if (!_isDrawing)
            {
                return;
            }

            CellRect rect = CellRect.FromCorners(_start, _end);
            float height = GridMath.FloorElevation(_floor) + PreviewOffset;

            Transform preview = _preview.transform;
            preview.position = rect.WorldCenter(height);
            preview.localScale = new Vector3(rect.WidthMeters, rect.DepthMeters, 1f);

            _propertyBlock.SetColor(BaseColorId, subtract ? _removeColor : _addColor);
            _preview.SetPropertyBlock(_propertyBlock);

            Transform label = _dimensionsLabel.transform;
            label.position = rect.WorldCenter(height + _labelHeight);
            label.rotation = Quaternion.LookRotation(label.position - _camera.transform.position);
            _dimensionsLabel.text = $"{rect.WidthMeters:0.##} × {rect.DepthMeters:0.##} m";

            if (_hasFootprint)
            {
                _guides.Show(_guideLines, _footprintBounds, rect, _floor);
            }
            else
            {
                _guides.Hide();
            }
        }

        private void SetPreviewVisible(bool visible)
        {
            // When the scene unloads, the preview objects may already be destroyed.
            if (_preview == null || _dimensionsLabel == null || _guides == null)
            {
                return;
            }

            _preview.gameObject.SetActive(visible);
            _dimensionsLabel.gameObject.SetActive(visible);
            if (!visible)
            {
                _guides.Hide();
            }
        }
    }
}
