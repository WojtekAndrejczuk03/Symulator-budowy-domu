using HouseBuilder.Commands;
using HouseBuilder.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Draws the foundation with rectangles: the first left click picks one corner,
    /// the second click the opposite corner. Ctrl on the second click subtracts the
    /// rectangle instead of adding it. Right click or Esc cancels.
    /// </summary>
    public class FoundationTool : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;

        [Header("Preview")]
        [SerializeField] private Renderer _preview;
        [SerializeField] private TMP_Text _dimensionsLabel;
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

        // The click that captures the mouse must not start a rectangle, so clicks count
        // only if the mouse was already captured in the previous frame.
        private bool _cursorWasLocked;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
            SetPreviewVisible(false);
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
        }

        private void Commit(bool subtract)
        {
            CellRect rect = CellRect.FromCorners(_start, _end);
            ICommand command = subtract
                ? new RemoveCellsCommand(_floor, rect.Cells())
                : (ICommand)new AddCellsCommand(_floor, rect.Cells());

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
        }

        private void SetPreviewVisible(bool visible)
        {
            _preview.gameObject.SetActive(visible);
            _dimensionsLabel.gameObject.SetActive(visible);
        }
    }
}
