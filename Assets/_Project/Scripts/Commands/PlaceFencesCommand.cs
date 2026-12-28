using System;
using System.Collections.Generic;
using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// Puts fence modules of one kind on a set of edges as one undo step. Edges that cannot hold them
    /// (see <see cref="FenceRules"/>) are skipped; undo brings back the panels replaced by gates.
    /// </summary>
    public sealed class PlaceFencesCommand : ICommand
    {
        private readonly List<EdgeId> _edges;
        private readonly FenceKind _kind;
        private readonly List<EdgeId> _placed = new List<EdgeId>();
        private readonly List<FenceData> _replaced = new List<FenceData>();

        public int Floor => 0;

        public PlaceFencesCommand(IEnumerable<EdgeId> edges, FenceKind kind)
        {
            _edges = new List<EdgeId>(edges ?? throw new ArgumentNullException(nameof(edges)));
            _kind = kind;
        }

        public bool Do(BuildingData building)
        {
            _placed.Clear();
            _replaced.Clear();
            foreach (EdgeId edge in _edges)
            {
                var fence = new FenceData(edge, _kind);
                if (!FenceRules.CanPlace(building, fence))
                {
                    continue;
                }

                if (building.TryGetFence(edge, out FenceData existing))
                {
                    _replaced.Add(existing);
                }

                building.SetFence(fence);
                _placed.Add(edge);
            }

            return _placed.Count > 0;
        }

        public void Undo(BuildingData building)
        {
            foreach (EdgeId edge in _placed)
            {
                building.RemoveFence(edge);
            }

            foreach (FenceData fence in _replaced)
            {
                building.SetFence(fence);
            }
        }
    }
}
