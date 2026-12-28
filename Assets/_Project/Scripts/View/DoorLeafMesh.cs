using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of a door leaf in hinge space: the hinge line is the local Y axis, the leaf
    /// extends along +X from it, from the floor (Y = 0) up, centered on Z = 0.
    /// Variant 0 is solid wood, the others have glass: in the upper part (1), from top to bottom
    /// with bars (2) or a small window (3).
    /// Submeshes follow <see cref="WallMeshBuilder"/>.
    /// </summary>
    public static class DoorLeafMesh
    {
        private const int FullGlassBars = 2;

        public static float Width => WallStyle.OpeningWidth - 2f * WallStyle.LeafGap;
        public static float Height => WallStyle.OpeningTop - WallStyle.LeafGap;

        public static void Build(Mesh mesh, int variant)
        {
            var data = new MeshData(WallMeshBuilder.SubmeshCount);
            float width = Width;
            float height = Height;

            if (variant == 0)
            {
                Wood(data, 0f, width, 0f, height);
            }
            else
            {
                bool isSmall = variant == 3;
                float border = isSmall ? WallStyle.LeafSmallGlassBorder : WallStyle.LeafGlassBorder;
                float glassBottom = isSmall ? WallStyle.LeafSmallGlassBottom
                    : variant == 2 ? WallStyle.LeafFullGlassBottom : WallStyle.LeafGlassBottom;
                float glassTop = isSmall ? WallStyle.LeafSmallGlassTop : height - WallStyle.LeafGlassBorder;

                Wood(data, 0f, width, 0f, glassBottom);                     // bottom panel
                Wood(data, 0f, width, glassTop, height);                    // top rail
                Wood(data, 0f, border, glassBottom, glassTop);              // stiles beside the glass
                Wood(data, width - border, width, glassBottom, glassTop);

                if (variant == 2)
                {
                    float halfBar = WallStyle.MuntinWidth / 2f;
                    for (int i = 1; i <= FullGlassBars; i++)
                    {
                        float bar = Mathf.Lerp(glassBottom, glassTop, i / (FullGlassBars + 1f));
                        Wood(data, border, width - border, bar - halfBar, bar + halfBar);
                    }
                }

                Vector3 glassSize = new Vector3(width - 2f * border, glassTop - glassBottom, WallStyle.GlassThickness);
                Vector3 glassCenter = new Vector3(width / 2f, (glassBottom + glassTop) / 2f, 0f);
                RoundedBoxMesh.Append(data, glassCenter, glassSize, 0f, WallStyle.RoundingSegments,
                    WallMeshBuilder.GlassSubmesh);
            }

            data.ApplyTo(mesh);
        }

        private static void Wood(MeshData data, float left, float right, float bottom, float top)
        {
            var center = new Vector3((left + right) / 2f, (bottom + top) / 2f, 0f);
            var size = new Vector3(right - left, top - bottom, WallStyle.LeafThickness);
            RoundedBoxMesh.Append(data, center, size, WallStyle.LeafRadius, WallStyle.RoundingSegments,
                WallMeshBuilder.WoodSubmesh);
        }
    }
}
