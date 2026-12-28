using HouseBuilder.View;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class BlobMeshTests
    {
        private static readonly Vector3 Center = new Vector3(1f, 2f, 3f);
        private static readonly Vector3 Radii = new Vector3(2f, 1f, 0.5f);

        private static MeshData Build()
        {
            var data = new MeshData();
            BlobMesh.Append(data, Center, Radii, 8, 12);
            return data;
        }

        [Test]
        public void Vertices_LieOnTheEllipsoid()
        {
            foreach (Vector3 vertex in Build().Vertices)
            {
                Vector3 local = vertex - Center;
                var unit = new Vector3(local.x / Radii.x, local.y / Radii.y, local.z / Radii.z);
                Assert.AreEqual(1f, unit.magnitude, 1e-4f);
            }
        }

        [Test]
        public void Triangles_FaceOutward()
        {
            MeshData data = Build();
            var triangles = data.GetTriangles(0);
            Assert.AreEqual((2 * 8 - 2) * 12 * 3, triangles.Count);

            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector3 a = data.Vertices[triangles[i]];
                Vector3 b = data.Vertices[triangles[i + 1]];
                Vector3 c = data.Vertices[triangles[i + 2]];
                Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - Center), 0f);
            }
        }
    }
}
