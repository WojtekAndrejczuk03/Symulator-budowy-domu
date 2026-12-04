using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Finds grid vertices that need a corner post. Walls are boxes exactly one edge long,
    /// so where walls turn, branch or end, a square post fills the gap at the vertex.
    /// A vertex where exactly two walls continue in a straight line needs no post.
    /// Vertex (x, y) is the corner at world (x * CellSize, y * CellSize).
    /// </summary>
    public static class WallJoints
    {
        [System.Flags]
        private enum Arms
        {
            None = 0,
            Left = 1,
            Right = 2,
            Down = 4,
            Up = 8
        }

        public static List<Vector2Int> GetPostVertices(IEnumerable<EdgeId> walls)
        {
            var arms = new Dictionary<Vector2Int, Arms>();

            foreach (EdgeId edge in walls)
            {
                // A North edge runs along X, an East edge along Z; from its start vertex it
                // goes right / up, from its end vertex left / down.
                bool alongX = edge.Dir == EdgeDir.North;
                AddArm(arms, edge.StartVertex, alongX ? Arms.Right : Arms.Up);
                AddArm(arms, edge.EndVertex, alongX ? Arms.Left : Arms.Down);
            }

            var posts = new List<Vector2Int>();
            foreach (KeyValuePair<Vector2Int, Arms> vertex in arms)
            {
                bool straight = vertex.Value == (Arms.Left | Arms.Right) || vertex.Value == (Arms.Down | Arms.Up);
                if (!straight)
                {
                    posts.Add(vertex.Key);
                }
            }

            return posts;
        }

        private static void AddArm(Dictionary<Vector2Int, Arms> arms, Vector2Int vertex, Arms arm)
        {
            arms.TryGetValue(vertex, out Arms existing);
            arms[vertex] = existing | arm;
        }
    }
}
