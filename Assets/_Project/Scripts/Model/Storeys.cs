using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>Rules that connect a storey with the one below it.</summary>
    public static class Storeys
    {
        /// <summary>
        /// True if a slab cell of the storey has something to rest on: the ground, or a cell of the storey below.
        /// </summary>
        public static bool IsSupported(BuildingData building, int level, Vector2Int cell)
        {
            return level == 0 || building.GetFloor(level - 1).HasCell(cell);
        }

        /// <summary>The cells that may hold a slab on the given storey.</summary>
        public static List<Vector2Int> SupportedCells(BuildingData building, int level, IEnumerable<Vector2Int> cells)
        {
            var supported = new List<Vector2Int>();
            foreach (Vector2Int cell in cells)
            {
                if (IsSupported(building, level, cell))
                {
                    supported.Add(cell);
                }
            }

            return supported;
        }

        /// <summary>
        /// True if the storey has no slab yet but the one below does, so its ceiling can be generated.
        /// </summary>
        public static bool NeedsCeiling(BuildingData building, int level)
        {
            return level > 0 && building.GetFloor(level).Cells.Count == 0
                             && building.GetFloor(level - 1).Cells.Count > 0;
        }
    }
}
