using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Puts a roof over the whole connected part of the storey under the crosshair. Q / E switch the
    /// type (flat or gable, each in every color), R turns the ridge of a gable roof.
    /// The preview is the roof itself: green if it can be built, red if it needs a rectangle.
    /// </summary>
    public class RoofTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;

        [Header("Preview")]
        [SerializeField] private MeshFilter _preview;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Color _validColor = new Color(0.25f, 0.85f, 0.35f, 0.45f);
        [SerializeField] private Color _invalidColor = new Color(0.95f, 0.25f, 0.2f, 0.45f);
        [SerializeField] private float _labelHeight = 1.2f;

        // Lifts the preview over a roof that is already there.
        private const float PreviewOffset = 0.03f;

        private const int KindCount = 2;
        private const int TypeCount = KindCount * RoofData.ColorCount;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly string[] ColorNames = { "turkusowy", "malinowy" };

        private Renderer _previewRenderer;
        private MaterialPropertyBlock _block;
        private Mesh _mesh;
        private int _type;
        private bool _ridgeAlongX;

        // What the preview mesh was built for; it is rebuilt only when this changes.
        private (RoofData Roof, int Floor) _shown;
        private bool _isStale = true;
        private RoofRegion _region;

        // The click that captures the mouse must not place anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => "Dach";

        private RoofKind Kind => (RoofKind)(_type / RoofData.ColorCount);
        private int ColorIndex => _type % RoofData.ColorCount;

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null && _preview != null
                       && _label != null;
            if (!_isValid)
            {
                Debug.LogError("RoofTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            _mesh = new Mesh { name = "RoofPreview" };
            _preview.sharedMesh = _mesh;
            _previewRenderer = _preview.GetComponent<Renderer>();
            _block = new MaterialPropertyBlock();
            SetPreviewVisible(false, false);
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
            _isStale = true;
            if (!_isValid)
            {
                enabled = false;
            }
        }

        private void OnDisable()
        {
            if (_isValid)
            {
                SetPreviewVisible(false, false);
            }
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
            }

            Destroy(_mesh);
        }

        private void OnBuildingChanged(int floor) => _isStale = true;

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null || keyboard == null)
            {
                return;
            }

            if (keyboard.qKey.wasPressedThisFrame) _type = (_type + TypeCount - 1) % TypeCount;
            if (keyboard.eKey.wasPressedThisFrame) _type = (_type + 1) % TypeCount;
            if (keyboard.rKey.wasPressedThisFrame) _ridgeAlongX = !_ridgeAlongX;

            int floor = _cursor.ActiveFloor;
            if (!_cursor.HasTarget || !_controller.Building.GetFloor(floor).HasCell(_cursor.Cell))
            {
                SetPreviewVisible(false, false);
                return;
            }

            var roof = new RoofData(_cursor.Cell, Kind, _ridgeAlongX, ColorIndex);
            if (_cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(new PlaceRoofCommand(floor, roof));
            }

            UpdatePreview(roof, floor);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private void UpdatePreview(RoofData roof, int floor)
        {
            if (_isStale || _shown != (roof, floor))
            {
                _shown = (roof, floor);
                _isStale = false;
                if (RoofRegion.TryFind(_controller.Building, floor, roof.Anchor, out _region))
                {
                    RoofMeshBuilder.Build(_mesh, _controller.Building, floor, new ResolvedRoof(roof, _region));
                }
            }

            bool hasRegion = _region != null;
            bool fits = hasRegion && (roof.Kind == RoofKind.Flat || _region.IsRectangle);
            SetPreviewVisible(hasRegion, true);

            _preview.transform.position = Vector3.up * (RoofMeshBuilder.BaseElevation(floor) + PreviewOffset);
            _block.SetColor(BaseColorId, fits ? _validColor : _invalidColor);
            _previewRenderer.SetPropertyBlock(_block);

            Transform label = _label.transform;
            label.position = GridMath.CellCenter(roof.Anchor, GridMath.FloorElevation(floor) + _labelHeight);
            label.rotation = Quaternion.LookRotation(label.position - _camera.transform.position);
            _label.text = Describe(roof, hasRegion, fits);
        }

        private static string Describe(RoofData roof, bool hasRegion, bool fits)
        {
            if (!hasRegion)
            {
                return "Nad tą częścią jest piętro   [PgUp]";
            }

            if (!fits)
            {
                return "Dach dwuspadowy wymaga prostokąta   [Q/E] typ";
            }

            string color = ColorNames[roof.Color];
            return roof.Kind == RoofKind.Flat
                ? $"Dach płaski, {color}   [Q/E]"
                : $"Dach dwuspadowy, {color}   [Q/E]\nkierunek kalenicy   [R]";
        }

        private void SetPreviewVisible(bool roof, bool label)
        {
            // When the scene unloads, the preview objects may already be destroyed.
            if (_preview != null) _preview.gameObject.SetActive(roof);
            if (_label != null) _label.gameObject.SetActive(label);
        }
    }
}
