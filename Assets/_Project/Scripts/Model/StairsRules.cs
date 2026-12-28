using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>Where stairs may stand and how they affect the storey above.</summary>
    public static class StairsRules
    {
        /// <summary>
        /// True if the stairs fit: there is a storey above, every cell has a floor, and neither
        /// other stairs nor walls stand in the way.
        /// </summary>
        public static bool CanPlace(BuildingData building, int level, StairsData stairs)
        {
            if (level + 1 >= building.Floors.Count)
            {
                return false;
            }

            FloorData floor = building.GetFloor(level);
            foreach (Vector2Int cell in stairs.Cells())
            {
                if (!floor.HasCell(cell) || floor.TryGetStairs(cell, out _))
                {
                    return false;
                }
            }

            foreach (WallData wall in floor.Walls)
            {
                if (stairs.IsCrossedBy(wall.Edge))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Cells of the storey that really have a slab: its footprint without the openings
        /// above the stairs coming from the storey below.
        /// </summary>
        public static HashSet<Vector2Int> SlabCells(BuildingData building, int level)
        {
            var cells = new HashSet<Vector2Int>(building.GetFloor(level).Cells);
            if (level > 0)
            {
                foreach (StairsData stairs in building.GetFloor(level - 1).Stairs)
                {
                    cells.ExceptWith(stairs.OpeningCells());
                }
            }

            return cells;
        }
    }
}
