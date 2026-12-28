using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Meshes of the picket fence. Panels and gate posts are centered on their edge and run along the
    /// local X axis, standing on Y = 0. The gate leaf is built in hinge space, extending along +X.
    /// Every module has a post at both ends; posts of neighboring modules coincide.
    /// </summary>
    public static class FenceMesh
    {
        public const float PostWidth = 0.12f;
        public const float PostHeight = 1.1f;

        private const float LeafGap = 0.015f;
        private const float PicketWidth = 0.13f;
        private const float PicketDepth = 0.06f;
        private const float PicketBottom = 0.08f;
        private const float PicketTop = 0.98f;
        private const int PicketCount = 4;
        private const float RailHeight = 0.09f;
        private const float RailDepth = 0.035f;
        private const float LowerRail = 0.3f;
        private const float UpperRail = 0.75f;
        private const float Radius = 0.03f;
        private const float RailRadius = 0.015f;
        private const int RoundingSegments = 2;

        /// <summary>Distance between the posts of one module.</summary>
        private const float ClearWidth = GridSettings.CellSize - PostWidth;

        public const float LeafWidth = ClearWidth - 2f * LeafGap;

        /// <summary>Local X of the gate's hinge, measured from the middle of the edge.</summary>
        public const float HingeOffset = -LeafWidth / 2f;

        public static void BuildPanel(Mesh mesh)
        {
            var data = new MeshData();
            AddPosts(data);
            AddPickets(data, -ClearWidth / 2f, ClearWidth);
            data.ApplyTo(mesh);
        }

        public static void BuildGatePosts(Mesh mesh)
        {
            var data = new MeshData();
            AddPosts(data);
            data.ApplyTo(mesh);
        }

        public static void BuildGateLeaf(Mesh mesh)
        {
            var data = new MeshData();
            AddPickets(data, 0f, LeafWidth);
            data.ApplyTo(mesh);
        }

        private static void AddPosts(MeshData data)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                AddBox(data, side * GridSettings.CellSize / 2f, 0f, PostHeight, PostWidth, PostWidth, Radius);
            }
        }

        private static void AddPickets(MeshData data, float left, float width)
        {
            float gap = (width - PicketCount * PicketWidth) / (PicketCount + 1);
            for (int i = 0; i < PicketCount; i++)
            {
                float x = left + gap + PicketWidth / 2f + i * (PicketWidth + gap);
                AddBox(data, x, PicketBottom, PicketTop, PicketWidth, PicketDepth, PicketDepth * 0.45f);
            }

            foreach (float height in new[] { LowerRail, UpperRail })
            {
                AddBox(data, left + width / 2f, height, height + RailHeight, width, RailDepth, RailRadius);
            }
        }

        private static void AddBox(MeshData data, float x, float bottom, float top, float width, float depth,
            float radius)
        {
            RoundedBoxMesh.Append(data, new Vector3(x, (bottom + top) / 2f, 0f),
                new Vector3(width, top - bottom, depth), radius, RoundingSegments, 0);
        }
    }
}
