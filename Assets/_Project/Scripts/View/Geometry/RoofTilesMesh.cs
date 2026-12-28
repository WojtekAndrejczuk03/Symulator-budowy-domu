using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Covers a slope with puffy tiles, rounded at the bottom, in overlapping rows shifted by half a tile.
    /// Tiles differ slightly in size, angle and shade, so the roof does not look printed.
    /// The same slope always gets the same tiles.
    /// </summary>
    public static class RoofTilesMesh
    {
        /// <summary>Tiles are split between this many submeshes, one per shade: normal, lighter, darker.</summary>
        public const int ShadeCount = 3;

        /// <summary>How far the lowest row hangs over the eave.</summary>
        public const float Drip = 0.06f;

        private const float TileWidth = 0.5f;
        private const float RowHeight = 0.36f;
        private const float TileLength = 0.62f;
        private const float TileHeight = 0.075f;

        // Lifts the lower end of a tile onto the row below, in degrees.
        private const float Tilt = 14f;

        // Shape of a tile: 1 is an ellipse, smaller values are closer to a box.
        private const float Roundness = 0.7f;
        private const float TopRoundness = 0.8f;

        private const int Rings = 4;
        private const int Segments = 14;

        // The surface continues a bit under the widest part, which hides the gap under the lower end.
        private const float LowestLatitude = -40f;

        private const float SizeVariation = 0.05f;
        private const float AngleVariation = 2.5f;
        private const float LiftVariation = 0.01f;
        private const double LighterShare = 0.22;
        private const double DarkerShare = 0.2;

        private static readonly Vector3[] TilePoints = new Vector3[(Rings + 1) * (Segments + 1)];
        private static readonly Vector3[] TileNormals = new Vector3[TilePoints.Length];

        static RoofTilesMesh()
        {
            var radii = new Vector3(TileWidth / 2f, TileHeight, TileLength / 2f);
            for (int ring = 0; ring <= Rings; ring++)
            {
                float latitude = Mathf.Lerp(90f, LowestLatitude, (float)ring / Rings) * Mathf.Deg2Rad;
                float cosLatitude = Mathf.Cos(latitude);
                float sinLatitude = Mathf.Sin(latitude);
                for (int segment = 0; segment <= Segments; segment++)
                {
                    float around = 2f * Mathf.PI * segment / Segments;
                    float cos = Mathf.Cos(around);
                    float sin = Mathf.Sin(around);
                    int index = ring * (Segments + 1) + segment;

                    // Points and normals of a superellipsoid.
                    float ringRadius = Power(cosLatitude, TopRoundness);
                    TilePoints[index] = new Vector3(
                        radii.x * ringRadius * Power(cos, Roundness),
                        radii.y * Power(sinLatitude, TopRoundness),
                        radii.z * ringRadius * Power(sin, Roundness));
                    float ringNormal = Power(cosLatitude, 2f - TopRoundness);
                    TileNormals[index] = new Vector3(
                        ringNormal * Power(cos, 2f - Roundness) / radii.x,
                        Power(sinLatitude, 2f - TopRoundness) / radii.y,
                        ringNormal * Power(sin, 2f - Roundness) / radii.z).normalized;
                }
            }
        }

        /// <summary>Number of tiles on a slope of the given size, in meters.</summary>
        public static int Count(float width, float length)
        {
            int rows = Rows(length);
            return rows * Columns(width) + rows / 2; // a shifted row has a half tile at both ends
        }

        /// <param name="data">Receives the geometry.</param>
        /// <param name="corner">Lower corner of the slope, on its surface.</param>
        /// <param name="along">Direction of the eave, away from the corner, normalized.</param>
        /// <param name="up">Direction up the slope, normalized.</param>
        /// <param name="width">Size of the slope along the eave.</param>
        /// <param name="length">Size of the slope from the eave to the ridge.</param>
        /// <param name="firstSubmesh">First of the <see cref="ShadeCount"/> submeshes of the shades.</param>
        public static void Append(MeshData data, Vector3 corner, Vector3 along, Vector3 up, float width,
            float length, int firstSubmesh)
        {
            int columns = Columns(width);
            int rows = Rows(length);
            float tileWidth = width / columns;
            float rowHeight = length / rows;
            Vector3 normal = Vector3.Cross(up, along);
            normal = normal.y < 0f ? -normal : normal;
            Quaternion slope = Quaternion.LookRotation(up, normal);
            var random = new System.Random(rows * 397 + columns);

            for (int row = 0; row < rows; row++)
            {
                bool shifted = row % 2 == 1;
                float bottom = row * rowHeight - Drip;
                float lengthScale = Mathf.Min(1f, (length - bottom) / TileLength);

                for (int column = 0; column < (shifted ? columns + 1 : columns); column++)
                {
                    bool half = shifted && (column == 0 || column == columns);
                    float center = column + (shifted ? 0f : 0.5f);
                    if (half)
                    {
                        center += column == 0 ? 0.25f : -0.25f;
                    }

                    float size = 1f - Next(0f, SizeVariation);
                    var scale = new Vector3(tileWidth / TileWidth * (half ? 0.5f : 1f), 1f, lengthScale) * size;
                    Vector3 position = corner + along * (center * tileWidth)
                                       + up * (bottom + TileLength * lengthScale / 2f)
                                       + normal * Next(-LiftVariation, LiftVariation);
                    Quaternion rotation = slope * Quaternion.Euler(Tilt, Next(-AngleVariation, AngleVariation), 0f);
                    AddTile(data, position, rotation, scale, firstSubmesh + NextShade());
                }
            }

            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

            int NextShade()
            {
                double value = random.NextDouble();
                if (value < LighterShare) return 1;
                return value < LighterShare + DarkerShare ? 2 : 0;
            }
        }

        private static int Columns(float width) => Mathf.Max(1, Mathf.RoundToInt(width / TileWidth));

        private static int Rows(float length) => Mathf.Max(1, Mathf.RoundToInt(length / RowHeight));

        private static void AddTile(MeshData data, Vector3 position, Quaternion rotation, Vector3 scale, int submesh)
        {
            int first = data.Vertices.Count;
            var normalScale = new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
            for (int i = 0; i < TilePoints.Length; i++)
            {
                data.AddVertex(position + rotation * Vector3.Scale(TilePoints[i], scale),
                    rotation * Vector3.Scale(TileNormals[i], normalScale).normalized);
            }

            const int stride = Segments + 1;
            for (int ring = 0; ring < Rings; ring++)
            {
                for (int segment = 0; segment < Segments; segment++)
                {
                    int upper = first + ring * stride + segment;
                    int lower = upper + stride;

                    // At the top one side of the quad has no length, so one triangle is enough.
                    if (ring > 0) data.AddTriangle(upper, upper + 1, lower + 1, submesh);
                    data.AddTriangle(upper, lower + 1, lower, submesh);
                }
            }
        }

        // Power of the absolute value that keeps the sign.
        private static float Power(float value, float exponent) =>
            Mathf.Sign(value) * Mathf.Pow(Mathf.Abs(value), exponent);
    }
}
