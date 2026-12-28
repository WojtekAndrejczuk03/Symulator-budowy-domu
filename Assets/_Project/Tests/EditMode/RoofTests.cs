using System.Collections.Generic;
using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class RoofTests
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

        private static Vector2Int Cell(int x, int y) => new Vector2Int(x, y);

        private static IEnumerable<Vector2Int> Rect(int x1, int y1, int x2, int y2) =>
            CellRect.FromCorners(Cell(x1, y1), Cell(x2, y2)).Cells();

        private void Add(int level, int x1, int y1, int x2, int y2) =>
            _stack.Execute(EditFootprintCommand.Add(level, Rect(x1, y1, x2, y2)));

        private bool Place(RoofData roof) => _stack.Execute(new PlaceRoofCommand(0, roof));

        private List<ResolvedRoof> Resolved => ResolvedRoof.ForStorey(_building, 0);

        [Test]
        public void Region_IsTheConnectedPartWithoutUpperStorey()
        {
            Add(0, 0, 0, 5, 2);
            Add(0, 10, 0, 11, 1); // a separate building
            Add(1, 0, 0, 2, 2);

            Assert.IsTrue(RoofRegion.TryFind(_building, 0, Cell(4, 1), out RoofRegion region));
            Assert.AreEqual(CellRect.FromCorners(Cell(3, 0), Cell(5, 2)), region.Bounds);
            Assert.IsTrue(region.IsRectangle);
            Assert.IsFalse(RoofRegion.TryFind(_building, 0, Cell(1, 1), out _));
            Assert.IsFalse(RoofRegion.TryFind(_building, 0, Cell(8, 8), out _));
        }

        [Test]
        public void GableRoof_NeedsARectangle_FlatDoesNot()
        {
            Add(0, 0, 0, 3, 1);
            Add(0, 0, 2, 1, 3); // L shape

            Assert.IsFalse(Place(new RoofData(Cell(0, 0), RoofKind.Gable)));
            Assert.IsTrue(Place(new RoofData(Cell(0, 0), RoofKind.Flat)));
            Assert.AreEqual(12, Resolved.Single().Region.Cells.Count);
        }

        [Test]
        public void PlacingAnotherRoof_ReplacesTheOldOne_UndoBringsItBack()
        {
            Add(0, 0, 0, 3, 3);
            var flat = new RoofData(Cell(0, 0), RoofKind.Flat);
            Place(flat);

            Assert.IsFalse(Place(flat.WithAnchor(Cell(2, 2))), "the same roof");
            Assert.IsTrue(Place(new RoofData(Cell(3, 3), RoofKind.Gable)));
            Assert.AreEqual(RoofKind.Gable, Ground.Roofs.Single().Kind);

            _stack.Undo();
            Assert.AreEqual(flat, Ground.Roofs.Single());
        }

        [Test]
        public void GableRoof_ShowsAsFlat_WhenThePartStopsBeingARectangle()
        {
            Add(0, 0, 0, 3, 3);
            Place(new RoofData(Cell(1, 1), RoofKind.Gable));

            Add(0, 4, 0, 4, 0);

            Assert.AreEqual(RoofKind.Flat, Resolved.Single().Kind);
        }

        [Test]
        public void UpperStorey_HidesTheRoofBelow()
        {
            Add(0, 0, 0, 3, 3);
            Place(new RoofData(Cell(1, 1), RoofKind.Flat));

            Add(1, 0, 0, 3, 3);

            Assert.IsEmpty(Resolved);
        }

        [Test]
        public void MergedParts_ShowOneRoof()
        {
            Add(0, 0, 0, 1, 1);
            Add(0, 3, 0, 4, 1);
            Place(new RoofData(Cell(0, 0), RoofKind.Flat));
            Place(new RoofData(Cell(3, 0), RoofKind.Flat, color: 1));
            Assert.AreEqual(2, Resolved.Count);

            Add(0, 2, 0, 2, 1);

            Assert.AreEqual(0, Resolved.Single().Data.Color);
        }

        [Test]
        public void CuttingOutTheAnchor_KeepsTheRoofOnTheRest()
        {
            Add(0, 0, 0, 3, 3);
            var roof = new RoofData(Cell(0, 0), RoofKind.Flat);
            Place(roof);

            _stack.Execute(EditFootprintCommand.Remove(0, Rect(0, 0, 1, 1)));
            Assert.AreEqual(12, Resolved.Single().Region.Cells.Count);

            _stack.Undo();
            Assert.AreEqual(roof, Ground.Roofs.Single());
        }

        [Test]
        public void RemovingTheWholeFootprint_RemovesTheRoof()
        {
            Add(0, 0, 0, 3, 3);
            Place(new RoofData(Cell(0, 0), RoofKind.Flat));

            _stack.Execute(EditFootprintCommand.Remove(0, Rect(0, 0, 3, 3)));

            Assert.IsEmpty(Ground.Roofs);
        }

        [Test]
        public void RemoveRoof_WorksFromAnyCell_AndCanBeUndone()
        {
            Add(0, 0, 0, 3, 3);
            Place(new RoofData(Cell(0, 0), RoofKind.Flat));

            Assert.IsTrue(_stack.Execute(new RemoveRoofCommand(0, Cell(3, 2))));
            Assert.IsEmpty(Ground.Roofs);
            Assert.IsFalse(_stack.Execute(new RemoveRoofCommand(0, Cell(3, 2))));

            _stack.Undo();
            Assert.AreEqual(1, Ground.Roofs.Count);
        }
    }
}
