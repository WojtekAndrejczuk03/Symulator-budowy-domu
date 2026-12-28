namespace HouseBuilder.Model
{
    /// <summary>
    /// Where a fence can stand: on the ground of the plot, never beside a foundation cell.
    /// Walls need such a cell, so a wall and a fence can never share an edge.
    /// </summary>
    public static class FenceRules
    {
        public static bool CanStand(BuildingData building, EdgeId edge)
        {
            FloorData ground = building.GetFloor(0);
            return (GridMath.IsInsidePlot(edge.Cell) || GridMath.IsInsidePlot(edge.OtherCell))
                && !ground.HasCell(edge.Cell) && !ground.HasCell(edge.OtherCell);
        }

        /// <summary>
        /// True if placing the module would change something: panels go only on empty edges,
        /// a gate can also take the place of a panel.
        /// </summary>
        public static bool CanPlace(BuildingData building, FenceData fence)
        {
            if (!CanStand(building, fence.Edge))
            {
                return false;
            }

            return !building.TryGetFence(fence.Edge, out FenceData existing)
                || (fence.Kind == FenceKind.Gate && existing.Kind == FenceKind.Panel);
        }
    }
}
