using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class StoreysTests
    {
        private BuildingData _building;
        private CommandStack _stack;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private static CellRect Rect(int x1, int y1, int x2, int y2) =>
            CellRect.FromCorners(new Vector2Int(x1, y1), new Vector2Int(x2, y2));

        [Test]
        public void GroundFloor_IsSupportedEverywhere()
        {
            Assert.IsTrue(Storeys.IsSupported(_building, 0, new Vector2Int(7, 7)));
        }

        [Test]
        public void UpperStorey_IsSupportedOnlyAboveCells()
        {
            _stack.Execute(new AddCellsCommand(0, Rect(0, 0, 1, 1).Cells()));

            var supported = Storeys.SupportedCells(_building, 1, Rect(1, 1, 3, 3).Cells());

            Assert.AreEqual(new Vector2Int(1, 1), supported.Single());
        }

        [Test]
        public void Ceiling_IsNeededOnlyAboveAnExistingStorey()
        {
            Assert.IsFalse(Storeys.NeedsCeiling(_building, 0));
            Assert.IsFalse(Storeys.NeedsCeiling(_building, 1));

            _stack.Execute(new AddCellsCommand(0, Rect(0, 0, 1, 1).Cells()));
            Assert.IsTrue(Storeys.NeedsCeiling(_building, 1));

            _stack.Execute(new AddCellsCommand(1, Rect(0, 0, 0, 0).Cells()));
            Assert.IsFalse(Storeys.NeedsCeiling(_building, 1));
        }
    }
}
