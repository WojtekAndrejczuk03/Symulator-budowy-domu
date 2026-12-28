using System.Collections.Generic;
using System.Linq;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Adds or removes footprint cells as one undo step. Walls are not generated: the player
    /// builds every wall with the wall tool. Walls left with no footprint cell on either side
    /// and stairs that lost any of their cells are removed together with the cells and come back on undo.
    /// A roof stays as long as any cell of the part it covered is left.
    /// </summary>
    public sealed class EditFootprintCommand : ICommand
    {
        private readonly ICommand _cellsCommand;
        private readonly List<WallData> _removedWalls = new List<WallData>();
        private readonly List<StairsData> _removedStairs = new List<StairsData>();
        private List<RoofData> _roofsBefore;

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
            _removedStairs.Clear();

            _roofsBefore = new List<RoofData>(floor.Roofs);
            List<ResolvedRoof> visibleRoofs = ResolvedRoof.ForStorey(building, Floor);

            if (!_cellsCommand.Do(building))
            {
                return false;
            }

            floor.SetRoofs(KeepRoofs(floor, _roofsBefore, visibleRoofs));

            foreach (WallData wall in new List<WallData>(floor.Walls))
            {
                if (!floor.HasCell(wall.Edge.Cell) && !floor.HasCell(wall.Edge.OtherCell))
                {
                    RemoveWall(floor, wall);
                }
            }

            foreach (StairsData stairs in new List<StairsData>(floor.Stairs))
            {
                if (!stairs.Cells().All(floor.HasCell))
                {
                    floor.RemoveStairs(stairs);
                    _removedStairs.Add(stairs);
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

            foreach (StairsData stairs in _removedStairs)
            {
                floor.AddStairs(stairs);
            }

            floor.SetRoofs(_roofsBefore);
            _cellsCommand.Undo(building);
        }

        // A roof whose anchor cell was removed is moved to the nearest remaining cell it covered.
        private static List<RoofData> KeepRoofs(FloorData floor, List<RoofData> roofs, List<ResolvedRoof> visibleRoofs)
        {
            var kept = new List<RoofData>();
            foreach (RoofData roof in roofs)
            {
                if (floor.HasCell(roof.Anchor))
                {
                    kept.Add(roof);
                    continue;
                }

                foreach (ResolvedRoof visible in visibleRoofs)
                {
                    List<Vector2Int> remaining = visible.Region.Cells.Where(floor.HasCell).ToList();
                    if (visible.Data == roof && remaining.Count > 0)
                    {
                        kept.Add(roof.WithAnchor(
                            remaining.OrderBy(cell => (cell - roof.Anchor).sqrMagnitude).First()));
                    }
                }
            }

            return kept;
        }

        private void RemoveWall(FloorData floor, WallData wall)
        {
            floor.RemoveWall(wall.Edge, out _);
            _removedWalls.Add(wall);
        }
    }
}
