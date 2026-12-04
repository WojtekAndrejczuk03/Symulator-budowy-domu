using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>Removes the wall module from an edge. Undo puts the same module back.</summary>
    public sealed class RemoveWallCommand : ICommand
    {
        private readonly EdgeId _edge;
        private WallData _removed;

        public int Floor { get; }

        public RemoveWallCommand(int floor, EdgeId edge)
        {
            Floor = floor;
            _edge = edge;
        }

        public bool Do(BuildingData building)
        {
            return building.GetFloor(Floor).RemoveWall(_edge, out _removed);
        }

        public void Undo(BuildingData building)
        {
            building.GetFloor(Floor).SetWall(_removed);
        }
    }
}
