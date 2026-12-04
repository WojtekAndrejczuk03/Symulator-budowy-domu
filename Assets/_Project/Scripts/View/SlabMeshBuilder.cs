using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of a slab (foundation or ceiling) from occupied cells:
    /// one top quad per cell and a side quad on every outline edge. The slab spans
    /// local heights 0..<see cref="GridSettings.SlabThickness"/>; there is no bottom face.
    /// </summary>
    public static class SlabMeshBuilder
    {
        public static void Build(Mesh mesh, IReadOnlyCollection<Vector2Int> cells)
        {
            float size = GridSettings.CellSize;
            float top = GridSettings.SlabThickness;

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            foreach (Vector2Int cell in cells)
            {
                float x = cell.x * size;
                float z = cell.y * size;
                AddQuad(vertices, normals, uvs, triangles, Vector3.up,
                    new Vector3(x, top, z), new Vector3(x, top, z + size),
                    new Vector3(x + size, top, z + size), new Vector3(x + size, top, z));
            }

            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(cells))
            {
                var outward = new Vector3(outline.Outward.x, 0f, outline.Outward.y);

                // Walk along the edge so that the quad faces outward (clockwise seen from outside).
                var along = new Vector3(-outline.Outward.y, 0f, outline.Outward.x) * (size / 2f);
                Vector3 center = GridMath.EdgeCenter(outline.Edge, 0f);
                Vector3 from = center - along;
                Vector3 to = center + along;

                AddQuad(vertices, normals, uvs, triangles, outward,
                    from, from + Vector3.up * top, to + Vector3.up * top, to);
            }

            mesh.Clear();
            mesh.indexFormat = vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
        }

        // Corners in clockwise order as seen from the side the normal points to.
        private static void AddQuad(List<Vector3> vertices, List<Vector3> normals, List<Vector2> uvs,
            List<int> triangles, Vector3 normal, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);

            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
            }

            // World-aligned UVs, so textures tile at 1 unit per meter.
            bool horizontal = normal == Vector3.up;
            uvs.Add(Uv(a, horizontal));
            uvs.Add(Uv(b, horizontal));
            uvs.Add(Uv(c, horizontal));
            uvs.Add(Uv(d, horizontal));

            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }

        private static Vector2 Uv(Vector3 point, bool horizontal)
        {
            return horizontal ? new Vector2(point.x, point.z) : new Vector2(point.x + point.z, point.y);
        }
    }
}
