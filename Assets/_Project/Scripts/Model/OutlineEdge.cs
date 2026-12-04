using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// Edge between an occupied cell and an empty one: part of the outline of a footprint.
    /// </summary>
    public readonly struct OutlineEdge
    {
        public EdgeId Edge { get; }

        /// <summary>The occupied cell next to the edge.</summary>
        public Vector2Int InsideCell { get; }

        /// <summary>Unit grid direction from the inside cell towards the empty one.</summary>
        public Vector2Int Outward { get; }

        public OutlineEdge(EdgeId edge, Vector2Int insideCell, Vector2Int outward)
        {
            Edge = edge;
            InsideCell = insideCell;
            Outward = outward;
        }

        public override string ToString() => $"Outline({Edge}, outward {Outward})";
    }
}
