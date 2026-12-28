using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>What goals of commissions measure on a building.</summary>
    public static class HouseMeasures
    {
        /// <summary>Foundation cells, terraces included.</summary>
        public static int GroundArea(BuildingData building) => building.GetFloor(0).Cells.Count;

        /// <summary>Cells of the storeys above the ground floor.</summary>
        public static int UpperArea(BuildingData building) => building.Floors.Skip(1).Sum(floor => floor.Cells.Count);

        public static int Modules(BuildingData building, WallModule module) =>
            building.Floors.Sum(floor => floor.Walls.Count(wall => wall.Module == module));

        public static int UpperWindows(BuildingData building) =>
            building.Floors.Skip(1).Sum(floor => floor.Walls.Count(wall => wall.Module == WallModule.Window));

        /// <summary>Doors leading out of the ground floor.</summary>
        public static int Entrances(BuildingData building)
        {
            FloorData ground = building.GetFloor(0);
            return OutlineService.GetOutlineEdges(ground.Cells).Count(outline =>
                ground.TryGetWall(outline.Edge, out WallData wall) && wall.Module == WallModule.Door);
        }

        /// <summary>Walls with the same storey on both sides.</summary>
        public static int InteriorWalls(BuildingData building) => building.Floors.Sum(floor =>
            floor.Walls.Count(wall => floor.HasCell(wall.Edge.Cell) && floor.HasCell(wall.Edge.OtherCell)));

        public static int Stairs(BuildingData building) => building.Floors.Sum(floor => floor.Stairs.Count);

        /// <summary>Roofs that are really seen as gable ones.</summary>
        public static int GableRoofs(BuildingData building) => building.Floors.Sum(floor =>
            ResolvedRoof.ForStorey(building, floor.Level).Count(roof => roof.Kind == RoofKind.Gable));

        public static int Gates(BuildingData building) => building.Fences.Count(fence => fence.Kind == FenceKind.Gate);

        /// <summary>1 if the ground floor is something else than one full rectangle.</summary>
        public static int IsNotRectangle(BuildingData building)
        {
            IReadOnlyCollection<Vector2Int> cells = building.GetFloor(0).Cells;
            return CellRect.TryGetBounds(cells, out CellRect bounds) && bounds.CellCount != cells.Count ? 1 : 0;
        }

        /// <summary>Outline edges with a wall, out of all outline edges of every storey.</summary>
        public static GoalProgress OuterWalls(BuildingData building)
        {
            int all = 0;
            int walled = 0;
            foreach (FloorData floor in building.Floors)
            {
                foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(floor.Cells))
                {
                    all++;
                    walled += floor.TryGetWall(outline.Edge, out _) ? 1 : 0;
                }
            }

            return GoalProgress.AtLeast(walled, Mathf.Max(1, all));
        }

        /// <summary>Cells under a roof, out of all cells with no storey above them.</summary>
        public static GoalProgress RoofedArea(BuildingData building)
        {
            int open = 0;
            int roofed = 0;
            foreach (FloorData floor in building.Floors)
            {
                open += floor.Cells.Count(cell => !RoofRegion.IsCovered(building, floor.Level, cell));
                roofed += ResolvedRoof.ForStorey(building, floor.Level).Sum(roof => roof.Region.Cells.Count);
            }

            return GoalProgress.AtLeast(roofed, Mathf.Max(1, open));
        }

        /// <summary>1 if nobody can walk from the house to the end of the plot without crossing the fence.</summary>
        public static int IsFenced(BuildingData building)
        {
            var reached = new HashSet<Vector2Int>(building.GetFloor(0).Cells);
            if (reached.Count == 0)
            {
                return 0;
            }

            var pending = new Queue<Vector2Int>(reached);
            while (pending.Count > 0)
            {
                Vector2Int cell = pending.Dequeue();
                if (!GridMath.IsInsidePlot(cell))
                {
                    return 0;
                }

                Visit(new EdgeId(cell, EdgeDir.North), cell + Vector2Int.up);
                Visit(new EdgeId(cell, EdgeDir.East), cell + Vector2Int.right);
                Visit(new EdgeId(cell + Vector2Int.down, EdgeDir.North), cell + Vector2Int.down);
                Visit(new EdgeId(cell + Vector2Int.left, EdgeDir.East), cell + Vector2Int.left);
            }

            return 1;

            void Visit(EdgeId edge, Vector2Int next)
            {
                if (!building.TryGetFence(edge, out _) && reached.Add(next))
                {
                    pending.Enqueue(next);
                }
            }
        }
    }
}
