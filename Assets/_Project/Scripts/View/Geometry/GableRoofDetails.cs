using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// What makes a gable roof look hand-made: tiles, a row of ridge caps, round bars along the gable
    /// edges and a chimney. Only for looks; it lies on top of <see cref="GableRoofMesh"/>.
    /// </summary>
    public static class GableRoofDetails
    {
        // On a huge roof separate tiles would cost too much; it keeps the flat slope with a tile texture.
        private const int MaxTilesPerSlope = 2500;

        private const float EdgeRadius = 0.13f;
        private const float EdgeDrop = 0.05f;
        private const float CapLength = 0.55f;
        private const float CapRadius = 0.16f;
        private const float CapEndRadius = 0.13f;
        private const int Rings = 4;
        private const int Segments = 12;

        // Chimney: only on roofs at least this big, on one slope, away from the middle.
        private const float MinSizeWithChimney = 4f;
        private const float ChimneyAlong = 0.72f;
        private const float ChimneyFromRidge = 0.45f;
        private const float ChimneyWidth = 0.6f;
        private const float ChimneyAboveRidge = 0.45f;
        private const float ChimneyCapHeight = 0.18f;
        private const float ChimneyCapWidth = 0.8f;
        private const float ChimneyRounding = 0.06f;
        private const int RoundingSegments = 3;

        /// <param name="data">Receives the geometry.</param>
        /// <param name="shape">The roof to decorate.</param>
        /// <param name="firstTileSubmesh">First of the submeshes of <see cref="RoofTilesMesh"/>.</param>
        /// <param name="trimSubmesh">Submesh of the ridge and the edges.</param>
        /// <param name="chimneySubmesh">Submesh of the chimney.</param>
        /// <param name="chimneyCapSubmesh">Submesh of the top of the chimney.</param>
        public static void Append(MeshData data, GableRoofShape shape, int firstTileSubmesh, int trimSubmesh,
            int chimneySubmesh, int chimneyCapSubmesh)
        {
            AddTiles(data, shape, shape.EaveMin, firstTileSubmesh);
            AddTiles(data, shape, shape.EaveMax, firstTileSubmesh);

            // No bars where a taller storey stands; its wall closes the roof there.
            if (shape.Start < shape.AlongMin) AddGableEdge(data, shape, shape.Start, trimSubmesh);
            if (shape.End > shape.AlongMax) AddGableEdge(data, shape, shape.End, trimSubmesh);
            AddRidge(data, shape, trimSubmesh);

            if (shape.AlongMax - shape.AlongMin >= MinSizeWithChimney
                && shape.AcrossMax - shape.AcrossMin >= MinSizeWithChimney)
            {
                AddChimney(data, shape, chimneySubmesh, chimneyCapSubmesh);
            }
        }

        private static void AddTiles(MeshData data, GableRoofShape shape, float eave, int firstSubmesh)
        {
            Vector3 corner = shape.Point(eave, shape.Over(eave), shape.Start);
            Vector3 top = shape.Point(shape.Middle, shape.Over(shape.Middle), shape.Start);
            float width = shape.End - shape.Start;
            float length = Vector3.Distance(corner, top);
            if (RoofTilesMesh.Count(width, length) <= MaxTilesPerSlope)
            {
                RoofTilesMesh.Append(data, corner, shape.Point(0f, 0f, 1f), (top - corner) / length, width, length,
                    firstSubmesh);
            }
        }

        private static void AddGableEdge(MeshData data, GableRoofShape shape, float along, int submesh)
        {
            Vector3 top = shape.Point(shape.Middle, shape.Over(shape.Middle) - EdgeDrop, along);
            foreach (float eave in new[] { shape.EaveMin, shape.EaveMax })
            {
                TubeMesh.Append(data, shape.Point(eave, shape.Over(eave) - EdgeDrop, along), top, EdgeRadius,
                    EdgeRadius, Rings, Segments, submesh);
            }
        }

        // Caps get thinner towards one end, so each looks slid under the next one.
        private static void AddRidge(MeshData data, GableRoofShape shape, int submesh)
        {
            float length = shape.End - shape.Start;
            int count = Mathf.Max(1, Mathf.RoundToInt(length / CapLength));
            float height = shape.Over(shape.Middle);
            for (int i = 0; i < count; i++)
            {
                TubeMesh.Append(data,
                    shape.Point(shape.Middle, height, shape.Start + length * i / count),
                    shape.Point(shape.Middle, height, shape.Start + length * (i + 1) / count),
                    CapRadius, CapEndRadius, Rings, Segments, submesh);
            }
        }

        private static void AddChimney(MeshData data, GableRoofShape shape, int submesh, int capSubmesh)
        {
            float across = Mathf.Lerp(shape.Middle, shape.AcrossMin, ChimneyFromRidge);
            float along = Mathf.Lerp(shape.AlongMin, shape.AlongMax, ChimneyAlong);

            // Starts inside the slab, so nothing hangs under the ceiling of the attic.
            float bottom = shape.Under(across - ChimneyWidth / 2f);
            float top = shape.Over(shape.Middle) + ChimneyAboveRidge;

            RoundedBoxMesh.Append(data, shape.Point(across, (bottom + top) / 2f, along),
                new Vector3(ChimneyWidth, top - bottom, ChimneyWidth), ChimneyRounding, RoundingSegments, submesh);
            RoundedBoxMesh.Append(data, shape.Point(across, top, along),
                new Vector3(ChimneyCapWidth, ChimneyCapHeight, ChimneyCapWidth), ChimneyRounding, RoundingSegments,
                capSubmesh);
        }
    }
}
