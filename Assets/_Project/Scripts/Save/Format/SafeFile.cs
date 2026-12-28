using System.IO;

namespace HouseBuilder.Save
{
    /// <summary>Writes files so that a crash or a full disk cannot damage the previous version.</summary>
    internal static class SafeFile
    {
        /// <summary>The new file replaces the old one only when it is complete.</summary>
        public static void Write(string path, string text)
        {
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, text);
            if (File.Exists(path))
            {
                File.Replace(temporary, path, null);
            }
            else
            {
                File.Move(temporary, path);
            }
        }
    }
}
