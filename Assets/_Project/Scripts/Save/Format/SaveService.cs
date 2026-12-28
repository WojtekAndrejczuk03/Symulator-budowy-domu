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

        /// <summary>The single save slot of the game, in the user's data folder.</summary>
        public static SaveService Default => new SaveService(Path.Combine(Application.persistentDataPath, FileName));

        public bool Exists => File.Exists(_path);

        /// <summary>
        /// Writes the building. The new file replaces the old one only when it is complete,
        /// so a crash or a full disk cannot damage the previous save.
        /// </summary>
        public void Save(BuildingData building)
        {
            string temporary = _path + ".tmp";
            File.WriteAllText(temporary, BuildingJson.Serialize(BuildingSnapshot.Capture(building)));
            if (File.Exists(_path))
            {
                File.Replace(temporary, _path, null);
            }
            else
            {
                File.Move(temporary, _path);
            }
        }

        /// <exception cref="InvalidDataException">The file is damaged.</exception>
        /// <exception cref="IOException">The file cannot be read.</exception>
        public BuildingSnapshot Load() => BuildingJson.Deserialize(File.ReadAllText(_path));
    }
}
