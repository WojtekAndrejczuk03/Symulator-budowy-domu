using System;
using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Adds cells to the footprint of a storey. Undo removes only the cells that were
    /// actually added, so overlapping an existing foundation is safe.
    /// </summary>
    public sealed class AddCellsCommand : ICommand
    {
        private readonly List<Vector2Int> _cells;
        private readonly List<Vector2Int> _added = new List<Vector2Int>();

        public int Floor { get; }

        public AddCellsCommand(int floor, IEnumerable<Vector2Int> cells)
        {
            Floor = floor;
            _cells = new List<Vector2Int>(cells ?? throw new ArgumentNullException(nameof(cells)));
        }

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _added.Clear();
            foreach (Vector2Int cell in _cells)
            {
                if (floor.AddCell(cell))
                {
                    _added.Add(cell);
                }
            }

            return _added.Count > 0;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            foreach (Vector2Int cell in _added)
            {
                floor.RemoveCell(cell);
            }
        }
    }
}
