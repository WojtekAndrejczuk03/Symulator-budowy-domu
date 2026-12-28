using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// One storey of the building: the occupied cells (foundation or ceiling footprint)
    /// the wall modules on grid edges and the stairs. Read-only for everything except commands.
    /// </summary>
    public sealed class FloorData
    {
        private readonly HashSet<Vector2Int> _cells = new HashSet<Vector2Int>();

        // Keyed by edge, so one edge can never hold more than one module.
        private readonly Dictionary<EdgeId, WallData> _walls = new Dictionary<EdgeId, WallData>();

        private readonly List<StairsData> _stairs = new List<StairsData>();

        /// <summary>Storey index, 0 = ground floor.</summary>
        public int Level { get; }

        public IReadOnlyCollection<Vector2Int> Cells => _cells;
        public IReadOnlyCollection<WallData> Walls => _walls.Values;

        /// <summary>Stairs going up from this storey.</summary>
        public IReadOnlyList<StairsData> Stairs => _stairs;

        public FloorData(int level)
        {
            Level = level;
        }

        public bool HasCell(Vector2Int cell) => _cells.Contains(cell);

        public bool TryGetWall(EdgeId edge, out WallData wall) => _walls.TryGetValue(edge, out wall);

        /// <summary>Finds the stairs covering a cell.</summary>
        public bool TryGetStairs(Vector2Int cell, out StairsData stairs)
        {
            foreach (StairsData candidate in _stairs)
            {
                if (candidate.Contains(cell))
                {
                    stairs = candidate;
                    return true;
                }
            }

            stairs = default;
            return false;
        }

        /// <summary>Adds a cell. Returns false if it was already occupied or lies outside the plot.</summary>
        internal bool AddCell(Vector2Int cell)
        {
            return GridMath.IsInsidePlot(cell) && _cells.Add(cell);
        }

        /// <summary>Removes a cell. Returns false if it was not occupied.</summary>
        internal bool RemoveCell(Vector2Int cell) => _cells.Remove(cell);

        /// <summary>Puts a wall on its edge, replacing whatever module stood there.</summary>
        internal void SetWall(WallData wall) => _walls[wall.Edge] = wall;

        /// <summary>Removes the wall from an edge. Returns false if the edge was empty.</summary>
        internal bool RemoveWall(EdgeId edge, out WallData removed)
        {
            if (!_walls.TryGetValue(edge, out removed))
            {
                return false;
            }

            _walls.Remove(edge);
            return true;
        }

        internal void AddStairs(StairsData stairs) => _stairs.Add(stairs);

        /// <summary>Removes the stairs. Returns false if they were not there.</summary>
        internal bool RemoveStairs(StairsData stairs) => _stairs.Remove(stairs);
    }
}
