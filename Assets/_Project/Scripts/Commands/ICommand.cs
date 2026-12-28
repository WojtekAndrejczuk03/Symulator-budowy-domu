using HouseBuilder.Model;

namespace HouseBuilder.Commands
{
    /// <summary>
    /// One undoable change of the building. Executed only through <see cref="CommandStack"/>.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Storey changed by the command, so the view rebuilds only that storey.
        /// <see cref="BuildingData.AllFloors"/> if the command changes the whole building.
        /// </summary>
        int Floor { get; }

        /// <summary>
        /// Applies the change. Returns false if nothing changed; such a command is not
        /// recorded in the history. Also used for redo, on the same state as the first run.
        /// </summary>
        bool Do(BuildingData building);

        /// <summary>Reverts exactly what the last <see cref="Do"/> changed.</summary>
        void Undo(BuildingData building);
    }
}
