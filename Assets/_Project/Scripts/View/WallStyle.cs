using HouseBuilder.Model;

namespace HouseBuilder.View
{
    /// <summary>
    /// Look of wall modules: rounding, openings, frames and sills, in meters.
    /// Wall thickness and height are gameplay dimensions and live in <see cref="GridSettings"/>.
    /// Heights are measured from the storey's floor surface.
    /// </summary>
    public static class WallStyle
    {
        /// <summary>Radius of the rounded wall edges.</summary>
        public const float WallRadius = 0.04f;

        /// <summary>Steps along each rounded edge. More looks smoother but costs vertices.</summary>
        public const int RoundingSegments = 3;

        /// <summary>
        /// How far wall pieces above and below an opening reach into the wall beside it. Twice the radius
        /// hides the rounded ends inside the neighbor and fills the groove of its rounded edge.
        /// </summary>
        public const float PieceOverlap = WallRadius * 2f;

        /// <summary>
        /// Clear width of window and door openings. Leaves half a wall thickness on both sides of the module,
        /// so a perpendicular wall meeting at the module's corner never reaches into the opening.
        /// </summary>
        public const float OpeningWidth = GridSettings.CellSize - GridSettings.WallThickness;

        /// <summary>Top of window and door openings.</summary>
        public const float OpeningTop = 2.1f;

        /// <summary>Top of the window sill, where the window opening starts.</summary>
        public const float WindowSillHeight = 0.9f;

        /// <summary>Sill height of the tall window (variant 2).</summary>
        public const float LowSillHeight = 0.3f;

        /// <summary>Sill height of the small window (variant 3).</summary>
        public const float HighSillHeight = 1.4f;

        /// <summary>Width of the frame bars around an opening, on the wall face.</summary>
        public const float FrameWidth = 0.12f;

        /// <summary>How far the frame stands out from each face of the wall.</summary>
        public const float FrameProtrusion = 0.05f;

        /// <summary>Radius of the rounded frame and sill edges.</summary>
        public const float FrameRadius = 0.05f;

        /// <summary>How far the sill sticks out from each face of the wall.</summary>
        public const float SillOverhang = 0.1f;

        /// <summary>How far the sill reaches past the frame at its sides.</summary>
        public const float SillSideOverhang = 0.02f;

        /// <summary>Vertical thickness of the sill.</summary>
        public const float SillThickness = 0.07f;

        /// <summary>Flower box under a window (variant 0): depth from the wall, height and length.</summary>
        public const float FlowerBoxDepth = 0.24f;
        public const float FlowerBoxHeight = 0.18f;
        public const float FlowerBoxLength = 0.86f;
        public const float FlowerBoxRadius = 0.04f;

        /// <summary>Thickness of the window glass pane.</summary>
        public const float GlassThickness = 0.02f;

        /// <summary>Width of the bars dividing the window into four panes.</summary>
        public const float MuntinWidth = 0.06f;

        /// <summary>Depth of the bars dividing the window into four panes.</summary>
        public const float MuntinDepth = 0.06f;

        /// <summary>Thickness of a door leaf.</summary>
        public const float LeafThickness = 0.06f;

        /// <summary>Gap between a closed door leaf and the opening's sides and top.</summary>
        public const float LeafGap = 0.01f;

        /// <summary>Rounding of a door leaf's edges.</summary>
        public const float LeafRadius = 0.015f;

        /// <summary>Width of the wooden border around the glass of a glazed door (variant 1).</summary>
        public const float LeafGlassBorder = 0.12f;

        /// <summary>Height above the floor where the glass of a glazed door starts.</summary>
        public const float LeafGlassBottom = 1.0f;

        /// <summary>Bottom of the glass of a fully glazed door (variant 2).</summary>
        public const float LeafFullGlassBottom = 0.25f;

        /// <summary>Bottom and top of the small window in a door (variant 3).</summary>
        public const float LeafSmallGlassBottom = 1.4f;
        public const float LeafSmallGlassTop = 1.8f;

        /// <summary>Width of the wood beside the small window in a door (variant 3).</summary>
        public const float LeafSmallGlassBorder = 0.18f;

        /// <summary>Angle of a fully open door leaf, in degrees.</summary>
        public const float DoorOpenAngle = 90f;
    }
}
