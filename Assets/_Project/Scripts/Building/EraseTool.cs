using HouseBuilder.Commands;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Removes one element per left click. The wall under the crosshair is highlighted red.
    /// A window or a door turns back into a solid wall; a solid wall is removed.
    /// </summary>
    public class EraseTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;
        [SerializeField] private Renderer _highlight;
        [SerializeField] private Color _color = new Color(0.95f, 0.25f, 0.2f, 0.45f);
        [SerializeField] private float _maxDistance = 20f;

        // The highlight is slightly bigger than the wall, so it shows over it.
        private const float HighlightGrow = 0.04f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // The click that captures the mouse must not erase anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => "Gumka";

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null && _highlight != null;
            if (!_isValid)
            {
                Debug.LogError("EraseTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColorId, _color);
            _highlight.SetPropertyBlock(block);
            _highlight.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (!_isValid)
            {
                enabled = false;
            }
        }

        private void OnDisable()
        {
            // When the scene unloads, the highlight may already be destroyed.
            if (_isValid && _highlight != null)
            {
                _highlight.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            int floorIndex = _cursor.ActiveFloor;
            FloorData floor = _controller.Building.GetFloor(floorIndex);
            bool hasWall = WallPicker.TryPick(_camera, _cursor, floor, _maxDistance, out WallData wall);

            if (hasWall && _cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(EraseCommand(floorIndex, wall));
                hasWall = WallPicker.TryPick(_camera, _cursor, floor, _maxDistance, out wall);
            }

            UpdateHighlight(hasWall, wall, floorIndex);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private static ICommand EraseCommand(int floor, WallData wall)
        {
            return wall.Module == WallModule.Solid
                ? new RemoveWallCommand(floor, wall.Edge)
                : new PlaceWallCommand(floor, new WallData(wall.Edge, WallModule.Solid, exterior: wall.Exterior));
        }

        private void UpdateHighlight(bool visible, WallData wall, int floor)
        {
            _highlight.gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            float baseHeight = GridMath.FloorElevation(floor);
            Transform t = _highlight.transform;
            t.SetPositionAndRotation(
                GridMath.EdgeCenter(wall.Edge, baseHeight + GridSettings.WallHeight / 2f),
                GridMath.EdgeRotation(wall.Edge));
            t.localScale = new Vector3(GridSettings.CellSize + HighlightGrow, GridSettings.WallHeight + HighlightGrow,
                GridSettings.WallThickness + HighlightGrow);
        }
    }
}
