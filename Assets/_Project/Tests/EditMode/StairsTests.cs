using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class StairsTests
    {
        private static readonly StairsData Stairs = new StairsData(new Vector2Int(1, 1), 0);

        private BuildingData _building;
        private CommandStack _stack;

        private FloorData Ground => _building.GetFloor(0);

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
            CellRect rect = CellRect.FromCorners(Vector2Int.zero, new Vector2Int(5, 5));
            _stack.Execute(new AddCellsCommand(0, rect.Cells()));
            _stack.Execute(new AddCellsCommand(1, rect.Cells()));
        }

        [TestCase(0, 1, 4)]
        [TestCase(1, 4, 1)]
        [TestCase(2, 1, -2)]
        [TestCase(3, -2, 1)]
        public void Direction_DecidesWhereTheClimbEnds(int direction, int x, int y)
        {
            var stairs = new StairsData(new Vector2Int(1, 1), direction);

            Assert.AreEqual(StairsData.LengthInCells, stairs.Cells().Count());
            Assert.AreEqual(new Vector2Int(x, y), stairs.Cells().Last());
        }

        [Test]
        public void Stairs_OpenTheSlabAbove_UndoClosesIt()
        {
            Assert.IsTrue(_stack.Execute(new PlaceStairsCommand(0, Stairs)));

            var slab = StairsRules.SlabCells(_building, 1);
            Assert.AreEqual(36 - StairsData.LengthInCells, slab.Count);
            Assert.IsFalse(slab.Contains(Stairs.Start));
            Assert.AreEqual(36, StairsRules.SlabCells(_building, 0).Count);

            _stack.Undo();
            Assert.AreEqual(36, StairsRules.SlabCells(_building, 1).Count);
        }

        [Test]
        public void Stairs_DoNotFitOutsideTheFloorOrOnTheTopStorey()
        {
            Assert.IsFalse(_stack.Execute(new PlaceStairsCommand(0, new StairsData(new Vector2Int(1, 3), 0))));
            Assert.IsFalse(_stack.Execute(new PlaceStairsCommand(1, Stairs)));
        }

        [Test]
        public void Stairs_DoNotOverlapOtherStairs()
        {
            _stack.Execute(new PlaceStairsCommand(0, Stairs));

            Assert.IsFalse(_stack.Execute(new PlaceStairsCommand(0, new StairsData(new Vector2Int(0, 2), 1))));
        }

        [Test]
        public void WallAcross_BlocksStairs_WallAlongDoesNot()
        {
            var across = new WallData(new EdgeId(new Vector2Int(1, 2), EdgeDir.North), WallModule.Solid);
            var along = new WallData(new EdgeId(new Vector2Int(1, 2), EdgeDir.East), WallModule.Solid);

            _stack.Execute(new PlaceWallCommand(0, along));
            Assert.IsTrue(StairsRules.CanPlace(_building, 0, Stairs));

            _stack.Execute(new PlaceWallCommand(0, across));
            Assert.IsFalse(StairsRules.CanPlace(_building, 0, Stairs));
        }

        [Test]
        public void Wall_CannotBeBuiltAcrossStairs()
        {
            _stack.Execute(new PlaceStairsCommand(0, Stairs));

            Assert.IsFalse(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(1, 2), EdgeDir.North)));
            Assert.IsTrue(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(1, 2), EdgeDir.East)));
        }

        [Test]
        public void RemovingFloorUnderStairs_RemovesThem_UndoBringsThemBack()
        {
            _stack.Execute(new PlaceStairsCommand(0, Stairs));

            _stack.Execute(EditFootprintCommand.Remove(0, new[] { new Vector2Int(1, 3) }));
            Assert.IsEmpty(Ground.Stairs);

            _stack.Undo();
            Assert.AreEqual(Stairs, Ground.Stairs.Single());
        }

        [Test]
        public void RemoveStairs_CanBeUndone()
        {
            _stack.Execute(new PlaceStairsCommand(0, Stairs));

            Assert.IsTrue(_stack.Execute(new RemoveStairsCommand(0, Stairs)));
            Assert.IsFalse(Ground.TryGetStairs(Stairs.Start, out _));

            _stack.Undo();
            Assert.IsTrue(Ground.TryGetStairs(Stairs.Start, out _));
        }
    }
}
