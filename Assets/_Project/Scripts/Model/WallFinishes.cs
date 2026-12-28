using System;
using System.Linq;

namespace HouseBuilder.Model
{
    /// <summary>Helpers for <see cref="WallFinish"/>.</summary>
    public static class WallFinishes
    {
        public static int Count { get; } = Enum.GetValues(typeof(WallFinish)).Length;

        /// <summary>The next (or, for -1, the previous) finish, wrapping around.</summary>
        public static WallFinish Cycle(WallFinish finish, int direction) =>
            (WallFinish)(((int)finish + direction + Count) % Count);

        /// <summary>The most common finish of a storey; gable walls of its roofs take it over.</summary>
        public static WallFinish Dominant(FloorData floor) => floor.Walls
            .GroupBy(wall => wall.Finish)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .Select(group => group.Key)
            .FirstOrDefault();
    }
}
