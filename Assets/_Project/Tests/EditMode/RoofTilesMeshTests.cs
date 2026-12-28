using System.Linq;
using HouseBuilder.View;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class RoofTilesMeshTests
    {
        private const float Width = 6f;
        private const float Length = 3.6f;

        private static readonly Vector3 Up = new Vector3(0f, 0.6f, 0.8f);
        private static readonly Vector3 Normal = new Vector3(0f, 0.8f, -0.6f);

        private static MeshData Build()
        {
            var data = new MeshData(RoofTilesMesh.ShadeCount);
            RoofTilesMesh.Append(data, Vector3.zero, Vector3.right, Up, Width, Length, 0);
            return data;
        }

        [Test]
        public void Tiles_CoverTheWholeSlope_WithoutPassingTheRidge()
        {
            MeshData data = Build();
            float[] heights = data.Vertices.Select(v => Vector3.Dot(v, Up)).ToArray();

            Assert.LessOrEqual(heights.Max(), Length + 0.03f);
            Assert.Greater(heights.Max(), Length - 0.1f);
            Assert.AreEqual(-RoofTilesMesh.Drip, heights.Min(), 0.04f);
            Assert.AreEqual(0f, data.Vertices.Min(v => v.x), 0.05f);
            Assert.AreEqual(Width, data.Vertices.Max(v => v.x), 0.05f);
        }

        [Test]
        public void Tiles_LieOnTheSlope()
        {
            float highest = Build().Vertices.Max(v => Vector3.Dot(v, Normal));

            Assert.That(highest, Is.InRange(0.07f, 0.2f));
        }

        [Test]
        public void Tiles_UseEveryShade()
        {
            MeshData data = Build();

            for (int shade = 0; shade < RoofTilesMesh.ShadeCount; shade++)
            {
                Assert.Greater(data.GetTriangles(shade).Count, 0);
            }
        }

        [Test]
        public void SameSlope_GetsTheSameTiles()
        {
            CollectionAssert.AreEqual(Build().Vertices, Build().Vertices);
        }

        [Test]
        public void VertexCount_MatchesTheTileCount()
        {
            Assert.AreEqual(0, Build().Vertices.Count % RoofTilesMesh.Count(Width, Length));
        }

        [Test]
        public void Tiles_FaceOutward() => AssertFacesMatchNormals(Build());

        [Test]
        public void Tube_ReachesPastItsEnds_AndFacesOutward()
        {
            var data = new MeshData();
            TubeMesh.Append(data, new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 5f), 0.2f, 0.1f, 4, 12);

            Assert.AreEqual(2.8f, data.Vertices.Min(v => v.z), 1e-4f);
            Assert.AreEqual(5.1f, data.Vertices.Max(v => v.z), 1e-4f);
            AssertFacesMatchNormals(data);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Details_FaceOutward_OnBothSlopes(bool ridgeAlongX)
        {
            var data = new MeshData(RoofTilesMesh.ShadeCount + 2);
            var shape = new GableRoofShape(new Vector2(2f, 3f), new Vector2(8f, 7f), ridgeAlongX, 0.14f,
                new RoofOverhang(0.35f, 0.35f, 0.35f, 0f));
            GableRoofDetails.Append(data, shape, 0, RoofTilesMesh.ShadeCount, RoofTilesMesh.ShadeCount + 1,
                RoofTilesMesh.ShadeCount + 1);

            AssertFacesMatchNormals(data);
        }

        private static void AssertFacesMatchNormals(MeshData data)
        {
            for (int submesh = 0; submesh < data.SubmeshCount; submesh++)
            {
                var triangles = data.GetTriangles(submesh);
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    Vector3 a = data.Vertices[triangles[i]];
                    Vector3 face = Vector3.Cross(data.Vertices[triangles[i + 1]] - a,
                        data.Vertices[triangles[i + 2]] - a);
                    Vector3 normal = data.Normals[triangles[i]] + data.Normals[triangles[i + 1]]
                                     + data.Normals[triangles[i + 2]];
                    if (face.sqrMagnitude > 1e-12f)
                    {
                        Assert.Greater(Vector3.Dot(face, normal), 0f);
                    }
                }
            }
        }
    }
}
