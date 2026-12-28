using System.Collections.Generic;

namespace HouseBuilder.Model
{
    /// <summary>A roof matched with the cells it covers in the current state of the building.</summary>
    public readonly struct ResolvedRoof
    {
        public RoofData Data { get; }
        public RoofRegion Region { get; }

        /// <summary>
        /// The shape to show. A gable roof whose part stopped being a rectangle falls back to a flat one.
        /// </summary>
        public RoofKind Kind => Region.IsRectangle ? Data.Kind : RoofKind.Flat;

        public ResolvedRoof(RoofData data, RoofRegion region)
        {
            Data = data;
            Region = region;
        }

        /// <summary>
        /// All visible roofs of a storey. Roofs under an upper storey are skipped, and when two parts
        /// merged into one, only the older roof counts.
        /// </summary>
        public static List<ResolvedRoof> ForStorey(BuildingData building, int level)
        {
            var resolved = new List<ResolvedRoof>();
            foreach (RoofData roof in building.GetFloor(level).Roofs)
            {
                bool isTaken = resolved.Exists(other => other.Region.Contains(roof.Anchor));
                if (!isTaken && RoofRegion.TryFind(building, level, roof.Anchor, out RoofRegion region))
                {
                    resolved.Add(new ResolvedRoof(roof, region));
                }
            }

            return resolved;
        }
    }
}
