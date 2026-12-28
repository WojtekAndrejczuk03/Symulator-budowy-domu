using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Removes one element per left click. The wall under the crosshair is highlighted red.
    /// A window or a door turns back into a solid wall; a solid wall, stairs, a roof or a fence module are removed.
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
        private static readonly Vector3 ScreenCenter = new Vector3(0.5f, 0.5f, 0f);

        // The click that captures the mouse must not erase anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => "Gumka";
        public string Hint => "Kliknij element, żeby go usunąć   ·   cofnij [Ctrl+Z]";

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
            if (TryPickPart(floorIndex, out Bounds part, out ICommand erasePart))
            {
                bool erased = _cursorWasLocked && mouse.leftButton.wasPressedThisFrame
                              && _controller.Commands.Execute(erasePart);
                HighlightPart(part, !erased);
                return;
            }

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

        // Elements with their own scene object, unlike walls, which share one mesh per storey.
        private bool TryPickPart(int floor, out Bounds part, out ICommand erase)
        {
            part = default;
            erase = null;
            if (!Physics.Raycast(_camera.ViewportPointToRay(ScreenCenter), out RaycastHit hit, _maxDistance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            Collider hitPart = hit.collider;
            part = hitPart.bounds;
            if (hitPart.TryGetComponent(out StairsPart stairs) && stairs.Floor == floor)
            {
                erase = new RemoveStairsCommand(floor, stairs.Stairs);
            }
            else if (hitPart.TryGetComponent(out RoofPart roof) && roof.Floor == floor)
            {
                erase = new RemoveRoofCommand(floor, roof.Roof.Anchor);
            }
            else if (floor == 0 && hitPart.GetComponentInParent<FencePart>() is FencePart fence && fence != null)
            {
                // The gate has a collider per post and one on the leaf; the whole module is highlighted.
                part = fence.Bounds;
                erase = new RemoveFenceCommand(fence.Fence.Edge);
            }

            return erase != null;
        }

        // Elements are turned by multiples of 90 degrees, so the axis-aligned bounds fit them exactly.
        private void HighlightPart(Bounds bounds, bool visible)
        {
            _highlight.gameObject.SetActive(visible);
            _highlight.transform.SetPositionAndRotation(bounds.center, Quaternion.identity);
            _highlight.transform.localScale = bounds.size + Vector3.one * HighlightGrow;
        }

        private static ICommand EraseCommand(int floor, WallData wall)
        {
            return wall.Module == WallModule.Solid
                ? new RemoveWallCommand(floor, wall.Edge)
                : new PlaceWallCommand(floor, new WallData(wall.Edge, WallModule.Solid, exterior: wall.Exterior,
                    finish: wall.Finish));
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
