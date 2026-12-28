using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// A smooth ellipsoid: the building block of tree crowns, bushes, clouds and hills.
    /// </summary>
    public static class BlobMesh
    {
        /// <param name="data">Receives the geometry.</param>
        /// <param name="center">Middle of the ellipsoid.</param>
        /// <param name="radii">Half of its size along each axis; all must be positive.</param>
        /// <param name="rings">Steps from the top to the bottom, at least 2.</param>
        /// <param name="segments">Steps around, at least 3.</param>
        /// <param name="submesh">Submesh that receives the triangles.</param>
        public static void Append(MeshData data, Vector3 center, Vector3 radii, int rings, int segments,
            int submesh = 0)
        {
            rings = Mathf.Max(2, rings);
            segments = Mathf.Max(3, segments);
            int first = data.Vertices.Count;

            for (int ring = 0; ring <= rings; ring++)
            {
                float polar = Mathf.PI * ring / rings;
                for (int segment = 0; segment <= segments; segment++)
                {
                    float around = 2f * Mathf.PI * segment / segments;
                    var direction = new Vector3(
                        Mathf.Sin(polar) * Mathf.Cos(around), Mathf.Cos(polar), Mathf.Sin(polar) * Mathf.Sin(around));
                    var normal = new Vector3(direction.x / radii.x, direction.y / radii.y, direction.z / radii.z);
                    data.AddVertex(center + Vector3.Scale(direction, radii), normal.normalized);
                }
            }

            int stride = segments + 1;
            for (int ring = 0; ring < rings; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int upper = first + ring * stride + segment;
                    int lower = upper + stride;

                    // At the poles one side of the quad has no length, so one triangle is enough.
                    if (ring > 0) data.AddTriangle(upper, upper + 1, lower + 1, submesh);
                    if (ring < rings - 1) data.AddTriangle(upper, lower + 1, lower, submesh);
                }
            }
        }
    }
}
