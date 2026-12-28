using System;
using UnityEngine;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A roof over one connected part of a storey (see <see cref="RoofRegion"/>). Only one cell of that
    /// part is stored, so the roof follows the footprint when it changes. Immutable.
    /// </summary>
    public readonly struct RoofData : IEquatable<RoofData>
    {
        /// <summary>Number of roof colors.</summary>
        public const int ColorCount = 2;

        /// <summary>Any cell of the covered part.</summary>
        public Vector2Int Anchor { get; }

        public RoofKind Kind { get; }

        /// <summary>Direction of a gable roof's ridge: along X if true, along Z if false.</summary>
        public bool RidgeAlongX { get; }

        /// <summary>Index of the roof color.</summary>
        public int Color { get; }

        public RoofData(Vector2Int anchor, RoofKind kind, bool ridgeAlongX = false, int color = 0)
        {
            Anchor = anchor;
            Kind = kind;
            RidgeAlongX = ridgeAlongX;
            Color = color;
        }

        /// <summary>The same roof held by another cell.</summary>
        public RoofData WithAnchor(Vector2Int anchor) => new RoofData(anchor, Kind, RidgeAlongX, Color);

        public bool Equals(RoofData other) =>
            Anchor == other.Anchor && Kind == other.Kind && RidgeAlongX == other.RidgeAlongX && Color == other.Color;

        public override bool Equals(object obj) => obj is RoofData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Anchor, (int)Kind, RidgeAlongX, Color);

        public static bool operator ==(RoofData a, RoofData b) => a.Equals(b);

        public static bool operator !=(RoofData a, RoofData b) => !a.Equals(b);

        public override string ToString() =>
            $"Roof({Anchor}, {Kind}, ridge along {(RidgeAlongX ? "X" : "Z")}, color {Color})";
    }
}
