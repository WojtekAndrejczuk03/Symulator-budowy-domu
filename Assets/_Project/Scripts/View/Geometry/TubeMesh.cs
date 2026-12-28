using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>A straight bar with a round section and round ends, e.g. the puffy edge of a roof.</summary>
    public static class TubeMesh
    {
        /// <param name="data">Receives the geometry.</param>
        /// <param name="from">Middle of the first round end.</param>
        /// <param name="to">Middle of the second round end.</param>
        /// <param name="fromRadius">Radius at the first end.</param>
        /// <param name="toRadius">Radius at the second end.</param>
        /// <param name="rings">Steps from the tip of an end to the straight part, at least 1.</param>
        /// <param name="segments">Steps around, at least 3.</param>
        /// <param name="submesh">Submesh that receives the triangles.</param>
        public static void Append(MeshData data, Vector3 from, Vector3 to, float fromRadius, float toRadius,
            int rings, int segments, int submesh = 0)
        {
            rings = Mathf.Max(1, rings);
            segments = Mathf.Max(3, segments);
            Vector3 axis = (to - from).normalized;
            Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            Vector3 up = Vector3.Cross(axis, side);

            int first = data.Vertices.Count;
            for (int ring = 0; ring <= rings; ring++)
            {
                AddRing(from, fromRadius, -Mathf.PI / 2f * (rings - ring) / rings);
            }

            for (int ring = 0; ring <= rings; ring++)
            {
                AddRing(to, toRadius, Mathf.PI / 2f * ring / rings);
            }

            int stride = segments + 1;
            int lastRing = 2 * rings + 1;
            for (int ring = 0; ring < lastRing; ring++)
            {
                for (int segment = 0; segment < segments; segment++)
                {
                    int near = first + ring * stride + segment;
                    int far = near + stride;

                    // At the tips one side of the quad has no length, so one triangle is enough.
                    if (ring > 0) data.AddTriangle(near, near + 1, far + 1, submesh);
                    if (ring < lastRing - 1) data.AddTriangle(near, far + 1, far, submesh);
                }
            }

            void AddRing(Vector3 center, float radius, float latitude)
            {
                for (int segment = 0; segment <= segments; segment++)
                {
                    float around = 2f * Mathf.PI * segment / segments;
                    Vector3 normal = (side * Mathf.Cos(around) + up * Mathf.Sin(around)) * Mathf.Cos(latitude)
                                     + axis * Mathf.Sin(latitude);
                    data.AddVertex(center + normal * radius, normal);
                }
            }
        }
    }
}
