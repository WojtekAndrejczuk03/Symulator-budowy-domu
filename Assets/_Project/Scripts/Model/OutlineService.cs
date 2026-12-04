using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Finds the outline of a set of cells: every edge between an occupied and an empty cell.
    /// Holes inside the footprint have an outline too (facing into the hole).
    /// </summary>
    public static class OutlineService
    {
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        public static List<OutlineEdge> GetOutlineEdges(IEnumerable<Vector2Int> cells)
        {
            var occupied = cells as HashSet<Vector2Int> ?? new HashSet<Vector2Int>(cells);
            var outline = new List<OutlineEdge>();

            foreach (Vector2Int cell in occupied)
            {
                foreach (Vector2Int direction in Directions)
                {
                    if (!occupied.Contains(cell + direction))
                    {
                        outline.Add(new OutlineEdge(EdgeBetween(cell, direction), cell, direction));
                    }
                }
            }

            return outline;
        }

        /// <summary>Id of the edge between a cell and its neighbor in the given direction.</summary>
        public static EdgeId EdgeBetween(Vector2Int cell, Vector2Int direction)
        {
            if (direction == Vector2Int.up) return new EdgeId(cell, EdgeDir.North);
            if (direction == Vector2Int.right) return new EdgeId(cell, EdgeDir.East);
            if (direction == Vector2Int.down) return new EdgeId(cell + Vector2Int.down, EdgeDir.North);
            if (direction == Vector2Int.left) return new EdgeId(cell + Vector2Int.left, EdgeDir.East);

            throw new System.ArgumentException($"Not a unit grid direction: {direction}", nameof(direction));
        }
    }
}
