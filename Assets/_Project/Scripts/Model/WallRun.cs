using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A straight, unbroken line of wall modules: consecutive edges with the same direction.
    /// Vertex (x, y) is the grid corner at world (x * CellSize, y * CellSize).
    /// </summary>
    public sealed class WallRun
    {
        public WallRun(Vector2Int start, EdgeDir dir, IReadOnlyList<WallData> walls)
        {
            Start = start;
            Dir = dir;
            Walls = walls;

            var modules = new WallModule[walls.Count];
            for (int i = 0; i < modules.Length; i++)
            {
                modules[i] = walls[i].Module;
            }

            Modules = modules;
        }

        /// <summary>Grid vertex where the run starts (its lower X / Z end).</summary>
        public Vector2Int Start { get; }

        /// <summary>North runs go along X, East runs along Z.</summary>
        public EdgeDir Dir { get; }

        /// <summary>The wall on each edge, in order from <see cref="Start"/>.</summary>
        public IReadOnlyList<WallData> Walls { get; }

        /// <summary>Module of each edge, in order from <see cref="Start"/>.</summary>
        public IReadOnlyList<WallModule> Modules { get; }

        /// <summary>Number of edges in the run.</summary>
        public int Length => Modules.Count;

        /// <summary>Grid step from one vertex of the run to the next.</summary>
        public Vector2Int Step => Dir == EdgeDir.North ? Vector2Int.right : Vector2Int.up;

        /// <summary>Grid vertex where the run ends.</summary>
        public Vector2Int End => Start + Step * Length;

        public override string ToString() => $"WallRun({Start} → {End}, {Dir}, {Length} modules)";
    }
}
