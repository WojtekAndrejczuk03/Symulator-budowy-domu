using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class WallModuleOptionsTests
    {
        private static readonly EdgeId Edge = new EdgeId(new Vector2Int(2, 2), EdgeDir.North);

        [Test]
        public void Variants_CycleInBothDirections()
        {
            Assert.AreEqual(1, WallModuleVariants.Cycle(WallModule.Window, 0, 1));
            Assert.AreEqual(0, WallModuleVariants.Cycle(WallModule.Window, WallModuleVariants.WindowCount - 1, 1));
            Assert.AreEqual(WallModuleVariants.DoorCount - 1, WallModuleVariants.Cycle(WallModule.Door, 0, -1));
            Assert.AreEqual(0, WallModuleVariants.Cycle(WallModule.Solid, 0, 1));
        }

        [Test]
        public void DoorOrientation_CoversAllHingeAndSwingCombinations()
        {
            var seen = new System.Collections.Generic.HashSet<(bool, bool)>();
            int orientation = 0;
            for (int i = 0; i < DoorOrientation.Count; i++)
            {
                seen.Add((DoorOrientation.HingeAtUpperEnd(orientation),
                    DoorOrientation.OpensTowardsOtherCell(orientation)));
                orientation = DoorOrientation.Next(orientation);
            }

            Assert.AreEqual(4, seen.Count);
            Assert.AreEqual(0, orientation, "R cycles back to the first orientation");
        }

        [Test]
        public void WallData_DiffersByOrientation()
        {
            var a = new WallData(Edge, WallModule.Door, orientation: 0);
            var b = new WallData(Edge, WallModule.Door, orientation: 3);

            Assert.AreNotEqual(a, b);
        }

        [Test]
        public void TurningADoor_IsOneUndoStep()
        {
            var building = new BuildingData();
            var stack = new CommandStack(building);
            FloorData floor = building.GetFloor(0);
            var door = new WallData(Edge, WallModule.Door, variant: 1);
            stack.Execute(new PlaceWallCommand(0, door));

            stack.Execute(new PlaceWallCommand(0, new WallData(Edge, WallModule.Door, variant: 1, orientation: 2)));
            stack.Undo();

            Assert.IsTrue(floor.TryGetWall(Edge, out WallData current));
            Assert.AreEqual(door, current);
        }

        [Test]
        public void WallRuns_KeepTheWallDataOfEachEdge()
        {
            var window = new WallData(Edge, WallModule.Window, variant: 1);
            var next = new WallData(new EdgeId(new Vector2Int(3, 2), EdgeDir.North), WallModule.Solid);

            var runs = WallRuns.Build(new[] { next, window });

            Assert.AreEqual(1, runs.Count);
            CollectionAssert.AreEqual(new[] { window, next }, runs[0].Walls);
        }
    }
}
