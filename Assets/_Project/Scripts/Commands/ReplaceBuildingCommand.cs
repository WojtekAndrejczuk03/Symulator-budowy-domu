using System;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Replaces the whole building, e.g. with a loaded save. An ordinary undo step,
    /// so loading by mistake loses nothing.
    /// </summary>
    public sealed class ReplaceBuildingCommand : ICommand
    {
        private readonly BuildingSnapshot _after;
        private BuildingSnapshot _before;

        public int Floor => BuildingData.AllFloors;

        public ReplaceBuildingCommand(BuildingSnapshot building)
        {
            _after = building ?? throw new ArgumentNullException(nameof(building));
        }

        public bool Do(BuildingData building)
        {
            _before = BuildingSnapshot.Capture(building);
            building.Restore(_after);
            return true;
        }

        public void Undo(BuildingData building) => building.Restore(_before);
    }
}
