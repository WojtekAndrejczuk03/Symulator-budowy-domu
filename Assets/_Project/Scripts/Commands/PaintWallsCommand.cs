using System;
using System.Collections.Generic;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Changes the finish of the walls on a set of edges as one undo step.
    /// Empty edges and walls that already have the finish are skipped.
    /// </summary>
    public sealed class PaintWallsCommand : ICommand
    {
        private readonly List<EdgeId> _edges;
        private readonly WallFinish _finish;
        private readonly List<WallData> _before = new List<WallData>();

        public int Floor { get; }

        public PaintWallsCommand(int floor, IEnumerable<EdgeId> edges, WallFinish finish)
        {
            Floor = floor;
            _edges = new List<EdgeId>(edges ?? throw new ArgumentNullException(nameof(edges)));
            _finish = finish;
        }

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _before.Clear();
            foreach (EdgeId edge in _edges)
            {
                if (floor.TryGetWall(edge, out WallData wall) && wall.Finish != _finish)
                {
                    _before.Add(wall);
                    floor.SetWall(wall.WithFinish(_finish));
                }
            }

            return _before.Count > 0;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            foreach (WallData wall in _before)
            {
                floor.SetWall(wall);
            }
        }
    }
}
