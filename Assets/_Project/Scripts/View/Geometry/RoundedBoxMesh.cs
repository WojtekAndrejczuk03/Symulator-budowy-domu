using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Generates an axis-aligned box with rounded edges and corners, with smooth normals and
    /// world-aligned UVs. The surface is built from patches whose shared borders use identical
    /// positions and normals, so it shades without seams:
    /// 6 flat faces, 12 quarter-cylinders along the edges and 8 sphere octants at the corners.
    /// </summary>
    public static class RoundedBoxMesh
    {
        private const float MinExtent = 1e-5f;

        /// <summary>Creates a standalone mesh centered on the origin.</summary>
        public static Mesh Create(Vector3 size, float radius, int segments)
        {
            var data = new MeshData();
            Append(data, Vector3.zero, size, radius, segments);

            var mesh = new Mesh { name = "RoundedBox" };
            data.ApplyTo(mesh);
            return mesh;
        }

        /// <summary>
        /// Adds a rounded box to <paramref name="data"/>. The radius is clamped to half of the smallest
        /// side; a radius of 0 gives a plain box. Segments is the number of steps along each rounded edge.
        /// </summary>
        public static void Append(MeshData data, Vector3 center, Vector3 size, float radius, int segments,
            int submesh = 0)
        {
            Vector3 half = Abs(size) / 2f;
            float r = Mathf.Clamp(radius, 0f, Mathf.Min(half.x, Mathf.Min(half.y, half.z)));
            Vector3 inner = half - Vector3.one * r; // the box the rounding is wrapped around
            segments = Mathf.Max(1, segments);

            var builder = new Builder(data, center, inner, r, submesh);
            builder.AddFaces();

            if (r > MinExtent)
            {
                builder.AddEdges(segments);
                builder.AddCorners(segments);
            }
        }

        /// <summary>Number of vertices <see cref="Append"/> adds for a box with all sides longer than 2 × radius.</summary>
        public static int VertexCount(int segments)
        {
            int s = Mathf.Max(1, segments);
            return 6 * 4 + 12 * 2 * (s + 1) + 8 * (s + 1) * (s + 2) / 2;
        }

        /// <summary>Number of triangles <see cref="Append"/> adds for a box with all sides longer than 2 × radius.</summary>
        public static int TriangleCount(int segments)
        {
            int s = Mathf.Max(1, segments);
            return 6 * 2 + 12 * 2 * s + 8 * s * s;
        }

        private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        private readonly struct Builder
        {
            private static readonly Vector3[] Axes = { Vector3.right, Vector3.up, Vector3.forward };

            private readonly MeshData _data;
            private readonly Vector3 _center;
            private readonly Vector3 _inner;
            private readonly float _radius;
            private readonly int _submesh;

            public Builder(MeshData data, Vector3 center, Vector3 inner, float radius, int submesh)
            {
                _data = data;
                _center = center;
                _inner = inner;
                _radius = radius;
                _submesh = submesh;
            }

            // Flat part of each face: the inner box's face pushed out by the radius.
            public void AddFaces()
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    int u = (axis + 1) % 3;
                    int v = (axis + 2) % 3;
                    if (_inner[u] < MinExtent || _inner[v] < MinExtent)
                    {
                        continue; // fully rounded in this direction, nothing flat left
                    }

                    foreach (float sign in new[] { -1f, 1f })
                    {
                        Vector3 normal = Axes[axis] * sign;
                        Vector3 faceCenter = normal * (_inner[axis] + _radius);
                        Vector3 du = Axes[u] * _inner[u];
                        Vector3 dv = Axes[v] * _inner[v];

                        int a = Vertex(faceCenter - du - dv, normal);
                        int b = Vertex(faceCenter + du - dv, normal);
                        int c = Vertex(faceCenter + du + dv, normal);
                        int d = Vertex(faceCenter - du + dv, normal);
                        Quad(a, b, c, d);
                    }
                }
            }

            // Quarter-cylinders along the 12 edges of the inner box.
            public void AddEdges(int segments)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    if (_inner[axis] < MinExtent)
                    {
                        continue; // zero-length edge: the corner octants already meet
                    }

                    int u = (axis + 1) % 3;
                    int v = (axis + 2) % 3;
                    Vector3 along = Axes[axis] * _inner[axis];

                    foreach (float su in new[] { -1f, 1f })
                    foreach (float sv in new[] { -1f, 1f })
                    {
                        Vector3 edgeMiddle = Axes[u] * (su * _inner[u]) + Axes[v] * (sv * _inner[v]);
                        int previousStart = -1, previousEnd = -1;

                        for (int k = 0; k <= segments; k++)
                        {
                            Vector3 normal = ArcDirection(Axes[u] * su, Axes[v] * sv, k, segments);
                            int start = Vertex(edgeMiddle - along + normal * _radius, normal);
                            int end = Vertex(edgeMiddle + along + normal * _radius, normal);

                            if (k > 0)
                            {
                                Quad(previousStart, previousEnd, end, start);
                            }

                            previousStart = start;
                            previousEnd = end;
                        }
                    }
                }
            }

            // Sphere octants at the 8 corners, as a triangular grid: vertex (i, j, k) with i + j + k = segments
            // points along normalize(i, j, k), so its borders match the edge arcs exactly.
            public void AddCorners(int segments)
            {
                int s = segments;
                var indices = new int[s + 1, s + 1];

                foreach (float sx in new[] { -1f, 1f })
                foreach (float sy in new[] { -1f, 1f })
                foreach (float sz in new[] { -1f, 1f })
                {
                    var corner = new Vector3(sx * _inner.x, sy * _inner.y, sz * _inner.z);

                    for (int i = 0; i <= s; i++)
                    {
                        for (int j = 0; j <= s - i; j++)
                        {
                            int k = s - i - j;
                            Vector3 normal = new Vector3(sx * i, sy * j, sz * k).normalized;
                            indices[i, j] = Vertex(corner + normal * _radius, normal);
                        }
                    }

                    for (int i = 0; i < s; i++)
                    {
                        for (int j = 0; j < s - i; j++)
                        {
                            Triangle(indices[i, j], indices[i + 1, j], indices[i, j + 1]);
                            if (i + j < s - 1)
                            {
                                Triangle(indices[i + 1, j], indices[i + 1, j + 1], indices[i, j + 1]);
                            }
                        }
                    }
                }
            }

            // Same parametrization as the corner grid border, so edge and corner vertices coincide.
            private static Vector3 ArcDirection(Vector3 from, Vector3 to, int step, int segments) =>
                (from * (segments - step) + to * step).normalized;

            private int Vertex(Vector3 localPosition, Vector3 normal) =>
                _data.AddVertex(_center + localPosition, normal);

            private void Quad(int a, int b, int c, int d)
            {
                Triangle(a, b, c);
                Triangle(a, c, d);
            }

            // Picks the winding from the vertex normals, so callers do not have to track orientation.
            private void Triangle(int a, int b, int c)
            {
                Vector3 pa = _data.Vertices[a], pb = _data.Vertices[b], pc = _data.Vertices[c];
                Vector3 faceNormal = Vector3.Cross(pb - pa, pc - pa);
                Vector3 vertexNormal = _data.Normals[a] + _data.Normals[b] + _data.Normals[c];

                if (Vector3.Dot(faceNormal, vertexNormal) >= 0f)
                {
                    _data.AddTriangle(a, b, c, _submesh);
                }
                else
                {
                    _data.AddTriangle(a, c, b, _submesh);
                }
            }
        }
    }
}
