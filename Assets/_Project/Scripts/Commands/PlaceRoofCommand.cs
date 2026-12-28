using System.Collections.Generic;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Puts a roof over the part of the storey its anchor lies in, replacing the roof already there.
    /// Changes nothing if the part cannot carry such a roof.
    /// </summary>
    public sealed class PlaceRoofCommand : ICommand
    {
        private readonly RoofData _roof;
        private List<RoofData> _before;

        public int Floor { get; }

        public PlaceRoofCommand(int floor, RoofData roof)
        {
            Floor = floor;
            _roof = roof;
        }

        public bool Do(BuildingData building)
        {
            if (!RoofRegion.TryFind(building, Floor, _roof.Anchor, out RoofRegion region)
                || (_roof.Kind == RoofKind.Gable && !region.IsRectangle))
            {
                return false;
            }

            FloorData floor = building.GetFloor(Floor);
            _before = new List<RoofData>(floor.Roofs);

            List<RoofData> replaced = _before.FindAll(roof => region.Contains(roof.Anchor));
            if (replaced.Count == 1 && replaced[0].WithAnchor(_roof.Anchor) == _roof)
            {
                return false;
            }

            List<RoofData> after = _before.FindAll(roof => !region.Contains(roof.Anchor));
            after.Add(_roof);
            floor.SetRoofs(after);
            return true;
        }

        public void Undo(BuildingData building) => building.GetFloor(Floor).SetRoofs(_before);
    }
}
