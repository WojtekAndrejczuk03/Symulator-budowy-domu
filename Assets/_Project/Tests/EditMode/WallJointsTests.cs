using System.Collections.Generic;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class WallJointsTests
    {
        private static EdgeId North(int x, int y) => new EdgeId(new Vector2Int(x, y), EdgeDir.North);
        private static EdgeId East(int x, int y) => new EdgeId(new Vector2Int(x, y), EdgeDir.East);

        private static List<Vector2Int> Posts(params EdgeId[] walls) => WallJoints.GetPostVertices(walls);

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
        public void SingleWall_HasPostsAtBothEnds()
        {
            CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 1), new Vector2Int(1, 1) }, Posts(North(0, 0)));
        }

        [Test]
        public void StraightRun_HasNoPostInTheMiddle()
        {
            CollectionAssert.AreEquivalent(new[] { new Vector2Int(0, 1), new Vector2Int(3, 1) },
                Posts(North(0, 0), North(1, 0), North(2, 0)));
        }

        [Test]
        public void Corner_HasPost()
        {
            // North edge of (0,0) runs (0,1)-(1,1); East edge of (0,1) runs (1,1)-(1,2).
            CollectionAssert.Contains(Posts(North(0, 0), East(0, 1)), new Vector2Int(1, 1));
        }

        [Test]
        public void TJunction_HasPost()
        {
            CollectionAssert.Contains(Posts(North(0, 0), North(1, 0), East(0, 1)), new Vector2Int(1, 1));
        }

        [Test]
        public void ClosedRectangle_HasPostsOnlyAtCorners()
        {
            var walls = new List<EdgeId>();
            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(
                         CellRect.FromCorners(Vector2Int.zero, new Vector2Int(2, 1)).Cells()))
            {
                walls.Add(outline.Edge);
            }

            CollectionAssert.AreEquivalent(
                new[] { new Vector2Int(0, 0), new Vector2Int(3, 0), new Vector2Int(0, 2), new Vector2Int(3, 2) },
                WallJoints.GetPostVertices(walls));
        }
    }
}
