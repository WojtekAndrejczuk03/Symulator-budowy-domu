using System.Linq;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class CellRectTests
    {
        [Test]
        public void FromCorners_IgnoresCornerOrder()
        {
            var a = new Vector2Int(5, 2);
            var b = new Vector2Int(1, 7);

            CellRect rect = CellRect.FromCorners(a, b);

            Assert.AreEqual(rect, CellRect.FromCorners(b, a));
            Assert.AreEqual(new Vector2Int(1, 2), rect.Min);
            Assert.AreEqual(new Vector2Int(5, 7), rect.Max);
        }

        [Test]
        public void Dimensions_IncludeBothCorners()
        {
            CellRect rect = CellRect.FromCorners(new Vector2Int(2, 3), new Vector2Int(7, 6));

            Assert.AreEqual(6, rect.Width);
            Assert.AreEqual(4, rect.Depth);
            Assert.AreEqual(24, rect.CellCount);
            Assert.AreEqual(6f * GridSettings.CellSize, rect.WidthMeters);
            Assert.AreEqual(4f * GridSettings.CellSize, rect.DepthMeters);
        }

        [Test]
        public void SingleCell_IsOneByOne()
        {
            var cell = new Vector2Int(4, 4);

            CellRect rect = CellRect.FromCorners(cell, cell);

            Assert.AreEqual(1, rect.CellCount);
            CollectionAssert.AreEqual(new[] { cell }, rect.Cells().ToArray());
        }

        [Test]
        public void Cells_ListsEveryCellOnce()
        {
            CellRect rect = CellRect.FromCorners(new Vector2Int(0, 0), new Vector2Int(2, 1));

            Vector2Int[] cells = rect.Cells().ToArray();

            Assert.AreEqual(rect.CellCount, cells.Length);
            CollectionAssert.AllItemsAreUnique(cells);
            Assert.IsTrue(cells.All(rect.Contains));
        }

        [Test]
        public void Contains_ChecksInclusiveBounds()
        {
            CellRect rect = CellRect.FromCorners(new Vector2Int(1, 1), new Vector2Int(3, 3));

            Assert.IsTrue(rect.Contains(new Vector2Int(1, 1)));
            Assert.IsTrue(rect.Contains(new Vector2Int(3, 3)));
            Assert.IsFalse(rect.Contains(new Vector2Int(0, 2)));
            Assert.IsFalse(rect.Contains(new Vector2Int(2, 4)));
        }

        [Test]
        public void TryGetBounds_CoversAllCells()
        {
            var cells = new[] { new Vector2Int(4, 1), new Vector2Int(2, 6), new Vector2Int(3, 3) };

            Assert.IsTrue(CellRect.TryGetBounds(cells, out CellRect bounds));
            Assert.AreEqual(CellRect.FromCorners(new Vector2Int(2, 1), new Vector2Int(4, 6)), bounds);
        }

        [Test]
        public void TryGetBounds_NoCells_ReturnsFalse()
        {
            Assert.IsFalse(CellRect.TryGetBounds(new Vector2Int[0], out _));
        }

        [Test]
        public void WorldCenter_IsMiddleOfCoveredArea()
        {
            CellRect rect = CellRect.FromCorners(new Vector2Int(2, 0), new Vector2Int(3, 2));

            Assert.AreEqual(new Vector3(3f, 0.5f, 1.5f), rect.WorldCenter(0.5f));
        }
    }
}
