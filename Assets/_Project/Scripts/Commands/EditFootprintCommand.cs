using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Adds or removes footprint cells and keeps the exterior walls in step, as one undo step.
    /// Only edges touched by the change are updated:
    /// an edge that became part of the outline gets a solid exterior wall (if it is empty),
    /// an edge that stopped being outline loses its exterior wall, and any wall left with
    /// no cell on either side is removed. Walls the player erased on unchanged outline
    /// edges therefore stay erased.
    /// </summary>
    public sealed class EditFootprintCommand : ICommand
    {
        private readonly ICommand _cellsCommand;
        private readonly List<WallData> _addedWalls = new List<WallData>();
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
            _addedWalls.Clear();
            _removedWalls.Clear();

            HashSet<EdgeId> outlineBefore = OutlineOf(floor);
            if (!_cellsCommand.Do(building))
            {
                return false;
            }

            HashSet<EdgeId> outlineAfter = OutlineOf(floor);

            foreach (EdgeId edge in outlineAfter)
            {
                if (!outlineBefore.Contains(edge) && !floor.TryGetWall(edge, out _))
                {
                    var wall = new WallData(edge, WallModule.Solid, exterior: true);
                    floor.SetWall(wall);
                    _addedWalls.Add(wall);
                }
            }

            foreach (EdgeId edge in outlineBefore)
            {
                if (!outlineAfter.Contains(edge) && floor.TryGetWall(edge, out WallData wall) && wall.Exterior)
                {
                    RemoveWall(floor, wall);
                }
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

            foreach (WallData wall in _addedWalls)
            {
                floor.RemoveWall(wall.Edge, out _);
            }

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

        private static HashSet<EdgeId> OutlineOf(FloorData floor)
        {
            var edges = new HashSet<EdgeId>();
            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(floor.Cells))
            {
                edges.Add(outline.Edge);
            }

            return edges;
        }
    }
}
