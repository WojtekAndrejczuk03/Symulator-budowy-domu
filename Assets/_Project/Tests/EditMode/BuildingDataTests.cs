using System;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class BuildingDataTests
    {
        [Test]
        public void NewBuilding_HasEmptyFloorsUpToMax()
        {
            var building = new BuildingData();

            Assert.AreEqual(BuildingData.CurrentVersion, building.Version);
            Assert.AreEqual(GridSettings.MaxFloors, building.Floors.Count);
            for (int level = 0; level < building.Floors.Count; level++)
            {
                Assert.AreEqual(level, building.Floors[level].Level);
                Assert.IsEmpty(building.Floors[level].Cells);
                Assert.IsEmpty(building.Floors[level].Walls);
            }
        }

        [TestCase(-1)]
        [TestCase(GridSettings.MaxFloors)]
        public void GetFloor_OutOfRange_Throws(int level)
        {
            var building = new BuildingData();

            Assert.Throws<ArgumentOutOfRangeException>(() => building.GetFloor(level));
        }

        [Test]
        public void AddCell_OutsidePlot_IsRejected()
        {
            var floor = new FloorData(0);

            Assert.IsFalse(floor.AddCell(new Vector2Int(-1, 0)));
            Assert.IsFalse(floor.AddCell(new Vector2Int(0, GridSettings.PlotSize)));
            Assert.IsEmpty(floor.Cells);
        }

        [Test]
        public void SetWall_OnOccupiedEdge_KeepsOnlyOneModule()
        {
            var floor = new FloorData(0);
            var edge = new EdgeId(new Vector2Int(2, 3), EdgeDir.North);

            floor.SetWall(new WallData(edge, WallModule.Solid));
            floor.SetWall(new WallData(edge, WallModule.Window, variant: 1));

            Assert.AreEqual(1, floor.Walls.Count);
            Assert.IsTrue(floor.TryGetWall(edge, out WallData wall));
            Assert.AreEqual(WallModule.Window, wall.Module);
            Assert.AreEqual(1, wall.Variant);
        }
    }
}
