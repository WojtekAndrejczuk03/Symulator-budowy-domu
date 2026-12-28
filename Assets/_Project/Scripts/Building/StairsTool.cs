using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Places stairs to the upper storey. The cell under the crosshair is the lowest one, R turns
    /// the climb by 90 degrees. The preview is green where the stairs fit and red where they do not.
    /// </summary>
    public class StairsTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;

        [Header("Preview")]
        [SerializeField] private MeshFilter _preview;
        [SerializeField] private Color _validColor = new Color(0.25f, 0.85f, 0.35f, 0.45f);
        [SerializeField] private Color _invalidColor = new Color(0.95f, 0.25f, 0.2f, 0.45f);

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private Renderer _previewRenderer;
        private MaterialPropertyBlock _block;
        private Mesh _mesh;
        private int _direction;

        // The click that captures the mouse must not place anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => "Schody";

        public string Hint => _cursor.ActiveFloor + 1 < _controller.Building.Floors.Count
            ? "Schody   ·   obrót [R]"
            : "Schody stawia się na parterze [PgDn]";

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _preview != null;
            if (!_isValid)
            {
                Debug.LogError("StairsTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            _mesh = new Mesh { name = "StairsPreview" };
            StairsMesh.Build(_mesh);
            _preview.sharedMesh = _mesh;
            _previewRenderer = _preview.GetComponent<Renderer>();
            _block = new MaterialPropertyBlock();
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
            Destroy(_mesh);
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null || keyboard == null)
            {
                return;
            }

            if (keyboard.rKey.wasPressedThisFrame)
            {
                _direction = (_direction + 1) % StairsData.DirectionCount;
            }

            SetPreviewVisible(_cursor.HasTarget);
            if (!_cursor.HasTarget)
            {
                return;
            }

            int floor = _cursor.ActiveFloor;
            var stairs = new StairsData(_cursor.Cell, _direction);
            if (_cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(new PlaceStairsCommand(floor, stairs));
            }

            UpdatePreview(stairs, floor);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private void UpdatePreview(StairsData stairs, int floor)
        {
            bool fits = StairsRules.CanPlace(_controller.Building, floor, stairs);
            _block.SetColor(BaseColorId, fits ? _validColor : _invalidColor);
            _previewRenderer.SetPropertyBlock(_block);
            _preview.transform.SetPositionAndRotation(StairsMesh.Position(stairs, floor), StairsMesh.Rotation(stairs));
        }

        private void SetPreviewVisible(bool visible)
        {
            // When the scene unloads, the preview objects may already be destroyed.
            if (_preview != null) _preview.gameObject.SetActive(visible);
        }
    }
}
