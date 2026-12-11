using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Adds or removes footprint cells as one undo step. Walls are not generated: the player
    /// builds every wall with the wall tool. Walls left with no footprint cell on either side
    /// are removed together with the cells and come back on undo.
    /// </summary>
    public sealed class EditFootprintCommand : ICommand
    {
        private readonly ICommand _cellsCommand;
        private readonly List<WallData> _removedWalls = new List<WallData>();

        public int Floor { get; }

        private EditFootprintCommand(int floor, ICommand cellsCommand)
        {
            Floor = floor;
            _cellsCommand = cellsCommand;
        }

        public static EditFootprintCommand Add(int floor, IEnumerable<Vector2Int> cells) =>
            new EditFootprintCommand(floor, new AddCellsCommand(floor, cells));

        public static EditFootprintCommand Remove(int floor, IEnumerable<Vector2Int> cells) =>
            new EditFootprintCommand(floor, new RemoveCellsCommand(floor, cells));

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);
            _removedWalls.Clear();

            if (!_cellsCommand.Do(building))
            {
                return false;
            }

            foreach (WallData wall in new List<WallData>(floor.Walls))
            {
                if (!floor.HasCell(wall.Edge.Cell) && !floor.HasCell(wall.Edge.OtherCell))
                {
                    RemoveWall(floor, wall);
                }
            }

            return true;
        }

        public void Undo(BuildingData building)
        {
            FloorData floor = building.GetFloor(Floor);

            foreach (WallData wall in _removedWalls)
            {
                floor.SetWall(wall);
            }

            _cellsCommand.Undo(building);
        }

        private void RemoveWall(FloorData floor, WallData wall)
        {
            floor.RemoveWall(wall.Edge, out _);
            _removedWalls.Add(wall);
        }
    }
}
