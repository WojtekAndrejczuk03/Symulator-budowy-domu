using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>Loads AI-generated pictures used in the UI and makes sure they are imported as sprites.</summary>
    public static class AiSpriteLoader
    {
        private const string Folder = "Assets/_Project/Art/AI";

        /// <summary>
        /// The sprite, or null with a warning when the file does not exist.
        /// The border (left, bottom, right, top, in pixels) is not stretched in sliced images.
        /// </summary>
        public static Sprite Load(string name, Vector4 border = default)
        {
            string path = $"{Folder}/{name}.png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            {
                Debug.LogWarning($"Brak grafiki {path}: interfejs pokaże się bez niej.");
                return null;
            }

            if (importer.textureType != TextureImporterType.Sprite || !importer.mipmapEnabled
                || importer.npotScale != TextureImporterNPOTScale.None || importer.spriteBorder != border)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.npotScale = TextureImporterNPOTScale.None; // otherwise 3:2 pictures become square
                importer.spriteBorder = border;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = true; // drawn much smaller than the picture
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
