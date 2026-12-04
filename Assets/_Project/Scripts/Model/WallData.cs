using System;

namespace HouseBuilder.Model
{
    /// <summary>
    /// One wall module standing on one edge of the grid. Immutable: to change a wall,
    /// place a new one on the same edge.
    /// </summary>
    public readonly struct WallData : IEquatable<WallData>
    {
        public EdgeId Edge { get; }
        public WallModule Module { get; }

        /// <summary>Visual variant of the module (e.g. window type), chosen with Q / E.</summary>
        public int Variant { get; }

        /// <summary>True for walls generated from the outline, false for interior walls.</summary>
        public bool Exterior { get; }

        public WallData(EdgeId edge, WallModule module, int variant = 0, bool exterior = false)
        {
            Edge = edge;
            Module = module;
            Variant = variant;
            Exterior = exterior;
        }

        public bool Equals(WallData other) =>
            Edge == other.Edge && Module == other.Module
            && Variant == other.Variant && Exterior == other.Exterior;

        public override bool Equals(object obj) => obj is WallData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Edge, (int)Module, Variant, Exterior);

        public static bool operator ==(WallData a, WallData b) => a.Equals(b);

        public static bool operator !=(WallData a, WallData b) => !a.Equals(b);

        public override string ToString() =>
            $"Wall({Edge}, {Module}, variant {Variant}{(Exterior ? ", exterior" : "")})";
    }
}
