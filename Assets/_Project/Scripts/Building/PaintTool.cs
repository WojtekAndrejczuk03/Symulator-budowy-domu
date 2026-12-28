using System;
using System.Collections.Generic;
using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Paints the wall under the crosshair. Q / E switch the finish, R how much one click covers:
    /// one module, the whole straight wall or the whole storey.
    /// </summary>
    public class PaintTool : MonoBehaviour, IBuildTool
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private Camera _camera;

        [Header("Preview")]
        [SerializeField] private Renderer _highlight;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private float _maxDistance = 20f;

        // Order = WallFinish.
        [SerializeField] private Color[] _finishColors;

        // The highlight is slightly bigger than the wall, so it shows over it.
        private const float HighlightGrow = 0.04f;
        private const float HighlightAlpha = 0.6f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly string[] FinishNames = { "tynk kremowy", "tynk brzoskwiniowy", "cegła" };
        private static readonly string[] ScopeNames = { "jeden moduł", "cała ściana", "cała kondygnacja" };

        private MaterialPropertyBlock _block;
        private WallFinish _finish = WallFinish.Peach;
        private PaintScope _scope;

        // The click that captures the mouse must not paint anything (see FoundationTool).
        private bool _cursorWasLocked;
        private bool _isValid;

        public string DisplayName => "Malowanie";

        private void Awake()
        {
            _isValid = _controller != null && _cursor != null && _camera != null && _highlight != null
                       && _label != null && _finishColors != null && _finishColors.Length == WallFinishes.Count;
            if (!_isValid)
            {
                Debug.LogError("PaintTool: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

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

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null || keyboard == null)
            {
                return;
            }

            if (keyboard.qKey.wasPressedThisFrame) _finish = WallFinishes.Cycle(_finish, -1);
            if (keyboard.eKey.wasPressedThisFrame) _finish = WallFinishes.Cycle(_finish, 1);
            if (keyboard.rKey.wasPressedThisFrame)
            {
                _scope = (PaintScope)(((int)_scope + 1) % ScopeNames.Length);
            }

            FloorData floor = _controller.Building.GetFloor(_cursor.ActiveFloor);
            bool hasWall = WallPicker.TryPick(_camera, _cursor, floor, _maxDistance, out WallData target);
            if (hasWall && _cursorWasLocked && mouse.leftButton.wasPressedThisFrame)
            {
                _controller.Commands.Execute(new PaintWallsCommand(floor.Level, EdgesToPaint(floor, target), _finish));
            }

            UpdatePreview(hasWall, target, floor.Level);
        }

        private void LateUpdate()
        {
            _cursorWasLocked = Cursor.lockState == CursorLockMode.Locked;
        }

        private IEnumerable<EdgeId> EdgesToPaint(FloorData floor, WallData target)
        {
            IEnumerable<WallData> walls = _scope switch
            {
                PaintScope.Module => new[] { target },
                PaintScope.Line => WallRuns.Build(floor.Walls).First(run => run.Walls.Contains(target)).Walls,
                PaintScope.Storey => floor.Walls,
                _ => throw new ArgumentOutOfRangeException()
            };
            return walls.Select(wall => wall.Edge);
        }

        private void UpdatePreview(bool visible, WallData target, int floor)
        {
            SetPreviewVisible(visible);
            if (!visible)
            {
                return;
            }

            Color color = _finishColors[(int)_finish];
            color.a = HighlightAlpha;
            _block.SetColor(BaseColorId, color);
            _highlight.SetPropertyBlock(_block);

            float baseHeight = GridMath.FloorElevation(floor);
            Transform highlight = _highlight.transform;
            highlight.SetPositionAndRotation(
                GridMath.EdgeCenter(target.Edge, baseHeight + GridSettings.WallHeight / 2f),
                GridMath.EdgeRotation(target.Edge));
            highlight.localScale = new Vector3(GridSettings.CellSize + HighlightGrow,
                GridSettings.WallHeight + HighlightGrow, GridSettings.WallThickness + HighlightGrow);

            WallLabel.Place(_label.transform, target.Edge, baseHeight, _camera.transform.position);
            _label.text = $"{FinishNames[(int)_finish]}   [Q/E]\n{ScopeNames[(int)_scope]}   [R]";
        }

        private void SetPreviewVisible(bool visible)
        {
            // When the scene unloads, the preview objects may already be destroyed.
            if (_highlight != null) _highlight.gameObject.SetActive(visible);
            if (_label != null) _label.gameObject.SetActive(visible);
        }
    }
}
