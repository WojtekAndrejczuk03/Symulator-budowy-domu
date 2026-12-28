using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>A copy of one storey, see <see cref="BuildingSnapshot"/>.</summary>
    public sealed class FloorSnapshot
    {
        public IReadOnlyList<Vector2Int> Cells { get; }
        public IReadOnlyList<WallData> Walls { get; }
        public IReadOnlyList<StairsData> Stairs { get; }
        public IReadOnlyList<RoofData> Roofs { get; }

        public FloorSnapshot(IEnumerable<Vector2Int> cells, IEnumerable<WallData> walls,
            IEnumerable<StairsData> stairs, IEnumerable<RoofData> roofs)
        {
            Cells = new List<Vector2Int>(cells);
            Walls = new List<WallData>(walls);
            Stairs = new List<StairsData>(stairs);
            Roofs = new List<RoofData>(roofs);
        }
    }
}
