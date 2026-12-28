using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>Removes the roof over the part of the storey a cell lies in.</summary>
    public sealed class RemoveRoofCommand : ICommand
    {
        private readonly Vector2Int _cell;
        private List<RoofData> _before;

        public int Floor { get; }

        public RemoveRoofCommand(int floor, Vector2Int cell)
        {
            Floor = floor;
            _cell = cell;
        }

        public bool Do(BuildingData building)
        {
            if (!RoofRegion.TryFind(building, Floor, _cell, out RoofRegion region))
            {
                return false;
            }

            FloorData floor = building.GetFloor(Floor);
            _before = new List<RoofData>(floor.Roofs);
            List<RoofData> after = _before.FindAll(roof => !region.Contains(roof.Anchor));
            if (after.Count == _before.Count)
            {
                return false;
            }

            floor.SetRoofs(after);
            return true;
        }

        public void Undo(BuildingData building) => building.GetFloor(Floor).SetRoofs(_before);
    }
}
