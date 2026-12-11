using System.Collections.Generic;
using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class EditFootprintCommandTests
    {
        private BuildingData _building;
        private CommandStack _stack;

        private FloorData Ground => _building.GetFloor(0);

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private static IEnumerable<Vector2Int> Rect(int x1, int y1, int x2, int y2) =>
            CellRect.FromCorners(new Vector2Int(x1, y1), new Vector2Int(x2, y2)).Cells();

        private bool Add(int x1, int y1, int x2, int y2) =>
            _stack.Execute(EditFootprintCommand.Add(0, Rect(x1, y1, x2, y2)));

        private bool Remove(int x1, int y1, int x2, int y2) =>
            _stack.Execute(EditFootprintCommand.Remove(0, Rect(x1, y1, x2, y2)));

        private void PlaceWall(int x, int y, EdgeDir dir) =>
            _stack.Execute(new PlaceWallCommand(0, new WallData(new EdgeId(new Vector2Int(x, y), dir), WallModule.Solid)));

        [Test]
        public void Rectangle_GetsNoWalls()
        {
            Add(0, 0, 3, 2);

            Assert.AreEqual(12, Ground.Cells.Count);
            Assert.IsEmpty(Ground.Walls);
        }

        [Test]
        public void WallOnOutline_StaysWhenFootprintGrowsPastIt()
        {
            Add(0, 0, 1, 1);
            PlaceWall(1, 0, EdgeDir.East); // right side of the rectangle

            Add(2, 0, 3, 1);

            Assert.IsTrue(Ground.TryGetWall(new EdgeId(new Vector2Int(1, 0), EdgeDir.East), out _));
        }

        [Test]
        public void RemovingWholeFootprint_RemovesAllWalls_UndoBringsThemBack()
        {
            Add(0, 0, 2, 2);
            PlaceWall(0, 2, EdgeDir.North);
            PlaceWall(0, 0, EdgeDir.East);
            var wallsBefore = new HashSet<WallData>(Ground.Walls);

            Remove(0, 0, 2, 2);

            Assert.IsEmpty(Ground.Cells);
            Assert.IsEmpty(Ground.Walls);

            _stack.Undo();

            Assert.AreEqual(9, Ground.Cells.Count);
            CollectionAssert.AreEquivalent(wallsBefore, Ground.Walls);
        }

        [Test]
        public void WallWithACellOnOneSide_IsKept()
        {
            Add(0, 0, 3, 3);
            PlaceWall(1, 1, EdgeDir.East); // between cells (1, 1) and (2, 1)

            Remove(2, 0, 3, 3);

            Assert.IsTrue(Ground.TryGetWall(new EdgeId(new Vector2Int(1, 1), EdgeDir.East), out _));
        }

        [Test]
        public void InteriorWall_WithNoCellsAround_IsRemoved()
        {
            Add(0, 0, 3, 3);
            var interior = new WallData(new EdgeId(new Vector2Int(2, 2), EdgeDir.East), WallModule.Solid);
            _stack.Execute(new PlaceWallCommand(0, interior));

            Remove(2, 0, 3, 3);

            Assert.IsFalse(Ground.TryGetWall(interior.Edge, out _));
        }

        [Test]
        public void AddingExistingCells_ChangesNothing()
        {
            Add(0, 0, 3, 3);
            int undoCount = _stack.UndoCount;

            Assert.IsFalse(Add(1, 1, 2, 2));
            Assert.AreEqual(undoCount, _stack.UndoCount);
        }
    }
}
