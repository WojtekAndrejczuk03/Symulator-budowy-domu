using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>Puts stairs on a storey. Changes nothing if they do not fit.</summary>
    public sealed class PlaceStairsCommand : ICommand
    {
        private readonly StairsData _stairs;

        public int Floor { get; }

        public PlaceStairsCommand(int floor, StairsData stairs)
        {
            Floor = floor;
            _stairs = stairs;
        }

        public bool Do(BuildingData building)
        {
            if (!StairsRules.CanPlace(building, Floor, _stairs))
            {
                return false;
            }

            building.GetFloor(Floor).AddStairs(_stairs);
            return true;
        }

        public void Undo(BuildingData building)
        {
            building.GetFloor(Floor).RemoveStairs(_stairs);
        }
    }
}
