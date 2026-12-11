using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Merges wall modules into straight runs, so the view can draw one continuous wall
    /// instead of a separate block per grid edge. Windows and doors stay part of their run.
    /// </summary>
    public static class WallRuns
    {
        /// <summary>
        /// Returns the maximal runs of consecutive collinear walls, ordered by direction,
        /// then by line, then by position along the line.
        /// </summary>
        public static List<WallRun> Build(IEnumerable<WallData> walls)
        {
            var modules = new Dictionary<EdgeId, WallModule>();
            foreach (WallData wall in walls)
            {
                modules[wall.Edge] = wall.Module;
            }

            var runs = new List<WallRun>();
            foreach (EdgeId edge in modules.Keys)
            {
                Vector2Int step = CellStep(edge.Dir);
                if (modules.ContainsKey(new EdgeId(edge.Cell - step, edge.Dir)))
                {
                    continue; // not the first edge of its run
                }

                var runModules = new List<WallModule>();
                for (var current = edge; modules.TryGetValue(current, out WallModule module);
                     current = new EdgeId(current.Cell + step, current.Dir))
                {
                    runModules.Add(module);
                }

                runs.Add(new WallRun(edge.StartVertex, edge.Dir, runModules));
            }

            runs.Sort(Compare);
            return runs;
        }

        // A North edge runs along X, so the next one in line belongs to the cell to the right;
        // an East edge runs along Z, so the next one belongs to the cell above.
        private static Vector2Int CellStep(EdgeDir dir) => dir == EdgeDir.North ? Vector2Int.right : Vector2Int.up;

        private static int Compare(WallRun a, WallRun b)
        {
            if (a.Dir != b.Dir) return a.Dir.CompareTo(b.Dir);

            // The line is the coordinate across the run, the position is the one along it.
            bool alongX = a.Dir == EdgeDir.North;
            int lineA = alongX ? a.Start.y : a.Start.x, lineB = alongX ? b.Start.y : b.Start.x;
            if (lineA != lineB) return lineA.CompareTo(lineB);

            int posA = alongX ? a.Start.x : a.Start.y, posB = alongX ? b.Start.x : b.Start.y;
            return posA.CompareTo(posB);
        }
    }
}
