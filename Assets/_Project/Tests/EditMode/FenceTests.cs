using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class FenceTests
    {
        private BuildingData _building;
        private CommandStack _stack;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private bool Place(int x1, int y1, int x2, int y2, FenceKind kind = FenceKind.Panel)
        {
            WallLine line = WallLine.Between(new Vector2Int(x1, y1), new Vector2Int(x2, y2));
            return _stack.Execute(new PlaceFencesCommand(line.Edges(), kind));
        }

        private bool AddFoundation(int x1, int y1, int x2, int y2)
        {
            CellRect rect = CellRect.FromCorners(new Vector2Int(x1, y1), new Vector2Int(x2, y2));
            return _stack.Execute(EditFootprintCommand.Add(0, rect.Cells()));
        }

        private int Count(FenceKind kind) => _building.Fences.Count(fence => fence.Kind == kind);

        [Test]
        public void Line_IsOneUndoStep_AndWorksOnThePlotBorder()
        {
            Assert.IsTrue(Place(0, 0, 10, 0));
            Assert.AreEqual(10, _building.Fences.Count);

            _stack.Undo();
            Assert.IsEmpty(_building.Fences);
            _stack.Redo();
            Assert.AreEqual(10, _building.Fences.Count);
            Assert.IsFalse(Place(0, 0, 10, 0), "nothing new to build");
        }

        [Test]
        public void OutsideThePlot_IsRejected()
        {
            Assert.IsFalse(Place(0, -3, 5, -3));
        }

        [Test]
        public void Gate_ReplacesPanel_AndPanelsDoNotReplaceGate()
        {
            Place(0, 5, 4, 5);
            Assert.IsTrue(Place(1, 5, 2, 5, FenceKind.Gate));
            Assert.AreEqual(3, Count(FenceKind.Panel));
            Assert.AreEqual(1, Count(FenceKind.Gate));

            Assert.IsFalse(Place(0, 5, 4, 5));

            _stack.Undo();
            Assert.AreEqual(4, Count(FenceKind.Panel));
            Assert.AreEqual(0, Count(FenceKind.Gate));
        }

        [Test]
        public void Fence_SkipsEdgesOfTheFoundation()
        {
            AddFoundation(2, 2, 4, 4);
            Assert.IsTrue(Place(0, 2, 8, 2));
            Assert.AreEqual(5, _building.Fences.Count);
        }

        [Test]
        public void NewFoundation_RemovesFenceInItsWay_UndoBringsItBack()
        {
            Place(0, 3, 10, 3);
            AddFoundation(2, 2, 4, 4);
            Assert.AreEqual(7, _building.Fences.Count);

            _stack.Undo();
            Assert.AreEqual(10, _building.Fences.Count);
            _stack.Redo();
            Assert.AreEqual(7, _building.Fences.Count);
        }

        [Test]
        public void Remove_TakesOneModule_UndoPutsBackTheSame()
        {
            Place(0, 5, 1, 5, FenceKind.Gate);
            FenceData gate = _building.Fences.Single();

            Assert.IsTrue(_stack.Execute(new RemoveFenceCommand(gate.Edge)));
            Assert.IsEmpty(_building.Fences);
            Assert.IsFalse(_stack.Execute(new RemoveFenceCommand(gate.Edge)));

            _stack.Undo();
            Assert.AreEqual(gate, _building.Fences.Single());
        }
    }
}
