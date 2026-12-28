using System.IO;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Save
{
    /// <summary>Reads and writes the save file.</summary>
    public sealed class SaveService
    {
        private const string FileName = "dom.json";

        private readonly string _path;

        public SaveService(string path)
        {
            _path = path;
        }

        /// <summary>The house built freely, in the user's data folder.</summary>
        public static SaveService Default => InDataFolder(FileName);

        /// <summary>Every commission has its own file, so it never overwrites the freely built house.</summary>
        public static SaveService For(Commission commission) => InDataFolder($"zlecenie-{commission.Id}.json");

        private static SaveService InDataFolder(string file) =>
            new SaveService(Path.Combine(Application.persistentDataPath, file));

        public bool Exists => File.Exists(_path);

        public void Save(BuildingData building) =>
            SafeFile.Write(_path, BuildingJson.Serialize(BuildingSnapshot.Capture(building)));

        /// <exception cref="InvalidDataException">The file is damaged.</exception>
        /// <exception cref="IOException">The file cannot be read.</exception>
        public BuildingSnapshot Load() => BuildingJson.Deserialize(File.ReadAllText(_path));
    }
}
