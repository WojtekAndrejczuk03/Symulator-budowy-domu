using System.Collections.Generic;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class WallRunsTests
    {
        private static EdgeId North(int x, int y) => new EdgeId(new Vector2Int(x, y), EdgeDir.North);
        private static EdgeId East(int x, int y) => new EdgeId(new Vector2Int(x, y), EdgeDir.East);

        private static WallData Solid(EdgeId edge) => new WallData(edge, WallModule.Solid);

        private static List<WallRun> Runs(params WallData[] walls) => WallRuns.Build(walls);

        [Test]
        public void EdgeVertices_AreItsEnds()
        {
            Assert.AreEqual(new Vector2Int(2, 4), North(2, 3).StartVertex);
            Assert.AreEqual(new Vector2Int(3, 4), North(2, 3).EndVertex);
            Assert.AreEqual(new Vector2Int(3, 3), East(2, 3).StartVertex);
            Assert.AreEqual(new Vector2Int(3, 4), East(2, 3).EndVertex);
            Assert.AreEqual(new Vector2Int(2, 4), North(2, 3).OtherCell);
            Assert.AreEqual(new Vector2Int(3, 3), East(2, 3).OtherCell);
        }

        [Test]
        public void NoWalls_GiveNoRuns()
        {
            Assert.IsEmpty(Runs());
        }

        [Test]
        public void SingleWall_IsRunOfOne()
        {
            List<WallRun> runs = Runs(Solid(North(2, 3)));

            Assert.AreEqual(1, runs.Count);
            Assert.AreEqual(new Vector2Int(2, 4), runs[0].Start);
            Assert.AreEqual(new Vector2Int(3, 4), runs[0].End);
            Assert.AreEqual(EdgeDir.North, runs[0].Dir);
            Assert.AreEqual(1, runs[0].Length);
        }

        [Test]
        public void StraightNorthWalls_MergeIntoOneRun()
        {
            // Given out of order on purpose.
            List<WallRun> runs = Runs(Solid(North(2, 0)), Solid(North(0, 0)), Solid(North(1, 0)));

            Assert.AreEqual(1, runs.Count);
            Assert.AreEqual(new Vector2Int(0, 1), runs[0].Start);
            Assert.AreEqual(new Vector2Int(3, 1), runs[0].End);
        }

        [Test]
        public void StraightEastWalls_MergeIntoOneRun()
        {
            List<WallRun> runs = Runs(Solid(East(4, 1)), Solid(East(4, 2)));

            Assert.AreEqual(1, runs.Count);
            Assert.AreEqual(EdgeDir.East, runs[0].Dir);
            Assert.AreEqual(new Vector2Int(5, 1), runs[0].Start);
            Assert.AreEqual(new Vector2Int(5, 3), runs[0].End);
        }

        [Test]
        public void Gap_SplitsRun()
        {
            List<WallRun> runs = Runs(Solid(North(0, 0)), Solid(North(2, 0)), Solid(North(3, 0)));

            Assert.AreEqual(2, runs.Count);
            Assert.AreEqual(1, runs[0].Length);
            Assert.AreEqual(new Vector2Int(2, 1), runs[1].Start);
            Assert.AreEqual(2, runs[1].Length);
        }

        [Test]
        public void ParallelLines_AreSeparateRuns()
        {
            List<WallRun> runs = Runs(Solid(North(0, 0)), Solid(North(0, 1)));

            Assert.AreEqual(2, runs.Count);
            Assert.AreEqual(new Vector2Int(0, 1), runs[0].Start);
            Assert.AreEqual(new Vector2Int(0, 2), runs[1].Start);
        }

        [Test]
        public void Corner_GivesOneRunPerDirection()
        {
            // An L: along X at z = 1 and along Z at x = 0, meeting at vertex (0, 1).
            List<WallRun> runs = Runs(Solid(North(0, 0)), Solid(North(1, 0)), Solid(East(-1, 1)));

            Assert.AreEqual(2, runs.Count);
            Assert.AreEqual(EdgeDir.North, runs[0].Dir);
            Assert.AreEqual(2, runs[0].Length);
            Assert.AreEqual(EdgeDir.East, runs[1].Dir);
            Assert.AreEqual(new Vector2Int(0, 1), runs[1].Start);
        }

        [Test]
        public void CrossingWall_DoesNotSplitRun()
        {
            List<WallRun> runs = Runs(Solid(North(0, 0)), Solid(North(1, 0)), Solid(East(0, 0)), Solid(East(0, 1)));

            Assert.AreEqual(2, runs.Count);
            Assert.AreEqual(2, runs[0].Length);
            Assert.AreEqual(2, runs[1].Length);
        }

        [Test]
        public void Modules_KeepTheirOrderAlongTheRun()
        {
            List<WallRun> runs = Runs(
                new WallData(North(2, 0), WallModule.Door),
                new WallData(North(0, 0), WallModule.Solid),
                new WallData(North(1, 0), WallModule.Window));

            Assert.AreEqual(1, runs.Count);
            CollectionAssert.AreEqual(new[] { WallModule.Solid, WallModule.Window, WallModule.Door }, runs[0].Modules);
        }

        [Test]
        public void Runs_AreSortedByDirectionLineAndPosition()
        {
            List<WallRun> runs = Runs(
                Solid(East(3, 0)), Solid(North(5, 2)), Solid(North(0, 2)), Solid(North(9, 0)), Solid(East(1, 0)));

            Assert.AreEqual(new Vector2Int(9, 1), runs[0].Start);
            Assert.AreEqual(new Vector2Int(0, 3), runs[1].Start);
            Assert.AreEqual(new Vector2Int(5, 3), runs[2].Start);
            Assert.AreEqual(new Vector2Int(2, 0), runs[3].Start);
            Assert.AreEqual(new Vector2Int(4, 0), runs[4].Start);
        }
    }
}
