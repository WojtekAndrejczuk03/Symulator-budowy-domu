using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class CommandTests
    {
        private static readonly EdgeId Edge = new EdgeId(new Vector2Int(1, 1), EdgeDir.East);

        private BuildingData _building;
        private CommandStack _stack;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private FloorData Ground => _building.GetFloor(0);

        private static Vector2Int[] Cells(params (int x, int y)[] coords)
        {
            var cells = new Vector2Int[coords.Length];
            for (int i = 0; i < coords.Length; i++)
            {
                cells[i] = new Vector2Int(coords[i].x, coords[i].y);
            }

            return cells;
        }

        [Test]
        public void AddCells_ThenUndo_LeavesEmptyFloor()
        {
            _stack.Execute(new AddCellsCommand(0, Cells((0, 0), (1, 0), (0, 1))));
            Assert.AreEqual(3, Ground.Cells.Count);

            _stack.Undo();

            Assert.IsEmpty(Ground.Cells);
        }

        [Test]
        public void AddCells_OverlappingFoundation_UndoRemovesOnlyNewCells()
        {
            _stack.Execute(new AddCellsCommand(0, Cells((0, 0), (1, 0))));
            _stack.Execute(new AddCellsCommand(0, Cells((1, 0), (2, 0))));

            _stack.Undo();

            CollectionAssert.AreEquivalent(Cells((0, 0), (1, 0)), Ground.Cells);
        }

        [Test]
        public void RemoveCells_UndoRestoresOnlyRemovedCells()
        {
            _stack.Execute(new AddCellsCommand(0, Cells((0, 0), (1, 0))));
            _stack.Execute(new RemoveCellsCommand(0, Cells((1, 0), (5, 5))));
            CollectionAssert.AreEquivalent(Cells((0, 0)), Ground.Cells);

            _stack.Undo();

            CollectionAssert.AreEquivalent(Cells((0, 0), (1, 0)), Ground.Cells);
        }

        [Test]
        public void PlaceWall_OnExistingWall_ReplacesAndUndoRestoresPrevious()
        {
            var solid = new WallData(Edge, WallModule.Solid, exterior: true);
            var window = new WallData(Edge, WallModule.Window, variant: 2, exterior: true);
            _stack.Execute(new PlaceWallCommand(0, solid));
            _stack.Execute(new PlaceWallCommand(0, window));

            Assert.IsTrue(Ground.TryGetWall(Edge, out WallData current));
            Assert.AreEqual(window, current);

            _stack.Undo();

            Assert.IsTrue(Ground.TryGetWall(Edge, out current));
            Assert.AreEqual(solid, current);
            Assert.AreEqual(1, Ground.Walls.Count);
        }

        [Test]
        public void PlaceWall_OnEmptyEdge_UndoLeavesEdgeEmpty()
        {
            _stack.Execute(new PlaceWallCommand(0, new WallData(Edge, WallModule.Door)));

            _stack.Undo();

            Assert.IsFalse(Ground.TryGetWall(Edge, out _));
        }

        [Test]
        public void RemoveWall_UndoPutsSameWallBack()
        {
            var door = new WallData(Edge, WallModule.Door, variant: 1);
            _stack.Execute(new PlaceWallCommand(0, door));
            _stack.Execute(new RemoveWallCommand(0, Edge));
            Assert.IsFalse(Ground.TryGetWall(Edge, out _));

            _stack.Undo();

            Assert.IsTrue(Ground.TryGetWall(Edge, out WallData restored));
            Assert.AreEqual(door, restored);
        }

        [Test]
        public void CommandsThatChangeNothing_AreNotRecorded()
        {
            var wall = new WallData(Edge, WallModule.Solid);
            _stack.Execute(new AddCellsCommand(0, Cells((0, 0))));
            _stack.Execute(new PlaceWallCommand(0, wall));

            Assert.IsFalse(_stack.Execute(new AddCellsCommand(0, Cells((0, 0)))));
            Assert.IsFalse(_stack.Execute(new AddCellsCommand(0, Cells((-1, -1)))));
            Assert.IsFalse(_stack.Execute(new RemoveCellsCommand(0, Cells((9, 9)))));
            Assert.IsFalse(_stack.Execute(new PlaceWallCommand(0, wall)));
            Assert.IsFalse(_stack.Execute(new RemoveWallCommand(0, new EdgeId(Vector2Int.zero, EdgeDir.North))));

            Assert.AreEqual(2, _stack.UndoCount);
        }

        [Test]
        public void Commands_ChangeOnlyTheirFloor()
        {
            _stack.Execute(new AddCellsCommand(1, Cells((0, 0))));

            Assert.IsEmpty(Ground.Cells);
            Assert.AreEqual(1, _building.GetFloor(1).Cells.Count);
        }
    }
}
