using System;
using System.Collections.Generic;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Executes commands on the building and keeps the undo / redo history.
    /// After every change it raises <see cref="BuildingData.BuildingChanged"/>.
    /// </summary>
    public sealed class CommandStack
    {
        /// <summary>Default number of steps that can be undone.</summary>
        public const int DefaultCapacity = 100;

        private readonly BuildingData _building;
        private readonly int _capacity;

        // Linked list, so the oldest step can be dropped when the history is full.
        private readonly LinkedList<ICommand> _undo = new LinkedList<ICommand>();
        private readonly Stack<ICommand> _redo = new Stack<ICommand>();

        public CommandStack(BuildingData building, int capacity = DefaultCapacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be positive.");
            }

            _building = building ?? throw new ArgumentNullException(nameof(building));
            _capacity = capacity;
        }

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;
        public int UndoCount => _undo.Count;
        public int RedoCount => _redo.Count;

        /// <summary>
        /// Runs the command and records it. Returns false if the command changed nothing;
        /// then the history (including redo) stays as it was.
        /// </summary>
        public bool Execute(ICommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (!command.Do(_building))
            {
                return false;
            }

            _undo.AddLast(command);
            if (_undo.Count > _capacity)
            {
                _undo.RemoveFirst();
            }

            _redo.Clear();
            _building.NotifyChanged(command.Floor);
            return true;
        }

        public bool Undo()
        {
            if (!CanUndo)
            {
                return false;
            }

            ICommand command = _undo.Last.Value;
            _undo.RemoveLast();
            command.Undo(_building);
            _redo.Push(command);
            _building.NotifyChanged(command.Floor);
            return true;
        }

        public bool Redo()
        {
            if (!CanRedo)
            {
                return false;
            }

            ICommand command = _redo.Pop();
            command.Do(_building);
            _undo.AddLast(command);
            _building.NotifyChanged(command.Floor);
            return true;
        }

        /// <summary>Forgets the whole history, e.g. after loading a save.</summary>
        public void Clear()
        {
            _undo.Clear();
            _redo.Clear();
        }
    }
}
