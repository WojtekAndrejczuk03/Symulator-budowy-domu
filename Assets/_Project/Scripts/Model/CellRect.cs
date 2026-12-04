using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Axis-aligned rectangle of grid cells, both corners inclusive.
    /// Used to draw the foundation with two clicks.
    /// </summary>
    public readonly struct CellRect : IEquatable<CellRect>
    {
        /// <summary>Corner with the smallest coordinates.</summary>
        public Vector2Int Min { get; }

        /// <summary>Corner with the largest coordinates (inclusive).</summary>
        public Vector2Int Max { get; }

        private CellRect(Vector2Int min, Vector2Int max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>Rectangle spanned by two opposite corner cells, given in any order.</summary>
        public static CellRect FromCorners(Vector2Int a, Vector2Int b)
        {
            return new CellRect(Vector2Int.Min(a, b), Vector2Int.Max(a, b));
        }

        /// <summary>
        /// Smallest rectangle containing all the cells. Returns false if there are no cells.
        /// </summary>
        public static bool TryGetBounds(IEnumerable<Vector2Int> cells, out CellRect bounds)
        {
            bool any = false;
            Vector2Int min = default;
            Vector2Int max = default;

            foreach (Vector2Int cell in cells)
            {
                min = any ? Vector2Int.Min(min, cell) : cell;
                max = any ? Vector2Int.Max(max, cell) : cell;
                any = true;
            }

            bounds = new CellRect(min, max);
            return any;
        }

        /// <summary>Number of cells along X.</summary>
        public int Width => Max.x - Min.x + 1;

        /// <summary>Number of cells along Z.</summary>
        public int Depth => Max.y - Min.y + 1;

        public int CellCount => Width * Depth;

        public float WidthMeters => Width * GridSettings.CellSize;
        public float DepthMeters => Depth * GridSettings.CellSize;

        public bool Contains(Vector2Int cell)
        {
            return cell.x >= Min.x && cell.x <= Max.x && cell.y >= Min.y && cell.y <= Max.y;
        }

        /// <summary>All cells of the rectangle, row by row.</summary>
        public IEnumerable<Vector2Int> Cells()
        {
            for (int y = Min.y; y <= Max.y; y++)
            {
                for (int x = Min.x; x <= Max.x; x++)
                {
                    yield return new Vector2Int(x, y);
                }
            }
        }

        /// <summary>World position of the middle of the rectangle at the given height.</summary>
        public Vector3 WorldCenter(float height)
        {
            float size = GridSettings.CellSize;
            return new Vector3((Min.x + Width / 2f) * size, height, (Min.y + Depth / 2f) * size);
        }

        public bool Equals(CellRect other) => Min == other.Min && Max == other.Max;

        public override bool Equals(object obj) => obj is CellRect other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Min, Max);

        public override string ToString() => $"CellRect({Min} .. {Max})";
    }
}
