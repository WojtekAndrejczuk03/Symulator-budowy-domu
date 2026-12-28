namespace HouseBuilder.View
{
    /// <summary>How far a roof reaches past each side of the area it covers, in meters.</summary>
    public readonly struct RoofOverhang
    {
        public float MinX { get; }
        public float MaxX { get; }
        public float MinZ { get; }
        public float MaxZ { get; }

        public RoofOverhang(float minX, float maxX, float minZ, float maxZ)
        {
            MinX = minX;
            MaxX = maxX;
            MinZ = minZ;
            MaxZ = maxZ;
        }
    }
}
