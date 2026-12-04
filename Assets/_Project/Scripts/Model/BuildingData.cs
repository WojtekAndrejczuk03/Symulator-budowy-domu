using System;
using System.Collections.Generic;

namespace HouseBuilder.Model
{
    /// <summary>
    /// The whole house. The single source of truth: scene objects are rebuilt from it,
    /// and it is changed only by commands executed through the command stack.
    /// </summary>
    public sealed class BuildingData
    {
        /// <summary>Version of the data format, stored in save files.</summary>
        public const int CurrentVersion = 1;

        private readonly List<FloorData> _floors = new List<FloorData>();

        public int Version { get; }
        public IReadOnlyList<FloorData> Floors => _floors;

        /// <summary>Raised after the data of a storey changed. The argument is the storey index.</summary>
        public event Action<int> BuildingChanged;

        public BuildingData()
        {
            Version = CurrentVersion;
            for (int level = 0; level < GridSettings.MaxFloors; level++)
            {
                _floors.Add(new FloorData(level));
            }
        }

        public FloorData GetFloor(int level)
        {
            if (level < 0 || level >= _floors.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level,
                    $"Storey must be in range 0..{_floors.Count - 1}.");
            }

            return _floors[level];
        }

        internal void NotifyChanged(int level) => BuildingChanged?.Invoke(level);
    }
}
