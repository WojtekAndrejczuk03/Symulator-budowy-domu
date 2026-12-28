using System;
using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A straight flight of stairs from one storey to the next: one cell wide and
    /// <see cref="LengthInCells"/> long. Immutable.
    /// </summary>
    public readonly struct StairsData : IEquatable<StairsData>
    {
        /// <summary>Cells covered along the climb. With 3 m storeys the slope stays below 45 degrees.</summary>
        public const int LengthInCells = 4;

        /// <summary>Number of directions R cycles through.</summary>
        public const int DirectionCount = 4;

        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        /// <summary>The cell where the climb starts.</summary>
        public Vector2Int Start { get; }

        /// <summary>Quarter turns clockwise from +Z: 0 = +Z, 1 = +X, 2 = -Z, 3 = -X.</summary>
        public int Direction { get; }

        public StairsData(Vector2Int start, int direction)
        {
            if (direction < 0 || direction >= DirectionCount)
            {
                throw new ArgumentOutOfRangeException(nameof(direction), direction, "Direction must be in range 0..3.");
            }

            Start = start;
            Direction = direction;
        }

        /// <summary>Unit grid direction of the climb.</summary>
        public Vector2Int Step => Directions[Direction];

        /// <summary>
        /// All covered cells, from the lowest to the highest. The slab above is open over all of them:
        /// already at the end of the first cell the player would hit the ceiling.
        /// </summary>
        public IEnumerable<Vector2Int> Cells()
        {
            for (int i = 0; i < LengthInCells; i++)
            {
                yield return Start + Directions[Direction] * i;
            }
        }

        public bool Contains(Vector2Int cell)
        {
            foreach (Vector2Int own in Cells())
            {
                if (own == cell)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True if the edge lies across the stairs, between two of their cells.</summary>
        public bool IsCrossedBy(EdgeId edge) => Contains(edge.Cell) && Contains(edge.OtherCell);

        public bool Equals(StairsData other) => Start == other.Start && Direction == other.Direction;

        public override bool Equals(object obj) => obj is StairsData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Start, Direction);

        public static bool operator ==(StairsData a, StairsData b) => a.Equals(b);

        public static bool operator !=(StairsData a, StairsData b) => !a.Equals(b);

        public override string ToString() => $"Stairs({Start}, direction {Direction})";
    }
}
