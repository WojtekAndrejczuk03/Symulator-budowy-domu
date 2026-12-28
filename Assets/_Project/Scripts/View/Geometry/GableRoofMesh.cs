using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Geometry of a gable roof over a rectangle: two sloped slabs meeting at the ridge, triangular walls
    /// closing both ends and a flat ceiling. Height 0 is the top of the walls the roof rests on.
    /// </summary>
    public static class GableRoofMesh
    {
        /// <summary>Rise of the slopes per meter.</summary>
        public const float Pitch = 0.7f;

        /// <summary>Vertical thickness of the sloped slabs.</summary>
        public const float Thickness = 0.16f;

        // End walls reach this far below the top of the walls, to cover their rounded edge.
        private const float EndWallDrop = 0.05f;

        /// <summary>Height of the ridge's underside for a given distance between the eaves walls.</summary>
        public static float RidgeHeight(float span, float halfWall) => (span / 2f + halfWall) * Pitch;

        /// <param name="data">Receives the geometry.</param>
        /// <param name="min">Lower X / Z corner of the covered area.</param>
        /// <param name="max">Upper X / Z corner of the covered area.</param>
        /// <param name="ridgeAlongX">Ridge direction: along X or along Z.</param>
        /// <param name="halfWall">How far the walls below stand out of the covered area.</param>
        /// <param name="overhang">How far the slabs reach past the covered area; 0 where a taller wall stands.</param>
        /// <param name="tileSubmesh">
        /// Submesh of the slopes seen from above. Their UVs run along the ridge (U) and up the slope from
        /// the eave (V), in meters, so rows of tiles are level and not stretched.
        /// </param>
        /// <param name="trimSubmesh">Submesh of the edges and undersides of the sloped slabs.</param>
        /// <param name="wallSubmesh">Submesh of the end walls.</param>
        /// <param name="ceilingSubmesh">Submesh of the flat ceiling under the roof.</param>
        public static void Append(MeshData data, Vector2 min, Vector2 max, bool ridgeAlongX, float halfWall,
            RoofOverhang overhang, int tileSubmesh, int trimSubmesh, int wallSubmesh, int ceilingSubmesh)
        {
            // "Across" runs from eave to eave, "along" follows the ridge.
            float acrossMin = ridgeAlongX ? min.y : min.x;
            float acrossMax = ridgeAlongX ? max.y : max.x;
            float alongMin = ridgeAlongX ? min.x : min.y;
            float alongMax = ridgeAlongX ? max.x : max.y;

            float eaveMin = acrossMin - (ridgeAlongX ? overhang.MinZ : overhang.MinX);
            float eaveMax = acrossMax + (ridgeAlongX ? overhang.MaxZ : overhang.MaxX);
            float overhangStart = ridgeAlongX ? overhang.MinX : overhang.MinZ;
            float overhangEnd = ridgeAlongX ? overhang.MaxX : overhang.MaxZ;
            float start = alongMin - overhangStart;
            float end = alongMax + overhangEnd;

            float middle = (acrossMin + acrossMax) / 2f;
            float halfSpan = (acrossMax - acrossMin) / 2f + halfWall;

            Vector3 Point(float across, float height, float along) =>
                ridgeAlongX ? new Vector3(along, height, across) : new Vector3(across, height, along);

            // The underside touches the top outer edge of the walls and climbs towards the middle.
            float Under(float across) => (halfSpan - Mathf.Abs(across - middle)) * Pitch;
            float Over(float across) => Under(across) + Thickness;

            AddSlope(eaveMin);
            AddSlope(eaveMax);

            // The end walls continue the walls below, unless a taller storey stands there.
            AddEndWall(alongMin - (overhangStart > 0f ? halfWall : 0f), -1f);
            AddEndWall(alongMax + (overhangEnd > 0f ? halfWall : 0f), 1f);

            AddFace(data, ceilingSubmesh, Vector3.down,
                Point(acrossMin, 0f, alongMin), Point(acrossMax, 0f, alongMin),
                Point(acrossMax, 0f, alongMax), Point(acrossMin, 0f, alongMax));

            void AddSlope(float eave)
            {
                Vector3 outward = Point(Mathf.Sign(eave - middle), 0f, 0f);
                AddTiles(eave);
                AddFace(data, trimSubmesh, Vector3.down,
                    Point(eave, Under(eave), start), Point(middle, Under(middle), start),
                    Point(middle, Under(middle), end), Point(eave, Under(eave), end));
                AddFace(data, trimSubmesh, outward,
                    Point(eave, Under(eave), start), Point(eave, Over(eave), start),
                    Point(eave, Over(eave), end), Point(eave, Under(eave), end));
                AddSlabEnd(start, -1f);
                AddSlabEnd(end, 1f);

                void AddSlabEnd(float along, float side)
                {
                    AddFace(data, trimSubmesh, Point(0f, 0f, side),
                        Point(eave, Under(eave), along), Point(eave, Over(eave), along),
                        Point(middle, Over(middle), along), Point(middle, Under(middle), along));
                }
            }

            void AddTiles(float eave)
            {
                Vector3 bottomStart = Point(eave, Over(eave), start);
                Vector3 topStart = Point(middle, Over(middle), start);
                Vector3 topEnd = Point(middle, Over(middle), end);
                Vector3 bottomEnd = Point(eave, Over(eave), end);
                float length = Vector3.Distance(bottomStart, topStart);

                Vector3 normal = Vector3.Cross(topStart - bottomStart, topEnd - bottomStart).normalized;
                bool facesUp = normal.y > 0f;
                normal = facesUp ? normal : -normal;

                int a = data.AddVertex(bottomStart, normal, new Vector2(start, 0f));
                int b = data.AddVertex(topStart, normal, new Vector2(start, length));
                int c = data.AddVertex(topEnd, normal, new Vector2(end, length));
                int d = data.AddVertex(bottomEnd, normal, new Vector2(end, 0f));
                data.AddTriangle(a, facesUp ? b : c, facesUp ? c : b, tileSubmesh);
                data.AddTriangle(a, facesUp ? c : d, facesUp ? d : c, tileSubmesh);
            }

            void AddEndWall(float along, float side)
            {
                Vector3 left = Point(middle - halfSpan, 0f, along);
                Vector3 top = Point(middle, Under(middle), along);
                Vector3 right = Point(middle + halfSpan, 0f, along);
                Vector3 normal = Point(0f, 0f, side);
                Vector3 drop = Vector3.down * EndWallDrop;
                AddFace(data, wallSubmesh, normal, left, right, right + drop, left + drop);

                int a = data.AddVertex(left, normal);
                int b = data.AddVertex(top, normal);
                int c = data.AddVertex(right, normal);
                if (Vector3.Dot(Vector3.Cross(top - left, right - left), normal) > 0f)
                {
                    data.AddTriangle(a, b, c, wallSubmesh);
                }
                else
                {
                    data.AddTriangle(a, c, b, wallSubmesh);
                }
            }
        }

        // Adds a flat quad facing the given side, whichever way round its corners are listed.
        private static void AddFace(MeshData data, int submesh, Vector3 facing, Vector3 a, Vector3 b, Vector3 c,
            Vector3 d)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (Vector3.Dot(normal, facing) >= 0f)
            {
                data.AddQuad(normal, a, b, c, d, submesh);
            }
            else
            {
                data.AddQuad(-normal, a, d, c, b, submesh);
            }
        }
    }
}
