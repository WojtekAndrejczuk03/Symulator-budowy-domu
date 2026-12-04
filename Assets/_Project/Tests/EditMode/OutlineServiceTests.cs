using System.Collections.Generic;
using System.Linq;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class OutlineServiceTests
    {
        private static List<OutlineEdge> Outline(CellRect rect) => OutlineService.GetOutlineEdges(rect.Cells());

        [Test]
        public void SingleCell_HasFourEdgesFacingOutward()
        {
            var cell = new Vector2Int(5, 5);

            List<OutlineEdge> outline = OutlineService.GetOutlineEdges(new[] { cell });

            CollectionAssert.AreEquivalent(new[]
            {
                new EdgeId(cell, EdgeDir.North),
                new EdgeId(cell, EdgeDir.East),
                new EdgeId(new Vector2Int(5, 4), EdgeDir.North),
                new EdgeId(new Vector2Int(4, 5), EdgeDir.East)
            }, outline.Select(o => o.Edge));
            CollectionAssert.AreEquivalent(
                new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left },
                outline.Select(o => o.Outward));
            Assert.IsTrue(outline.All(o => o.InsideCell == cell));
        }

        [Test]
        public void Rectangle_OutlineLengthIsPerimeter()
        {
            List<OutlineEdge> outline = Outline(CellRect.FromCorners(new Vector2Int(0, 0), new Vector2Int(5, 3)));

            Assert.AreEqual(2 * (6 + 4), outline.Count);
            CollectionAssert.AllItemsAreUnique(outline.Select(o => o.Edge));
        }

        [Test]
        public void LShape_HasNoEdgesBetweenOccupiedCells()
        {
            // 3 × 3 square with the top right 2 × 2 removed: an L of 5 cells.
            var cells = new HashSet<Vector2Int>(CellRect.FromCorners(Vector2Int.zero, new Vector2Int(2, 2)).Cells());
            cells.ExceptWith(CellRect.FromCorners(new Vector2Int(1, 1), new Vector2Int(2, 2)).Cells());

            List<OutlineEdge> outline = OutlineService.GetOutlineEdges(cells);

            Assert.AreEqual(12, outline.Count);
            foreach (OutlineEdge edge in outline)
            {
                Assert.IsTrue(cells.Contains(edge.InsideCell));
                Assert.IsFalse(cells.Contains(edge.InsideCell + edge.Outward));
            }
        }

        [Test]
        public void Hole_HasOutlineFacingIntoIt()
        {
            var cells = new HashSet<Vector2Int>(CellRect.FromCorners(Vector2Int.zero, new Vector2Int(2, 2)).Cells());
            var hole = new Vector2Int(1, 1);
            cells.Remove(hole);

            List<OutlineEdge> outline = OutlineService.GetOutlineEdges(cells);

            Assert.AreEqual(12 + 4, outline.Count);
            Assert.AreEqual(4, outline.Count(o => o.InsideCell + o.Outward == hole));
        }

        [Test]
        public void EmptyFootprint_HasNoOutline()
        {
            Assert.IsEmpty(OutlineService.GetOutlineEdges(new Vector2Int[0]));
        }

        [Test]
        public void EdgeBetween_MatchesNearestEdgeNormalization()
        {
            var cell = new Vector2Int(3, 3);

            Assert.AreEqual(new EdgeId(new Vector2Int(3, 2), EdgeDir.North), OutlineService.EdgeBetween(cell, Vector2Int.down));
            Assert.AreEqual(new EdgeId(new Vector2Int(2, 3), EdgeDir.East), OutlineService.EdgeBetween(cell, Vector2Int.left));
            Assert.Throws<System.ArgumentException>(() => OutlineService.EdgeBetween(cell, new Vector2Int(1, 1)));
        }
    }
}
