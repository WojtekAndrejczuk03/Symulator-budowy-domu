using System.Linq;
using HouseBuilder.View;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class GableRoofMeshTests
    {
        private const float HalfWall = 0.14f;
        private const float Overhang = 0.35f;

        private static MeshData Build(bool ridgeAlongX, RoofOverhang overhang)
        {
            var data = new MeshData(2);
            GableRoofMesh.Append(data, new Vector2(2f, 3f), new Vector2(8f, 7f), ridgeAlongX, HalfWall, overhang, 0, 1);
            return data;
        }

        private static RoofOverhang Everywhere => new RoofOverhang(Overhang, Overhang, Overhang, Overhang);

        [TestCase(true, 4f)]
        [TestCase(false, 6f)]
        public void Ridge_IsAsHighAsTheSpanRequires(bool ridgeAlongX, float span)
        {
            float top = Build(ridgeAlongX, Everywhere).Vertices.Max(v => v.y);

            Assert.AreEqual(GableRoofMesh.RidgeHeight(span, HalfWall) + GableRoofMesh.Thickness, top, 1e-4f);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Roof_ReachesPastTheAreaOnEverySide(bool ridgeAlongX)
        {
            MeshData data = Build(ridgeAlongX, Everywhere);

            Assert.AreEqual(2f - Overhang, data.Vertices.Min(v => v.x), 1e-4f);
            Assert.AreEqual(8f + Overhang, data.Vertices.Max(v => v.x), 1e-4f);
            Assert.AreEqual(3f - Overhang, data.Vertices.Min(v => v.z), 1e-4f);
            Assert.AreEqual(7f + Overhang, data.Vertices.Max(v => v.z), 1e-4f);
        }

        [Test]
        public void SideWithoutOverhang_EndsAtTheArea()
        {
            MeshData data = Build(true, new RoofOverhang(0f, Overhang, Overhang, Overhang));

            Assert.AreEqual(2f, data.Vertices.Min(v => v.x), 1e-4f);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Triangles_FaceTheSameWayAsTheirNormals(bool ridgeAlongX)
        {
            MeshData data = Build(ridgeAlongX, Everywhere);

            for (int submesh = 0; submesh < data.SubmeshCount; submesh++)
            {
                var triangles = data.GetTriangles(submesh);
                for (int i = 0; i < triangles.Count; i += 3)
                {
                    Vector3 a = data.Vertices[triangles[i]];
                    Vector3 face = Vector3.Cross(data.Vertices[triangles[i + 1]] - a, data.Vertices[triangles[i + 2]] - a);
                    Assert.Greater(Vector3.Dot(face.normalized, data.Normals[triangles[i]]), 0.99f);
                }
            }
        }
    }
}
