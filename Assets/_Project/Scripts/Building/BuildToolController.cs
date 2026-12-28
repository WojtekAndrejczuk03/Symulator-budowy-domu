using System;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Owns the building data and the command history, switches between walk and build
    /// mode (B), between build tools (1, 2, ... or the mouse wheel) and between storeys
    /// (PgUp / PgDn), and handles undo / redo.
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
        private bool _isSuspended;

        public BuildingData Building { get; private set; }
        public CommandStack Commands { get; private set; }

        public bool IsBuildMode { get; private set; }

        /// <summary>True while the game is paused.</summary>
        public bool IsSuspended => _isSuspended;

        public IBuildTool ActiveTool => _buildTools.Length > 0 ? _buildTools[_activeTool] : null;

        /// <summary>Storey the tools build on, 0 = ground floor.</summary>
        public int ActiveFloor => _cursor.ActiveFloor;

        /// <summary>Number of tool slots, empty ones included; slot i is selected with key i + 1.</summary>
        public int SlotCount => _buildTools.Length;

        /// <summary>Index of the active slot.</summary>
        public int ActiveSlot => _activeTool;

        /// <summary>The tool in a slot, or null for an empty slot.</summary>
        public IBuildTool GetTool(int slot) => _buildTools[slot];

        /// <summary>Raised when the mode, the active tool or the active storey changes.</summary>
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
            if (keyboard == null || _isSuspended)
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

            if (keyboard.pageUpKey.wasPressedThisFrame)
            {
                SelectFloor(ActiveFloor + 1);
                return;
            }

            if (keyboard.pageDownKey.wasPressedThisFrame)
            {
                SelectFloor(ActiveFloor - 1);
                return;
            }

            float scroll = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
            if (scroll != 0f)
            {
                // Like a hotbar: scrolling down moves to the next tool.
                SelectNextTool(scroll < 0f ? 1 : -1);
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

        /// <summary>Stops building while the game is paused, without leaving build mode.</summary>
        public void SetSuspended(bool suspended)
        {
            _isSuspended = suspended;
            SetBuildMode(IsBuildMode);
        }

        public void SetBuildMode(bool buildMode)
        {
            IsBuildMode = buildMode;
            _cursor.enabled = buildMode && !_isSuspended;
            _grid.SetActive(buildMode);
            UpdateToolStates();
        }

        /// <summary>
        /// Switches the storey the tools build on. A storey entered for the first time gets
        /// a ceiling slab in the shape of the storey below (an ordinary undo step).
        /// </summary>
        public void SelectFloor(int level)
        {
            if (level < 0 || level >= Building.Floors.Count || level == ActiveFloor)
            {
                return;
            }

            // Switching the tool off drops an operation started on the old storey.
            if (_tools.Length > 0 && _tools[_activeTool] != null)
            {
                _tools[_activeTool].enabled = false;
            }

            _cursor.ActiveFloor = level;
            _grid.transform.position = Vector3.up * (level * GridSettings.FloorHeight);

            if (Storeys.NeedsCeiling(Building, level))
            {
                Commands.Execute(EditFootprintCommand.Add(level, Building.GetFloor(level - 1).Cells));
            }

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

        /// <summary>Selects the next non-empty slot in the given direction, wrapping around.</summary>
        public void SelectNextTool(int direction)
        {
            for (int step = 1; step <= _buildTools.Length; step++)
            {
                int index = ((_activeTool + direction * step) % _buildTools.Length + _buildTools.Length)
                            % _buildTools.Length;
                if (_buildTools[index] != null)
                {
                    SelectTool(index);
                    return;
                }
            }
        }

        private void UpdateToolStates()
        {
            for (int i = 0; i < _tools.Length; i++)
            {
                if (_tools[i] != null)
                {
                    _tools[i].enabled = IsBuildMode && !_isSuspended && i == _activeTool;
                }
            }

            StateChanged?.Invoke();
        }
    }
}
