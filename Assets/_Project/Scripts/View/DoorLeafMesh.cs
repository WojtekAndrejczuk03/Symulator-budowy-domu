using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of a door leaf in hinge space: the hinge line is the local Y axis, the leaf
    /// extends along +X from it, from the floor (Y = 0) up, centered on Z = 0.
    /// Variant 0 is solid wood; variant 1 has a glass pane in its upper part.
    /// Submeshes follow <see cref="WallMeshBuilder"/>.
    /// </summary>
    public static class DoorLeafMesh
    {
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
                float border = WallStyle.LeafGlassBorder;
                float glassBottom = WallStyle.LeafGlassBottom;
                float glassTop = height - border;

                Wood(data, 0f, width, 0f, glassBottom);                     // bottom panel
                Wood(data, 0f, width, glassTop, height);                    // top rail
                Wood(data, 0f, border, glassBottom, glassTop);              // stiles beside the glass
                Wood(data, width - border, width, glassBottom, glassTop);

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
