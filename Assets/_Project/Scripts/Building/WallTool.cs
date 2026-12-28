using System.Collections.Generic;
using HouseBuilder.Commands;
using HouseBuilder.Model;

namespace HouseBuilder.Building
{
    /// <summary>Draws walls. They go only on empty edges next to the footprint of the storey.</summary>
    public class WallTool : LineTool
    {
        public override string DisplayName => "Ściana";

        protected override float ElementHeight => GridSettings.WallHeight;
        protected override float ElementThickness => GridSettings.WallThickness;

        protected override float BaseHeight(int floor) => GridMath.FloorElevation(floor);

        protected override bool CanPlace(int floor, EdgeId edge) =>
            WallLine.CanPlaceWall(Building.GetFloor(floor), edge);

        protected override ICommand CreateCommand(int floor, IEnumerable<EdgeId> edges) =>
            new PlaceWallsCommand(floor, edges);
    }
}
