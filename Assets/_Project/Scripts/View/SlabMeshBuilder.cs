using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of a slab (foundation or ceiling) from occupied cells:
    /// one top quad per cell and a side quad on every outline edge. The slab spans
    /// local heights 0..<see cref="GridSettings.SlabThickness"/>; the bottom face
    /// is optional, because a ceiling is seen from below and a foundation never is.
    /// </summary>
    public static class SlabMeshBuilder
    {
        public static void Build(Mesh mesh, IReadOnlyCollection<Vector2Int> cells, bool withBottom = false)
        {
            float size = GridSettings.CellSize;
            float top = GridSettings.SlabThickness;
            var data = new MeshData();

            foreach (Vector2Int cell in cells)
            {
                float x = cell.x * size;
                float z = cell.y * size;
                data.AddQuad(Vector3.up,
                    new Vector3(x, top, z), new Vector3(x, top, z + size),
                    new Vector3(x + size, top, z + size), new Vector3(x + size, top, z));

                if (withBottom)
                {
                    data.AddQuad(Vector3.down,
                        new Vector3(x, 0f, z), new Vector3(x + size, 0f, z),
                        new Vector3(x + size, 0f, z + size), new Vector3(x, 0f, z + size));
                }
            }

            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(cells))
            {
                var outward = new Vector3(outline.Outward.x, 0f, outline.Outward.y);

                // Walk along the edge so that the quad faces outward (clockwise seen from outside).
                var along = new Vector3(-outline.Outward.y, 0f, outline.Outward.x) * (size / 2f);
                Vector3 center = GridMath.EdgeCenter(outline.Edge, 0f);
                Vector3 from = center - along;
                Vector3 to = center + along;

                data.AddQuad(outward, from, from + Vector3.up * top, to + Vector3.up * top, to);
            }

            data.ApplyTo(mesh);
        }
    }
}
