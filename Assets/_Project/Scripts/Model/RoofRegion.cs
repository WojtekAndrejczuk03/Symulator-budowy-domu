using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A connected group of cells one roof covers: cells of a storey with nothing built above them.
    /// </summary>
    public sealed class RoofRegion
    {
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        private readonly HashSet<Vector2Int> _cells;

        public IReadOnlyCollection<Vector2Int> Cells => _cells;

        /// <summary>Smallest rectangle containing the region.</summary>
        public CellRect Bounds { get; }

        public bool IsRectangle => _cells.Count == Bounds.CellCount;

        private RoofRegion(HashSet<Vector2Int> cells)
        {
            _cells = cells;
            CellRect.TryGetBounds(cells, out CellRect bounds);
            Bounds = bounds;
        }

        public bool Contains(Vector2Int cell) => _cells.Contains(cell);

        /// <summary>Finds the region around a cell. Returns false if the cell cannot have a roof.</summary>
        public static bool TryFind(BuildingData building, int level, Vector2Int cell, out RoofRegion region)
        {
            region = null;
            if (!IsOpenToSky(building, level, cell))
            {
                return false;
            }

            var cells = new HashSet<Vector2Int> { cell };
            var pending = new Queue<Vector2Int>();
            pending.Enqueue(cell);
            while (pending.Count > 0)
            {
                Vector2Int current = pending.Dequeue();
                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = current + direction;
                    if (IsOpenToSky(building, level, next) && cells.Add(next))
                    {
                        pending.Enqueue(next);
                    }
                }
            }

            region = new RoofRegion(cells);
            return true;
        }

        /// <summary>True if the storey above has a slab over the cell.</summary>
        public static bool IsCovered(BuildingData building, int level, Vector2Int cell)
        {
            return level + 1 < building.Floors.Count && building.GetFloor(level + 1).HasCell(cell);
        }

        private static bool IsOpenToSky(BuildingData building, int level, Vector2Int cell)
        {
            return building.GetFloor(level).HasCell(cell) && !IsCovered(building, level, cell);
        }
    }
}
