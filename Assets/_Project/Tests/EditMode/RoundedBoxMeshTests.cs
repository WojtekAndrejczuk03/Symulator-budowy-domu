using System.Collections.Generic;
using HouseBuilder.View;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class RoundedBoxMeshTests
    {
        private const float Epsilon = 1e-4f;
        private const float MinTriangleArea = 1e-7f;

        private static readonly Vector3 WallSize = new Vector3(4f, 3f, 0.28f);

        private static MeshData Build(Vector3 size, float radius, int segments, Vector3 center = default)
        {
            var data = new MeshData();
            RoundedBoxMesh.Append(data, center, size, radius, segments);
            return data;
        }

        private static Bounds BoundsOf(MeshData data)
        {
            var bounds = new Bounds(data.Vertices[0], Vector3.zero);
            foreach (Vector3 vertex in data.Vertices)
            {
                bounds.Encapsulate(vertex);
            }

            return bounds;
        }

        private static IEnumerable<(Vector3 a, Vector3 b, Vector3 c)> Triangles(MeshData data)
        {
            IReadOnlyList<int> indices = data.GetTriangles(0);
            for (int i = 0; i < indices.Count; i += 3)
            {
                yield return (data.Vertices[indices[i]], data.Vertices[indices[i + 1]], data.Vertices[indices[i + 2]]);
            }
        }

        [TestCase(1)]
        [TestCase(3)]
        [TestCase(6)]
        public void Bounds_MatchSize(int segments)
        {
            var center = new Vector3(2f, 1.5f, -3f);
            Bounds bounds = BoundsOf(Build(WallSize, 0.04f, segments, center));

            Assert.That(Vector3.Distance(bounds.size, WallSize), Is.LessThan(Epsilon));
            Assert.That(Vector3.Distance(bounds.center, center), Is.LessThan(Epsilon));
        }

        [Test]
        public void Create_MeshBoundsMatchSize()
        {
            Mesh mesh = RoundedBoxMesh.Create(WallSize, 0.04f, 3);
            try
            {
                Assert.That(Vector3.Distance(mesh.bounds.size, WallSize), Is.LessThan(Epsilon));
                Assert.That(mesh.bounds.center.magnitude, Is.LessThan(Epsilon));
                Assert.AreEqual(RoundedBoxMesh.VertexCount(3), mesh.vertexCount);
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(8)]
        public void VertexAndTriangleCount_FollowSegments(int segments)
        {
            MeshData data = Build(WallSize, 0.04f, segments);

            Assert.AreEqual(RoundedBoxMesh.VertexCount(segments), data.Vertices.Count);
            Assert.AreEqual(RoundedBoxMesh.TriangleCount(segments) * 3, data.GetTriangles(0).Count);
            Assert.AreEqual(data.Vertices.Count, data.Normals.Count);
            Assert.AreEqual(data.Vertices.Count, data.Uvs.Count);
        }

        [TestCase(0f)]
        [TestCase(0.04f)]
        [TestCase(0.14f)] // as big as it gets for this size: the thin side is fully round
        [TestCase(5f)] // clamped
        public void HasNoDegenerateTriangles(float radius)
        {
            foreach ((Vector3 a, Vector3 b, Vector3 c) in Triangles(Build(WallSize, radius, 3)))
            {
                float area = Vector3.Cross(b - a, c - a).magnitude / 2f;
                Assert.That(area, Is.GreaterThan(MinTriangleArea), $"Degenerate triangle {a} {b} {c}");
            }
        }

        [Test]
        public void TrianglesFaceOutward()
        {
            MeshData data = Build(WallSize, 0.04f, 3);
            IReadOnlyList<int> indices = data.GetTriangles(0);

            for (int i = 0; i < indices.Count; i += 3)
            {
                Vector3 a = data.Vertices[indices[i]], b = data.Vertices[indices[i + 1]], c = data.Vertices[indices[i + 2]];
                Vector3 faceNormal = Vector3.Cross(b - a, c - a);
                Vector3 outward = (a + b + c) / 3f; // the box is centered on the origin

                Assert.That(Vector3.Dot(faceNormal, outward), Is.GreaterThan(0f), $"Triangle {i / 3} faces inward");
            }
        }

        [Test]
        public void Normals_AreUnitLengthAndPointOutward()
        {
            MeshData data = Build(WallSize, 0.04f, 3);

            for (int i = 0; i < data.Vertices.Count; i++)
            {
                Assert.That(data.Normals[i].magnitude, Is.EqualTo(1f).Within(Epsilon));
                Assert.That(Vector3.Dot(data.Normals[i], data.Vertices[i]), Is.GreaterThan(0f));
            }
        }

        [Test]
        public void SurfaceStaysOnTheRoundedShape()
        {
            const float radius = 0.1f;
            Vector3 inner = WallSize / 2f - Vector3.one * radius;
            MeshData data = Build(WallSize, radius, 4);

            // Every vertex lies exactly one radius away from the inner box, along its normal.
            for (int i = 0; i < data.Vertices.Count; i++)
            {
                Vector3 v = data.Vertices[i];
                var closest = new Vector3(
                    Mathf.Clamp(v.x, -inner.x, inner.x),
                    Mathf.Clamp(v.y, -inner.y, inner.y),
                    Mathf.Clamp(v.z, -inner.z, inner.z));

                Assert.That(Vector3.Distance(v, closest), Is.EqualTo(radius).Within(Epsilon));
                Assert.That(Vector3.Distance((v - closest).normalized, data.Normals[i]), Is.LessThan(Epsilon));
            }
        }

        [Test]
        public void ZeroRadius_IsPlainBox()
        {
            MeshData data = Build(Vector3.one, 0f, 3);

            Assert.AreEqual(24, data.Vertices.Count);
            Assert.AreEqual(12 * 3, data.GetTriangles(0).Count);
        }

        [Test]
        public void Append_WritesIntoChosenSubmesh()
        {
            var data = new MeshData(3);
            RoundedBoxMesh.Append(data, Vector3.zero, Vector3.one, 0.1f, 2, submesh: 2);

            Assert.IsEmpty(data.GetTriangles(0));
            Assert.IsEmpty(data.GetTriangles(1));
            Assert.AreEqual(RoundedBoxMesh.TriangleCount(2) * 3, data.GetTriangles(2).Count);
        }
    }
}
