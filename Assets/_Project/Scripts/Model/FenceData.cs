using System;

namespace HouseBuilder.Model
{
    /// <summary>One module of the fence around the house. Immutable, like <see cref="WallData"/>.</summary>
    public readonly struct FenceData : IEquatable<FenceData>
    {
        public EdgeId Edge { get; }
        public FenceKind Kind { get; }

        public FenceData(EdgeId edge, FenceKind kind)
        {
            Edge = edge;
            Kind = kind;
        }

        public bool Equals(FenceData other) => Edge == other.Edge && Kind == other.Kind;

        public override bool Equals(object obj) => obj is FenceData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Edge, (int)Kind);

        public static bool operator ==(FenceData a, FenceData b) => a.Equals(b);

        public static bool operator !=(FenceData a, FenceData b) => !a.Equals(b);

        public override string ToString() => $"Fence {Kind} {Edge}";
    }
}
