using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.Save;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class PaintTests
    {
        private BuildingData _building;
        private CommandStack _stack;
        private EdgeId[] _edges;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
            _stack.Execute(new AddCellsCommand(0, CellRect.FromCorners(Vector2Int.zero, new Vector2Int(3, 3)).Cells()));
            _edges = WallLine.Between(Vector2Int.zero, new Vector2Int(4, 0)).Edges().ToArray();
            _stack.Execute(new PlaceWallsCommand(0, _edges));
        }

        private int Count(WallFinish finish) => _building.GetFloor(0).Walls.Count(wall => wall.Finish == finish);

        [Test]
        public void Paint_IsOneUndoStep_AndKeepsTheModule()
        {
            _stack.Execute(new PlaceWallCommand(0, new WallData(_edges[1], WallModule.Door, 1, false, 2)));

            Assert.IsTrue(_stack.Execute(new PaintWallsCommand(0, _edges, WallFinish.Brick)));
            Assert.AreEqual(4, Count(WallFinish.Brick));
            _building.GetFloor(0).TryGetWall(_edges[1], out WallData door);
            Assert.AreEqual(new WallData(_edges[1], WallModule.Door, 1, false, 2, WallFinish.Brick), door);

            _stack.Undo();
            Assert.AreEqual(4, Count(WallFinish.Cream));
            _stack.Redo();
            Assert.AreEqual(4, Count(WallFinish.Brick));
        }

        [Test]
        public void Paint_WithTheSameFinishOrNoWall_ChangesNothing()
        {
            Assert.IsFalse(_stack.Execute(new PaintWallsCommand(0, _edges, WallFinish.Cream)));
            Assert.IsFalse(_stack.Execute(new PaintWallsCommand(1, _edges, WallFinish.Brick)));
        }

        [Test]
        public void Finish_IsSaved_AndMissingInOldSavesMeansCream()
        {
            _stack.Execute(new PaintWallsCommand(0, new[] { _edges[0] }, WallFinish.Peach));
            string json = BuildingJson.Serialize(BuildingSnapshot.Capture(_building));
            CollectionAssert.AreEquivalent(_building.GetFloor(0).Walls, BuildingJson.Deserialize(json).Floors[0].Walls);

            BuildingSnapshot old = BuildingJson.Deserialize("{\"version\": 1, \"floors\": [{\"cells\": [[0, 0]], " +
                "\"walls\": [{\"x\": 0, \"y\": 0, \"dir\": \"North\", \"module\": \"Solid\"}], \"stairs\": [], \"roofs\": []}]}");
            Assert.AreEqual(WallFinish.Cream, old.Floors[0].Walls.Single().Finish);
        }

        [Test]
        public void Dominant_IsTheMostCommonFinish()
        {
            Assert.AreEqual(WallFinish.Cream, WallFinishes.Dominant(_building.GetFloor(1)), "no walls");
            _stack.Execute(new PaintWallsCommand(0, _edges.Take(3), WallFinish.Brick));
            Assert.AreEqual(WallFinish.Brick, WallFinishes.Dominant(_building.GetFloor(0)));
        }

        [Test]
        public void Cycle_WrapsAround()
        {
            Assert.AreEqual(WallFinish.Brick, WallFinishes.Cycle(WallFinish.Cream, -1));
            Assert.AreEqual(WallFinish.Cream, WallFinishes.Cycle(WallFinish.Brick, 1));
        }
    }
}
