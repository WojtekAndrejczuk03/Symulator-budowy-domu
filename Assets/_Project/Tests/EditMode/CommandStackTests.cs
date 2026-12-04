using System;
using System.Collections.Generic;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class CommandStackTests
    {
        private BuildingData _building;
        private CommandStack _stack;
        private List<int> _changedFloors;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
            _changedFloors = new List<int>();
            _building.BuildingChanged += _changedFloors.Add;
        }

        private static AddCellsCommand AddCell(int x, int y, int floor = 0) =>
            new AddCellsCommand(floor, new[] { new Vector2Int(x, y) });

        [Test]
        public void NewStack_HasNothingToUndoOrRedo()
        {
            Assert.IsFalse(_stack.CanUndo);
            Assert.IsFalse(_stack.CanRedo);
            Assert.IsFalse(_stack.Undo());
            Assert.IsFalse(_stack.Redo());
        }

        [Test]
        public void UndoThenRedo_RestoresState()
        {
            _stack.Execute(AddCell(0, 0));
            _stack.Execute(AddCell(1, 0));

            _stack.Undo();
            _stack.Undo();
            Assert.IsEmpty(_building.GetFloor(0).Cells);
            Assert.AreEqual(2, _stack.RedoCount);

            _stack.Redo();
            _stack.Redo();
            Assert.AreEqual(2, _building.GetFloor(0).Cells.Count);
            Assert.AreEqual(2, _stack.UndoCount);
            Assert.IsFalse(_stack.CanRedo);
        }

        [Test]
        public void Execute_AfterUndo_ClearsRedo()
        {
            _stack.Execute(AddCell(0, 0));
            _stack.Undo();

            _stack.Execute(AddCell(1, 0));

            Assert.IsFalse(_stack.CanRedo);
        }

        [Test]
        public void Execute_ThatChangesNothing_KeepsRedo()
        {
            _stack.Execute(AddCell(0, 0));
            _stack.Execute(AddCell(1, 0));
            _stack.Undo();

            Assert.IsFalse(_stack.Execute(AddCell(0, 0)));

            Assert.IsTrue(_stack.CanRedo);
        }

        [Test]
        public void History_DropsOldestStepBeyondCapacity()
        {
            var stack = new CommandStack(_building, capacity: 2);
            stack.Execute(AddCell(0, 0));
            stack.Execute(AddCell(1, 0));
            stack.Execute(AddCell(2, 0));

            Assert.AreEqual(2, stack.UndoCount);
            stack.Undo();
            stack.Undo();
            Assert.IsFalse(stack.Undo());
            CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 0) }, _building.GetFloor(0).Cells);
        }

        [Test]
        public void BuildingChanged_IsRaisedWithCommandFloor()
        {
            _stack.Execute(AddCell(0, 0, floor: 1));
            _stack.Undo();
            _stack.Redo();
            _stack.Execute(AddCell(0, 0, floor: 0));

            CollectionAssert.AreEqual(new[] { 1, 1, 1, 0 }, _changedFloors);
        }

        [Test]
        public void BuildingChanged_IsNotRaisedWhenNothingChanged()
        {
            _stack.Execute(AddCell(-5, -5));
            _stack.Undo();

            Assert.IsEmpty(_changedFloors);
        }

        [Test]
        public void Clear_ForgetsHistory()
        {
            _stack.Execute(AddCell(0, 0));
            _stack.Execute(AddCell(1, 0));
            _stack.Undo();

            _stack.Clear();

            Assert.IsFalse(_stack.CanUndo);
            Assert.IsFalse(_stack.CanRedo);
            Assert.AreEqual(1, _building.GetFloor(0).Cells.Count);
        }

        [Test]
        public void InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new CommandStack(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CommandStack(_building, 0));
            Assert.Throws<ArgumentNullException>(() => _stack.Execute(null));
        }
    }
}
