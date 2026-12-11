using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Puts a window or a door into the wall under the crosshair (one tool component per module).
    /// Q / E switch the variant, R (doors only) cycles the hinge side and swing direction.
    /// A door shows a preview of its leaf in the open position, so the swing is visible before placing.
    /// </summary>
    public class OpeningTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;
        [SerializeField] private WallModule _module = WallModule.Window;

        [Header("Preview")]
        [SerializeField] private Renderer _highlight;
        [SerializeField] private MeshFilter _leafPreview;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _validColor = new Color(0.25f, 0.85f, 0.35f, 0.45f);
        [SerializeField] private float _maxDistance = 20f;
        [SerializeField] private float _labelHeight = 0.4f;

        // The highlight is slightly bigger than the wall, so it shows over it.
        private const float HighlightGrow = 0.04f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private int _variant;
        private int _orientation;
        private Mesh[] _leafMeshes;

        // The click that captures the mouse must not place anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => _module == WallModule.Door ? "Drzwi" : "Okno";

        /// <summary>The module this tool places.</summary>
        public WallModule Module => _module;

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null && _highlight != null
                       && _label != null && (_module != WallModule.Door || _leafPreview != null);
            if (!_isValid)
            {
                Debug.LogError("OpeningTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            var block = new MaterialPropertyBlock();
            block.SetColor(BaseColorId, _validColor);
            _highlight.SetPropertyBlock(block);

            if (_leafPreview != null)
            {
                _leafPreview.GetComponent<Renderer>().SetPropertyBlock(block);
                _leafMeshes = new Mesh[WallModuleVariants.DoorCount];
                for (int i = 0; i < _leafMeshes.Length; i++)
                {
                    _leafMeshes[i] = new Mesh { name = $"DoorLeafPreview{i}" };
                    DoorLeafMesh.Build(_leafMeshes[i], i);
                }
            }

            SetPreviewVisible(false);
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
            if (_isValid)
            {
                SetPreviewVisible(false);
            }
        }

        private void OnDestroy()
        {
            if (_leafMeshes == null)
            {
                return;
            }

            foreach (Mesh mesh in _leafMeshes)
            {
                Destroy(mesh);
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

            if (keyboard.qKey.wasPressedThisFrame) _variant = WallModuleVariants.Cycle(_module, _variant, -1);
            if (keyboard.eKey.wasPressedThisFrame) _variant = WallModuleVariants.Cycle(_module, _variant, 1);
            if (_module == WallModule.Door && keyboard.rKey.wasPressedThisFrame)
            {
                _orientation = DoorOrientation.Next(_orientation);
            }

            int floorIndex = _cursor.ActiveFloor;
            FloorData floor = _controller.Building.GetFloor(floorIndex);
            bool hasWall = WallPicker.TryPick(_camera, _cursor, floor, _maxDistance, out WallData target);

            if (hasWall && _cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(new PlaceWallCommand(floorIndex, Opening(target)));
            }

            UpdatePreview(hasWall, target, floorIndex);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        // The wall the tool would leave on the target edge.
        private WallData Opening(WallData target)
        {
            int orientation = _module == WallModule.Door ? _orientation : 0;
            return new WallData(target.Edge, _module, _variant, target.Exterior, orientation);
        }

        private void UpdatePreview(bool visible, WallData target, int floor)
        {
            SetPreviewVisible(visible);
            if (!visible)
            {
                return;
            }

            float baseHeight = GridMath.FloorElevation(floor);
            Transform highlight = _highlight.transform;
            highlight.SetPositionAndRotation(
                GridMath.EdgeCenter(target.Edge, baseHeight + GridSettings.WallHeight / 2f),
                GridMath.EdgeRotation(target.Edge));
            highlight.localScale = new Vector3(GridSettings.CellSize + HighlightGrow,
                GridSettings.WallHeight + HighlightGrow, GridSettings.WallThickness + HighlightGrow);

            if (_leafPreview != null)
            {
                DoorPlacement placement = DoorPlacement.For(Opening(target), baseHeight);
                _leafPreview.sharedMesh = _leafMeshes[_variant];
                _leafPreview.transform.SetPositionAndRotation(placement.Hinge, placement.Open);
            }

            string text = $"{DisplayName} · typ {_variant + 1}/{WallModuleVariants.Count(_module)}   [Q/E]";
            if (_module == WallModule.Door)
            {
                text += $"\nustawienie {_orientation + 1}/{DoorOrientation.Count}   [R]";
            }

            Transform label = _label.transform;
            label.position = GridMath.EdgeCenter(target.Edge, baseHeight + GridSettings.WallHeight + _labelHeight);
            label.rotation = Quaternion.LookRotation(label.position - _camera.transform.position);
            _label.text = text;
        }

        private void SetPreviewVisible(bool visible)
        {
            // When the scene unloads, the preview objects may already be destroyed.
            if (_highlight != null) _highlight.gameObject.SetActive(visible);
            if (_label != null) _label.gameObject.SetActive(visible);
            if (_leafPreview != null) _leafPreview.gameObject.SetActive(visible);
        }
    }
}
