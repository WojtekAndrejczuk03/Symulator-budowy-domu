using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of all walls of a storey: one box per wall module, centered on its
    /// edge, plus square posts where walls turn, branch or end (see <see cref="WallJoints"/>).
    /// Local height 0 is the storey's floor surface. Walls start at the bottom of the slab:
    /// the outer half of an exterior wall overhangs the slab edge and must reach the ground.
    /// </summary>
    public static class WallMeshBuilder
    {
        public static void Build(Mesh mesh, IReadOnlyCollection<WallData> walls)
        {
            float size = GridSettings.CellSize;
            float half = GridSettings.WallThickness / 2f;
            float height = GridSettings.WallHeight;
            var bottom = new Vector3(0f, -GridSettings.SlabThickness, 0f);
            var data = new MeshData();
            var edges = new List<EdgeId>(walls.Count);

            foreach (WallData wall in walls)
            {
                // Window and door modules get their own shapes later; for now every module is solid.
                EdgeId edge = wall.Edge;
                edges.Add(edge);

                Vector3 start = VertexPosition(edge.StartVertex);
                Vector3 end = VertexPosition(edge.EndVertex);
                Vector3 thickness = edge.Dir == EdgeDir.North ? new Vector3(0f, 0f, half) : new Vector3(half, 0f, 0f);

                data.AddBox(start - thickness + bottom, end + thickness + Vector3.up * height);
            }

            foreach (Vector2Int vertex in WallJoints.GetPostVertices(edges))
            {
                Vector3 center = VertexPosition(vertex);
                data.AddBox(center - new Vector3(half, 0f, half) + bottom, center + new Vector3(half, height, half));
            }

            data.ApplyTo(mesh);

            Vector3 VertexPosition(Vector2Int vertex) => new Vector3(vertex.x * size, 0f, vertex.y * size);
        }
    }
}
