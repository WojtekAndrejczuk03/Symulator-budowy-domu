using System;
using System.Collections.Generic;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A copy of the whole building at one moment. Used for saving and loading; it does not change
    /// when the building does.
    /// </summary>
    public sealed class BuildingSnapshot
    {
        /// <summary>One entry per storey, starting from the ground floor.</summary>
        public IReadOnlyList<FloorSnapshot> Floors { get; }

        public IReadOnlyList<FenceData> Fences { get; }

        public BuildingSnapshot(IReadOnlyList<FloorSnapshot> floors, IEnumerable<FenceData> fences)
        {
            Floors = floors ?? throw new ArgumentNullException(nameof(floors));
            Fences = new List<FenceData>(fences ?? throw new ArgumentNullException(nameof(fences)));
        }

        public static BuildingSnapshot Capture(BuildingData building)
        {
            var floors = new List<FloorSnapshot>();
            foreach (FloorData floor in building.Floors)
            {
                floors.Add(new FloorSnapshot(floor.Cells, floor.Walls, floor.Stairs, floor.Roofs));
            }

            return new BuildingSnapshot(floors, building.Fences);
        }
    }
}
