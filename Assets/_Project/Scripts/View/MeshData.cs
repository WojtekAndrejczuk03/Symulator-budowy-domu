using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Collects flat-shaded quads and boxes and writes them into a mesh.
    /// UVs are world-aligned (1 unit per meter), so textures tile evenly.
    /// </summary>
    public sealed class MeshData
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<int> _triangles = new List<int>();

        /// <summary>
        /// Adds a quad. Corners must go clockwise as seen from the side the normal points to.
        /// </summary>
        public void AddQuad(Vector3 normal, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start = _vertices.Count;
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            _vertices.Add(d);

            for (int i = 0; i < 4; i++)
            {
                _normals.Add(normal);
            }

            _uvs.Add(Uv(a, normal));
            _uvs.Add(Uv(b, normal));
            _uvs.Add(Uv(c, normal));
            _uvs.Add(Uv(d, normal));

            _triangles.Add(start);
            _triangles.Add(start + 1);
            _triangles.Add(start + 2);
            _triangles.Add(start);
            _triangles.Add(start + 2);
            _triangles.Add(start + 3);
        }

        /// <summary>Adds an axis-aligned box without its bottom face.</summary>
        public void AddBox(Vector3 min, Vector3 max)
        {
            float x0 = min.x, y0 = min.y, z0 = min.z;
            float x1 = max.x, y1 = max.y, z1 = max.z;

            AddQuad(Vector3.up,
                new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0));
            AddQuad(Vector3.right,
                new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1));
            AddQuad(Vector3.left,
                new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0));
            AddQuad(Vector3.forward,
                new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1));
            AddQuad(Vector3.back,
                new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0));
        }

        public void ApplyTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = _vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
        }

        private static Vector2 Uv(Vector3 point, Vector3 normal)
        {
            if (Mathf.Abs(normal.y) > 0.5f) return new Vector2(point.x, point.z);
            if (Mathf.Abs(normal.x) > 0.5f) return new Vector2(point.z, point.y);
            return new Vector2(point.x, point.y);
        }
    }
}
