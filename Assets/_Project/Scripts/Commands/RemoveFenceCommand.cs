using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>Removes the fence module from an edge. Undo puts the same module back.</summary>
    public sealed class RemoveFenceCommand : ICommand
    {
        private readonly EdgeId _edge;
        private FenceData _removed;

        public int Floor => 0;

        public RemoveFenceCommand(EdgeId edge)
        {
            _edge = edge;
        }

        public bool Do(BuildingData building)
        {
            return building.TryGetFence(_edge, out _removed) && building.RemoveFence(_edge);
        }

        public void Undo(BuildingData building) => building.SetFence(_removed);
    }
}
