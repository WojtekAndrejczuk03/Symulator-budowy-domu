using System.Collections.Generic;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class GuideLinesTests
    {
        private static IEnumerable<Vector2Int> Rect(int x1, int y1, int x2, int y2) =>
            CellRect.FromCorners(new Vector2Int(x1, y1), new Vector2Int(x2, y2)).Cells();

        [Test]
        public void Rectangle_GivesItsFourSides()
        {
            // Cells x 2..5, z 3..4: sides at x = 2 and 6, z = 3 and 5.
            GuideLines guides = GuideLines.FromCells(Rect(2, 3, 5, 4));

            CollectionAssert.AreEqual(new[] { 2, 6 }, guides.XLines);
            CollectionAssert.AreEqual(new[] { 3, 5 }, guides.ZLines);
        }

        [Test]
        public void LShape_GivesLinesOfTheInnerCorner()
        {
            var cells = new HashSet<Vector2Int>(Rect(0, 0, 3, 3));
            cells.ExceptWith(Rect(2, 2, 3, 3));

            GuideLines guides = GuideLines.FromCells(cells);

            CollectionAssert.AreEqual(new[] { 0, 2, 4 }, guides.XLines);
            CollectionAssert.AreEqual(new[] { 0, 2, 4 }, guides.ZLines);
        }

        [Test]
        public void RectangleNextToFootprint_SharesLines()
        {
            GuideLines guides = GuideLines.FromCells(Rect(0, 0, 3, 3)); // lines x = 0, 4; z = 0, 4

            // A rectangle drawn right next to it with the same depth: x 4..6, z 0..3.
            CellRect rect = CellRect.FromCorners(new Vector2Int(4, 0), new Vector2Int(6, 3));

            Assert.IsTrue(guides.HasXLine(rect.Min.x));
            Assert.IsFalse(guides.HasXLine(rect.Max.x + 1));
            Assert.IsTrue(guides.HasZLine(rect.Min.y));
            Assert.IsTrue(guides.HasZLine(rect.Max.y + 1));
        }

        [Test]
        public void NoCells_IsEmpty()
        {
            Assert.IsTrue(GuideLines.FromCells(new Vector2Int[0]).IsEmpty);
        }
    }
}
