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

        /// <summary>How a door hangs, chosen with R; see <see cref="DoorOrientation"/>. 0 for other modules.</summary>
        public int Orientation { get; }

        /// <summary>Paint or bricks, the same on both sides of the wall.</summary>
        public WallFinish Finish { get; }

        public WallData(EdgeId edge, WallModule module, int variant = 0, bool exterior = false, int orientation = 0,
            WallFinish finish = WallFinish.Cream)
        {
            Edge = edge;
            Module = module;
            Variant = variant;
            Exterior = exterior;
            Orientation = orientation;
            Finish = finish;
        }

        public WallData WithFinish(WallFinish finish) =>
            new WallData(Edge, Module, Variant, Exterior, Orientation, finish);

        public bool Equals(WallData other) =>
            Edge == other.Edge && Module == other.Module
            && Variant == other.Variant && Exterior == other.Exterior && Orientation == other.Orientation
            && Finish == other.Finish;

        public override bool Equals(object obj) => obj is WallData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Edge, (int)Module, Variant, Exterior, Orientation, (int)Finish);

        public static bool operator ==(WallData a, WallData b) => a.Equals(b);

        public static bool operator !=(WallData a, WallData b) => !a.Equals(b);

        public override string ToString() =>
            $"Wall({Edge}, {Module}, variant {Variant}, {Finish}, orientation {Orientation}{(Exterior ? ", exterior" : "")})";
    }
}
