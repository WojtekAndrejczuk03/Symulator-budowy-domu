using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace HouseBuilder.Save
{
    /// <summary>Reads and writes the results of commissions, kept apart from the houses.</summary>
    public sealed class ProgressService
    {
        private const string FileName = "postep.json";

        private readonly string _path;

        public ProgressService(string path)
        {
            _path = path;
        }

        public static ProgressService Default =>
            new ProgressService(Path.Combine(Application.persistentDataPath, FileName));

        /// <exception cref="IOException">The file cannot be written.</exception>
        public void Save(CommissionProgress progress) =>
            SafeFile.Write(_path, JsonConvert.SerializeObject(progress.Stars, Formatting.Indented));

        /// <summary>A missing or damaged file means starting from the beginning.</summary>
        public CommissionProgress Load()
        {
            var progress = new CommissionProgress();
            if (!File.Exists(_path))
            {
                return progress;
            }

            try
            {
                var stars = JsonConvert.DeserializeObject<Dictionary<string, int>>(File.ReadAllText(_path));
                foreach (KeyValuePair<string, int> pair in stars ?? new Dictionary<string, int>())
                {
                    progress.Record(pair.Key, pair.Value);
                }
            }
            catch (Exception exception) when (exception is IOException or JsonException
                                                  or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Nie udało się wczytać postępu zleceń: {exception.Message}");
            }

            return progress;
        }
    }
}
