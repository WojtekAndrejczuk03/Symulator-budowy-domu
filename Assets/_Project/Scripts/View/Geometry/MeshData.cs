using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Collects vertices and triangles, split into submeshes (one per material), and writes them into a mesh.
    /// UVs are world-aligned (1 unit per meter), so textures tile evenly.
    /// </summary>
    public sealed class MeshData
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<int>[] _triangles;

        public MeshData(int submeshCount = 1)
        {
            _triangles = new List<int>[Mathf.Max(1, submeshCount)];
            for (int i = 0; i < _triangles.Length; i++)
            {
                _triangles[i] = new List<int>();
            }
        }

        public IReadOnlyList<Vector3> Vertices => _vertices;
        public IReadOnlyList<Vector3> Normals => _normals;
        public IReadOnlyList<Vector2> Uvs => _uvs;
        public int SubmeshCount => _triangles.Length;

        /// <summary>Vertex indices of a submesh, three per triangle.</summary>
        public IReadOnlyList<int> GetTriangles(int submesh) => _triangles[submesh];

        /// <summary>Adds a vertex and returns its index.</summary>
        public int AddVertex(Vector3 position, Vector3 normal) => AddVertex(position, normal, Uv(position, normal));

        /// <summary>Adds a vertex with its own UV, in meters, and returns its index.</summary>
        public int AddVertex(Vector3 position, Vector3 normal, Vector2 uv)
        {
            _vertices.Add(position);
            _normals.Add(normal);
            _uvs.Add(uv);
            return _vertices.Count - 1;
        }

        /// <summary>Adds a triangle. Its corners must go clockwise as seen from the front.</summary>
        public void AddTriangle(int a, int b, int c, int submesh = 0)
        {
            List<int> triangles = _triangles[submesh];
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        /// <summary>
        /// Adds a quad. Corners must go clockwise as seen from the side the normal points to.
        /// </summary>
        public void AddQuad(Vector3 normal, Vector3 a, Vector3 b, Vector3 c, Vector3 d, int submesh = 0)
        {
            int ia = AddVertex(a, normal);
            int ib = AddVertex(b, normal);
            int ic = AddVertex(c, normal);
            int id = AddVertex(d, normal);
            AddTriangle(ia, ib, ic, submesh);
            AddTriangle(ia, ic, id, submesh);
        }

        /// <summary>Adds an axis-aligned box, by default without its bottom face.</summary>
        public void AddBox(Vector3 min, Vector3 max, int submesh = 0, bool withBottom = false)
        {
            float x0 = min.x, y0 = min.y, z0 = min.z;
            float x1 = max.x, y1 = max.y, z1 = max.z;

            AddQuad(Vector3.up,
                new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0),
                submesh);
            AddQuad(Vector3.right,
                new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1),
                submesh);
            AddQuad(Vector3.left,
                new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0),
                submesh);
            AddQuad(Vector3.forward,
                new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1),
                submesh);
            AddQuad(Vector3.back,
                new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0),
                submesh);

            if (withBottom)
            {
                AddQuad(Vector3.down,
                    new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1),
                    submesh);
            }
        }

        /// <summary>Adds a copy of other geometry, turned and then moved, as part of one submesh.</summary>
        public void AddRotated(MeshData other, Quaternion rotation, Vector3 offset, int submesh = 0)
        {
            int first = _vertices.Count;
            for (int i = 0; i < other._vertices.Count; i++)
            {
                AddVertex(offset + rotation * other._vertices[i], rotation * other._normals[i], other._uvs[i]);
            }

            foreach (List<int> triangles in other._triangles)
            {
                foreach (int index in triangles)
                {
                    _triangles[submesh].Add(first + index);
                }
            }
        }

        public void ApplyTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = _vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.subMeshCount = _triangles.Length;
            for (int i = 0; i < _triangles.Length; i++)
            {
                mesh.SetTriangles(_triangles[i], i);
            }

            mesh.RecalculateBounds();
        }

        // Projects onto the plane the normal faces most, so each face gets undistorted 1 m tiling.
        private static Vector2 Uv(Vector3 point, Vector3 normal)
        {
            float ax = Mathf.Abs(normal.x), ay = Mathf.Abs(normal.y), az = Mathf.Abs(normal.z);
            if (ay >= ax && ay >= az) return new Vector2(point.x, point.z);
            if (ax >= az) return new Vector2(point.z, point.y);
            return new Vector2(point.x, point.y);
        }
    }
}
