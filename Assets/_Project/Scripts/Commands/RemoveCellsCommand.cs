using System;
using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Removes cells from the footprint of a storey. Undo restores only the cells that
    /// were actually removed.
    /// </summary>
    public sealed class RemoveCellsCommand : ICommand
    {
        private readonly List<Vector2Int> _cells;
        private readonly List<Vector2Int> _removed = new List<Vector2Int>();

        public int Floor { get; }

        public RemoveCellsCommand(int floor, IEnumerable<Vector2Int> cells)
        {
            Floor = floor;
            _cells = new List<Vector2Int>(cells ?? throw new ArgumentNullException(nameof(cells)));
        }

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _removed.Clear();
            foreach (Vector2Int cell in _cells)
            {
                if (floor.RemoveCell(cell))
                {
                    _removed.Add(cell);
                }
            }

            return _removed.Count > 0;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            foreach (Vector2Int cell in _removed)
            {
                floor.AddCell(cell);
            }
        }
    }
}
