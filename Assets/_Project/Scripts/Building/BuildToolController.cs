using HouseBuilder.Commands;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Owns the building data and the command history, and handles undo / redo.
    /// Build tools execute their commands through <see cref="Commands"/>.
    /// </summary>
    public class BuildToolController : MonoBehaviour
    {
        public BuildingData Building { get; private set; }
        public CommandStack Commands { get; private set; }

        private void Awake()
        {
            Building = new BuildingData();
            Commands = new CommandStack(Building);
        }

        private void Update()
        {
            HandleUndoRedo();
        }

        // Ctrl+Z = undo, Ctrl+Y or Ctrl+Shift+Z = redo.
        private void HandleUndoRedo()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.ctrlKey.isPressed)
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
    }
}
