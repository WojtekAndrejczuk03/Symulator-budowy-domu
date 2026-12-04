using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Puts a wall module on an edge. A module already standing there is replaced
    /// (e.g. a window placed into a solid wall) and comes back on undo.
    /// </summary>
    public sealed class PlaceWallCommand : ICommand
    {
        private readonly WallData _wall;
        private bool _hadPrevious;
        private WallData _previous;

        public int Floor { get; }

        public PlaceWallCommand(int floor, WallData wall)
        {
            Floor = floor;
            _wall = wall;
        }

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _hadPrevious = floor.TryGetWall(_wall.Edge, out _previous);
            if (_hadPrevious && _previous == _wall)
            {
                return false;
            }

            floor.SetWall(_wall);
            return true;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            if (_hadPrevious)
            {
                floor.SetWall(_previous);
            }
            else
            {
                floor.RemoveWall(_wall.Edge, out _);
            }
        }
    }
}
