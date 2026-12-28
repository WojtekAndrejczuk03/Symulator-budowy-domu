using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of one roof. Local X / Z are world coordinates, height 0 is the top of the
    /// storey's walls (see <see cref="BaseElevation"/>). Used by the building view and the roof tool's preview.
    /// </summary>
    public static class RoofMeshBuilder
    {
        /// <summary>Slopes of a gable roof, covered with tiles.</summary>
        public const int TileSubmesh = 0;

        /// <summary>Gable walls, finished like the walls below.</summary>
        public const int WallSubmesh = 1;

        /// <summary>Plain parts of a roof: edges, undersides and the whole flat roof.</summary>
        public const int TrimSubmesh = 2;

        /// <summary>The ceiling seen from inside.</summary>
        public const int CeilingSubmesh = 3;

        public const int SubmeshCount = 4;

        private const float Overhang = 0.35f;
        private const float FlatThickness = 0.2f;

        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        /// <summary>World height of the top of a storey's walls.</summary>
        public static float BaseElevation(int level) => GridMath.FloorElevation(level) + GridSettings.WallHeight;

        public static void Build(Mesh mesh, BuildingData building, int level, ResolvedRoof roof)
        {
            var data = new MeshData(SubmeshCount);
            if (roof.Kind == RoofKind.Gable)
            {
                AddGable(data, building, level, roof);
            }
            else
            {
                AddFlat(data, building, level, roof.Region);
            }

            data.ApplyTo(mesh);
        }

        private static void AddGable(MeshData data, BuildingData building, int level, ResolvedRoof roof)
        {
            CellRect bounds = roof.Region.Bounds;
            float size = GridSettings.CellSize;
            var overhang = new RoofOverhang(
                SideOverhang(building, level, roof.Region, Vector2Int.left),
                SideOverhang(building, level, roof.Region, Vector2Int.right),
                SideOverhang(building, level, roof.Region, Vector2Int.down),
                SideOverhang(building, level, roof.Region, Vector2Int.up));

            GableRoofMesh.Append(data, (Vector2)bounds.Min * size, (Vector2)(bounds.Max + Vector2Int.one) * size,
                roof.Data.RidgeAlongX, GridSettings.WallThickness / 2f, overhang, TileSubmesh, TrimSubmesh,
                WallSubmesh, CeilingSubmesh);
        }

        // No overhang on a side where the upper storey stands: it would stick into its rooms.
        private static float SideOverhang(BuildingData building, int level, RoofRegion region, Vector2Int side)
        {
            foreach (Vector2Int cell in region.Cells)
            {
                Vector2Int neighbor = cell + side;
                if (!region.Contains(neighbor) && RoofRegion.IsCovered(building, level, neighbor))
                {
                    return 0f;
                }
            }

            return Overhang;
        }

        // One box per cell, plus strips along the outline and squares filling the outer corners.
        private static void AddFlat(MeshData data, BuildingData building, int level, RoofRegion region)
        {
            float size = GridSettings.CellSize;
            foreach (Vector2Int cell in region.Cells)
            {
                var min = new Vector2(cell.x, cell.y) * size;
                Vector2 max = min + Vector2.one * size;
                AddTop(data, min, max);
                data.AddQuad(Vector3.down,
                    new Vector3(min.x, 0f, min.y), new Vector3(max.x, 0f, min.y),
                    new Vector3(max.x, 0f, max.y), new Vector3(min.x, 0f, max.y), CeilingSubmesh);

                for (int i = 0; i < Directions.Length; i++)
                {
                    Vector2Int side = Directions[i];
                    if (!HasOverhang(building, level, region, cell, side))
                    {
                        continue;
                    }

                    AddOverhang(data, min, max, side, Vector2Int.zero);

                    Vector2Int next = Directions[(i + 1) % Directions.Length];
                    if (HasOverhang(building, level, region, cell, next)
                        && !region.Contains(cell + side + next)
                        && !RoofRegion.IsCovered(building, level, cell + side + next))
                    {
                        AddOverhang(data, min, max, side, next);
                    }
                }
            }
        }

        private static bool HasOverhang(BuildingData building, int level, RoofRegion region, Vector2Int cell,
            Vector2Int side)
        {
            return !region.Contains(cell + side) && !RoofRegion.IsCovered(building, level, cell + side);
        }

        private static void AddTop(MeshData data, Vector2 min, Vector2 max)
        {
            data.AddQuad(Vector3.up,
                new Vector3(min.x, FlatThickness, min.y), new Vector3(min.x, FlatThickness, max.y),
                new Vector3(max.x, FlatThickness, max.y), new Vector3(max.x, FlatThickness, min.y), TrimSubmesh);
        }

        // A box outside the cell: next to one side, or at the corner between two sides.
        private static void AddOverhang(MeshData data, Vector2 min, Vector2 max, Vector2Int side, Vector2Int corner)
        {
            Vector2Int outward = side + corner;
            float x0 = outward.x > 0 ? max.x : outward.x < 0 ? min.x - Overhang : min.x;
            float x1 = outward.x > 0 ? max.x + Overhang : outward.x < 0 ? min.x : max.x;
            float z0 = outward.y > 0 ? max.y : outward.y < 0 ? min.y - Overhang : min.y;
            float z1 = outward.y > 0 ? max.y + Overhang : outward.y < 0 ? min.y : max.y;
            data.AddBox(new Vector3(x0, 0f, z0), new Vector3(x1, FlatThickness, z1), TrimSubmesh, withBottom: true);
        }
    }
}
