using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>Removes stairs from a storey. Undo puts them back.</summary>
    public sealed class RemoveStairsCommand : ICommand
    {
        private readonly StairsData _stairs;

        public int Floor { get; }

        public RemoveStairsCommand(int floor, StairsData stairs)
        {
            Floor = floor;
            _stairs = stairs;
        }

        public bool Do(BuildingData building) => building.GetFloor(Floor).RemoveStairs(_stairs);

        public void Undo(BuildingData building) => building.GetFloor(Floor).AddStairs(_stairs);
    }
}
