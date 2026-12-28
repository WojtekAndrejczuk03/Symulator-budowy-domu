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
    /// Cells of the storey above that lost their support are removed in the same way,
    /// and so is the fence standing where the foundation was laid.
    /// </summary>
    public sealed class EditFootprintCommand : ICommand
    {
        private readonly ICommand _cellsCommand;
        private readonly List<WallData> _removedWalls = new List<WallData>();
        private readonly List<StairsData> _removedStairs = new List<StairsData>();
        private readonly List<FenceData> _removedFences = new List<FenceData>();
        private List<RoofData> _roofsBefore;

        private readonly int _level;

        // Removes what was left hanging on the storey above; null if nothing was.
        private EditFootprintCommand _above;

        public int Floor => _above == null ? _level : BuildingData.AllFloors;

        private EditFootprintCommand(int floor, ICommand cellsCommand)
        {
            _level = floor;
            _cellsCommand = cellsCommand;
        }

        public static EditFootprintCommand Add(int floor, IEnumerable<Vector2Int> cells) =>
            new EditFootprintCommand(floor, new AddCellsCommand(floor, cells));

        public static EditFootprintCommand Remove(int floor, IEnumerable<Vector2Int> cells) =>
            new EditFootprintCommand(floor, new RemoveCellsCommand(floor, cells));

        public bool Do(BuildingData building)
        {
            FloorData floor = building.GetFloor(_level);
            _above = null;
            _removedWalls.Clear();
            _removedStairs.Clear();
            _removedFences.Clear();

            _roofsBefore = new List<RoofData>(floor.Roofs);
            List<ResolvedRoof> visibleRoofs = ResolvedRoof.ForStorey(building, _level);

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

            foreach (FenceData fence in new List<FenceData>(building.Fences))
            {
                if (!FenceRules.CanStand(building, fence.Edge))
                {
                    building.RemoveFence(fence.Edge);
                    _removedFences.Add(fence);
                }
            }

            RemoveUnsupportedCellsAbove(building);
            return true;
        }

        private void RemoveUnsupportedCellsAbove(BuildingData building)
        {
            int level = _level + 1;
            if (level >= building.Floors.Count)
            {
                return;
            }

            List<Vector2Int> hanging = building.GetFloor(level).Cells
                .Where(cell => !Storeys.IsSupported(building, level, cell)).ToList();
            if (hanging.Count > 0)
            {
                _above = Remove(level, hanging);
                _above.Do(building);
            }
        }

        public void Undo(BuildingData building)
        {
            _above?.Undo(building);
            FloorData floor = building.GetFloor(_level);

            foreach (WallData wall in _removedWalls)
            {
                floor.SetWall(wall);
            }

            foreach (StairsData stairs in _removedStairs)
            {
                floor.AddStairs(stairs);
            }

            foreach (FenceData fence in _removedFences)
            {
                building.SetFence(fence);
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
