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

        private HashSet<EdgeId> WallEdges() => new HashSet<EdgeId>(Ground.Walls.Select(w => w.Edge));

        private HashSet<EdgeId> OutlineEdges() =>
            new HashSet<EdgeId>(OutlineService.GetOutlineEdges(Ground.Cells).Select(o => o.Edge));

        [Test]
        public void Rectangle_GetsSolidExteriorWallsOnItsOutline()
        {
            Add(0, 0, 3, 2);

            Assert.AreEqual(2 * (4 + 3), Ground.Walls.Count);
            CollectionAssert.AreEquivalent(OutlineEdges(), WallEdges());
            Assert.IsTrue(Ground.Walls.All(w => w.Exterior && w.Module == WallModule.Solid));
        }

        [Test]
        public void JoiningRectangles_RemovesWallsBetweenThem()
        {
            Add(0, 0, 1, 1);
            Add(2, 0, 3, 1);

            CollectionAssert.AreEquivalent(OutlineEdges(), WallEdges());
            Assert.IsFalse(Ground.TryGetWall(new EdgeId(new Vector2Int(1, 0), EdgeDir.East), out _));
        }

        [Test]
        public void CuttingCorner_MovesWallsToTheNewOutline()
        {
            Add(0, 0, 3, 3);
            Remove(2, 2, 3, 3);

            CollectionAssert.AreEquivalent(OutlineEdges(), WallEdges());
            Assert.IsTrue(Ground.TryGetWall(new EdgeId(new Vector2Int(2, 1), EdgeDir.North), out _));
        }

        [Test]
        public void RemovingWholeFootprint_RemovesAllWalls()
        {
            Add(0, 0, 2, 2);
            Remove(0, 0, 2, 2);

            Assert.IsEmpty(Ground.Cells);
            Assert.IsEmpty(Ground.Walls);
        }

        [Test]
        public void Undo_RestoresCellsAndWallsTogether()
        {
            Add(0, 0, 3, 3);
            var cellsBefore = new HashSet<Vector2Int>(Ground.Cells);
            var wallsBefore = new HashSet<WallData>(Ground.Walls);

            Remove(2, 2, 3, 3);
            _stack.Undo();

            CollectionAssert.AreEquivalent(cellsBefore, Ground.Cells);
            CollectionAssert.AreEquivalent(wallsBefore, Ground.Walls);

            _stack.Redo();
            CollectionAssert.AreEquivalent(OutlineEdges(), WallEdges());
        }

        [Test]
        public void ErasedWall_DoesNotComeBackWhenFootprintChangesElsewhere()
        {
            Add(0, 0, 3, 3);
            var erased = new EdgeId(new Vector2Int(0, 3), EdgeDir.North); // top side
            _stack.Execute(new RemoveWallCommand(0, erased));

            Add(10, 10, 12, 12);

            Assert.IsFalse(Ground.TryGetWall(erased, out _));
        }

        [Test]
        public void WindowOnOutline_IsKeptWhenFootprintGrowsElsewhere()
        {
            Add(0, 0, 3, 3);
            var edge = new EdgeId(new Vector2Int(1, 3), EdgeDir.North);
            var window = new WallData(edge, WallModule.Window, exterior: true);
            _stack.Execute(new PlaceWallCommand(0, window));

            Add(4, 0, 5, 3);

            Assert.IsTrue(Ground.TryGetWall(edge, out WallData kept));
            Assert.AreEqual(window, kept);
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
