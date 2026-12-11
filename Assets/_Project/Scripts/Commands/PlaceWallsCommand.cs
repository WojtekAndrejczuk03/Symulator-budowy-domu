using System;
using System.Collections.Generic;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Puts solid interior walls on a set of edges as one undo step. Edges that cannot hold a
    /// new wall (already taken, or touching no footprint cell) are skipped, and undo removes
    /// only the walls that were actually placed.
    /// </summary>
    public sealed class PlaceWallsCommand : ICommand
    {
        private readonly List<EdgeId> _edges;
        private readonly List<WallData> _placed = new List<WallData>();

        public int Floor { get; }

        public PlaceWallsCommand(int floor, IEnumerable<EdgeId> edges)
        {
            Floor = floor;
            _edges = new List<EdgeId>(edges ?? throw new ArgumentNullException(nameof(edges)));
        }

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _placed.Clear();
            foreach (EdgeId edge in _edges)
            {
                if (WallLine.CanPlaceWall(floor, edge))
                {
                    var wall = new WallData(edge, WallModule.Solid);
                    floor.SetWall(wall);
                    _placed.Add(wall);
                }
            }

            return _placed.Count > 0;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            foreach (WallData wall in _placed)
            {
                floor.RemoveWall(wall.Edge, out _);
            }
        }
    }
}
