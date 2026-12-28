using System.Collections.Generic;
using System.IO;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.Save;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class SaveTests
    {
        private BuildingData _building;
        private CommandStack _stack;
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
            _folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_folder, recursive: true);

        // A house using every kind of element, with a wall on the plot's border.
        private void BuildHouse()
        {
            var cells = new List<Vector2Int>(CellRect.FromCorners(Vector2Int.zero, new Vector2Int(5, 5)).Cells());
            _stack.Execute(new AddCellsCommand(0, cells));
            _stack.Execute(new AddCellsCommand(1, cells.GetRange(0, 18)));
            _stack.Execute(new PlaceWallCommand(0,
                new WallData(new EdgeId(new Vector2Int(2, -1), EdgeDir.North), WallModule.Door, 1, false, 3)));
            _stack.Execute(new PlaceWallCommand(1,
                new WallData(new EdgeId(new Vector2Int(1, 1), EdgeDir.East), WallModule.Window, 1, true)));
            _stack.Execute(new PlaceStairsCommand(0, new StairsData(new Vector2Int(0, 1), 1)));
            _stack.Execute(new PlaceRoofCommand(0, new RoofData(new Vector2Int(2, 4), RoofKind.Gable, true, 1)));
            _stack.Execute(new PlaceRoofCommand(1, new RoofData(new Vector2Int(2, 1), RoofKind.Flat)));
            _stack.Execute(new PlaceFencesCommand(
                WallLine.Between(new Vector2Int(0, 8), new Vector2Int(5, 8)).Edges(), FenceKind.Panel));
            _stack.Execute(new PlaceFencesCommand(
                new[] { new EdgeId(new Vector2Int(2, 7), EdgeDir.North) }, FenceKind.Gate));
        }

        private static void AssertSame(BuildingSnapshot expected, BuildingSnapshot actual)
        {
            Assert.AreEqual(expected.Floors.Count, actual.Floors.Count);
            for (int i = 0; i < expected.Floors.Count; i++)
            {
                CollectionAssert.AreEquivalent(expected.Floors[i].Cells, actual.Floors[i].Cells);
                CollectionAssert.AreEquivalent(expected.Floors[i].Walls, actual.Floors[i].Walls);
                CollectionAssert.AreEqual(expected.Floors[i].Stairs, actual.Floors[i].Stairs);
                CollectionAssert.AreEqual(expected.Floors[i].Roofs, actual.Floors[i].Roofs);
            }

            CollectionAssert.AreEquivalent(expected.Fences, actual.Fences);
        }

        [Test]
        public void SavedHouse_LoadsUnchanged()
        {
            BuildHouse();
            BuildingSnapshot house = BuildingSnapshot.Capture(_building);
            Assert.AreEqual(1, house.Floors[0].Stairs.Count);
            Assert.AreEqual(1, house.Floors[0].Roofs.Count);
            Assert.AreEqual(1, house.Floors[1].Roofs.Count);
            Assert.AreEqual(5, house.Fences.Count);

            var service = new SaveService(Path.Combine(_folder, "dom.json"));
            Assert.IsFalse(service.Exists);
            service.Save(new BuildingData());
            service.Save(_building); // replaces the first save

            AssertSame(house, service.Load());
            Assert.AreEqual(1, Directory.GetFiles(_folder).Length, "no temporary file left");
        }

        [Test]
        public void Replace_RestoresTheHouse_UndoBringsBackThePreviousOne()
        {
            BuildHouse();
            BuildingSnapshot house = BuildingSnapshot.Capture(_building);
            var other = new BuildingData();
            var stack = new CommandStack(other);
            stack.Execute(new AddCellsCommand(0, new[] { new Vector2Int(9, 9) }));
            BuildingSnapshot before = BuildingSnapshot.Capture(other);
            var changed = new List<int>();
            other.BuildingChanged += changed.Add;

            stack.Execute(new ReplaceBuildingCommand(house));
            AssertSame(house, BuildingSnapshot.Capture(other));
            CollectionAssert.AreEqual(new[] { 0, 1 }, changed);

            stack.Undo();
            AssertSame(before, BuildingSnapshot.Capture(other));
        }

        [Test]
        public void SaveFromBeforeFences_StillLoads()
        {
            BuildingSnapshot house = BuildingJson.Deserialize(
                "{\"version\": 1, \"floors\": [{\"cells\": [[1, 2]], \"walls\": [], \"stairs\": [], \"roofs\": []}]}");

            Assert.AreEqual(1, house.Floors[0].Cells.Count);
            Assert.IsEmpty(house.Fences);
        }

        [TestCase("")]
        [TestCase("{\"version\": 1, \"floors\": [], \"fences\": [{\"x\": 70, \"y\": 0, \"dir\": \"North\", \"kind\": \"Panel\"}]}")]
        [TestCase("{\"version\": 1, \"floors\": [], \"fences\": [{\"x\": 0, \"y\": 0, \"dir\": \"North\", \"kind\": \"Hedge\"}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [[1, 2]], \"walls\": [], \"stairs\": [], \"roofs\": []}], \"fences\": [{\"x\": 1, \"y\": 2, \"dir\": \"East\", \"kind\": \"Panel\"}]}")]
        [TestCase("not json")]
        [TestCase("{}")]
        [TestCase("{\"version\": 99, \"floors\": []}")]
        [TestCase("{\"version\": 1, \"floors\": [{}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [[1]], \"walls\": [], \"stairs\": [], \"roofs\": []}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [[-1, 0]], \"walls\": [], \"stairs\": [], \"roofs\": []}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [], \"walls\": [{\"module\": \"Balcony\"}], \"stairs\": [], \"roofs\": []}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [], \"walls\": [{\"module\": \"Door\", \"variant\": 7}], \"stairs\": [], \"roofs\": []}]}")]
        [TestCase("{\"version\": 1, \"floors\": [{\"cells\": [], \"walls\": [], \"stairs\": [{\"direction\": 4}], \"roofs\": []}]}")]
        public void DamagedFile_IsRejected(string json)
        {
            Assert.Throws<InvalidDataException>(() => BuildingJson.Deserialize(json));
        }
    }
}
