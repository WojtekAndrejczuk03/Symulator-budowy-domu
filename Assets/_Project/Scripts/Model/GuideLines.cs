using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Helper lines for drawing the foundation: the grid lines on which the existing
    /// footprint has outline edges. Extending them across the plot shows where a new
    /// rectangle lines up with the walls already drawn.
    /// Lines are given in grid units: X line k runs along Z at world x = k * CellSize,
    /// Z line k runs along X at world z = k * CellSize.
    /// </summary>
    public sealed class GuideLines
    {
        private readonly SortedSet<int> _xLines = new SortedSet<int>();
        private readonly SortedSet<int> _zLines = new SortedSet<int>();

        /// <summary>Lines running along Z, by their X coordinate.</summary>
        public IReadOnlyCollection<int> XLines => _xLines;

        /// <summary>Lines running along X, by their Z coordinate.</summary>
        public IReadOnlyCollection<int> ZLines => _zLines;

        /// <summary>True if there is no footprint to align to.</summary>
        public bool IsEmpty => _xLines.Count == 0 && _zLines.Count == 0;

        public static GuideLines FromCells(IEnumerable<Vector2Int> cells)
        {
            var guides = new GuideLines();
            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(cells))
            {
                EdgeId edge = outline.Edge;
                if (edge.Dir == EdgeDir.North)
                {
                    guides._zLines.Add(edge.Cell.y + 1);
                }
                else
                {
                    guides._xLines.Add(edge.Cell.x + 1);
                }
            }

            return guides;
        }

        public bool HasXLine(int x) => _xLines.Contains(x);
        public bool HasZLine(int z) => _zLines.Contains(z);
    }
}
