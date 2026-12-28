using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A straight line of wall drawn between two grid vertices, along X or along Z.
    /// Used by the wall tool: the first click fixes <see cref="Start"/>, the cursor moves
    /// <see cref="End"/>, which is snapped onto the axis the cursor moved along more.
    /// </summary>
    public readonly struct WallLine
    {
        public Vector2Int Start { get; }
        public Vector2Int End { get; }

        private WallLine(Vector2Int start, Vector2Int end)
        {
            Start = start;
            End = end;
        }

        /// <summary>
        /// Line from <paramref name="start"/> towards <paramref name="target"/>, kept straight:
        /// along X when the target is at least as far away in X as in Z, otherwise along Z.
        /// </summary>
        public static WallLine Between(Vector2Int start, Vector2Int target)
        {
            Vector2Int delta = target - start;
            Vector2Int end = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y)
                ? new Vector2Int(target.x, start.y)
                : new Vector2Int(start.x, target.y);
            return new WallLine(start, end);
        }

        /// <summary>True if the line runs along X (a single vertex counts as along X).</summary>
        public bool AlongX => Start.y == End.y;

        /// <summary>Number of grid edges the line covers; also its length in cells.</summary>
        public int Length => Mathf.Abs(End.x - Start.x) + Mathf.Abs(End.y - Start.y);

        /// <summary>Length in meters.</summary>
        public float LengthMeters => Length * GridSettings.CellSize;

        /// <summary>The grid edges covered by the line, from the lower to the upper end.</summary>
        public IEnumerable<EdgeId> Edges()
        {
            if (AlongX)
            {
                int y = Start.y;
                int from = Mathf.Min(Start.x, End.x);
                int to = Mathf.Max(Start.x, End.x);
                for (int x = from; x < to; x++)
                {
                    // The edge from vertex (x, y) to (x + 1, y) is the North edge of the cell below it.
                    yield return new EdgeId(new Vector2Int(x, y - 1), EdgeDir.North);
                }
            }
            else
            {
                int x = Start.x;
                int from = Mathf.Min(Start.y, End.y);
                int to = Mathf.Max(Start.y, End.y);
                for (int y = from; y < to; y++)
                {
                    // The edge from vertex (x, y) to (x, y + 1) is the East edge of the cell to its left.
                    yield return new EdgeId(new Vector2Int(x - 1, y), EdgeDir.East);
                }
            }
        }

        /// <summary>
        /// True if an interior wall can stand on the edge: the edge is empty and touches
        /// at least one cell of the storey's footprint, and no stairs run through it.
        /// </summary>
        public static bool CanPlaceWall(FloorData floor, EdgeId edge)
        {
            if (floor.TryGetWall(edge, out _) || (!floor.HasCell(edge.Cell) && !floor.HasCell(edge.OtherCell)))
            {
                return false;
            }

            return !(floor.TryGetStairs(edge.Cell, out StairsData stairs) && stairs.IsCrossedBy(edge));
        }
    }
}
