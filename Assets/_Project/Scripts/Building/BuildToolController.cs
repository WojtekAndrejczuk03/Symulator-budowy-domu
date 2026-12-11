using System;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Owns the building data and the command history, switches between walk and build
    /// mode (B) and between build tools (1, 2, ...), and handles undo / redo.
    /// Build tools execute their commands through <see cref="Commands"/>.
    /// </summary>
    public class BuildToolController : MonoBehaviour
    {
        [SerializeField] private GridCursor _cursor;
        [SerializeField] private GameObject _grid;

        // Order = number key: element 0 is selected with 1, element 1 with 2, ...
        // An empty element leaves its key unused (a tool that does not exist yet).
        [SerializeField] private MonoBehaviour[] _tools;

        [SerializeField] private bool _startInBuildMode = true;

        private IBuildTool[] _buildTools;
        private int _activeTool;

        public BuildingData Building { get; private set; }
        public CommandStack Commands { get; private set; }

        public bool IsBuildMode { get; private set; }
        public IBuildTool ActiveTool => _buildTools.Length > 0 ? _buildTools[_activeTool] : null;

        /// <summary>Raised when the mode or the active tool changes.</summary>
        public event Action StateChanged;

        private void Awake()
        {
            Building = new BuildingData();
            Commands = new CommandStack(Building);

            _buildTools = new IBuildTool[_tools.Length];
            for (int i = 0; i < _tools.Length; i++)
            {
                if (_tools[i] == null)
                {
                    continue;
                }

                _buildTools[i] = _tools[i] as IBuildTool;
                if (_buildTools[i] == null)
                {
                    Debug.LogError($"BuildToolController: {_tools[i]} nie jest narzędziem (IBuildTool).", this);
                }
            }
        }

        private void Start()
        {
            SetBuildMode(_startInBuildMode);
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            HandleModeAndTools(keyboard);
            HandleUndoRedo(keyboard);
        }

        private void HandleModeAndTools(Keyboard keyboard)
        {
            if (keyboard.bKey.wasPressedThisFrame)
            {
                SetBuildMode(!IsBuildMode);
                return;
            }

            if (!IsBuildMode)
            {
                return;
            }

            for (int i = 0; i < _tools.Length; i++)
            {
                // Key.Digit1 .. Key.Digit9 are consecutive in the Key enum.
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame)
                {
                    SelectTool(i);
                    return;
                }
            }
        }

        // Ctrl+Z = undo, Ctrl+Y or Ctrl+Shift+Z = redo.
        private void HandleUndoRedo(Keyboard keyboard)
        {
            if (!keyboard.ctrlKey.isPressed)
            {
                return;
            }

            if (keyboard.zKey.wasPressedThisFrame)
            {
                if (keyboard.shiftKey.isPressed) Commands.Redo();
                else Commands.Undo();
            }
            else if (keyboard.yKey.wasPressedThisFrame)
            {
                Commands.Redo();
            }
        }

        public void SetBuildMode(bool buildMode)
        {
            IsBuildMode = buildMode;
            _cursor.enabled = buildMode;
            _grid.SetActive(buildMode);
            UpdateToolStates();
        }

        public void SelectTool(int index)
        {
            if (index < 0 || index >= _tools.Length || _buildTools[index] == null)
            {
                return;
            }

            _activeTool = index;
            UpdateToolStates();
        }

        private void UpdateToolStates()
        {
            for (int i = 0; i < _tools.Length; i++)
            {
                if (_tools[i] != null)
                {
                    _tools[i].enabled = IsBuildMode && i == _activeTool;
                }
            }

            StateChanged?.Invoke();
        }
    }
}
