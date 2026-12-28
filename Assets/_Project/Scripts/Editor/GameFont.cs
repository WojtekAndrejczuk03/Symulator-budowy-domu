using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// The font of the whole game: Mali (SIL Open Font License, see Art/Fonts/OFL.txt).
    /// Font assets have a fixed set of characters, so playing the game never changes them.
    /// </summary>
    public static class GameFont
    {
        private const string Folder = "Assets/_Project/Art/Fonts";
        private const string RegularName = "Mali-SemiBold";
        private const string BoldName = "Mali-Bold";

        private const int SamplingSize = 64;
        private const int Padding = 7;
        private const int AtlasSize = 1024;
        private const int BoldWeightIndex = 7; // weight 700 in the TextMeshPro weight table

        private const string PolishAndSymbols = "ąćęłńóśźżĄĆĘŁŃÓŚŹŻ°²×·–—…„”’";

        /// <summary>Sets the font of every text in the open scene, hidden ones included.</summary>
        public static void ApplyToScene()
        {
            TMP_FontAsset font = GetOrCreate();
            foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,
                         FindObjectsSortMode.None))
            {
                text.font = font;
                EditorUtility.SetDirty(text);
            }
        }

        private static TMP_FontAsset GetOrCreate()
        {
            TMP_FontAsset regular = GetOrCreate(RegularName);
            TMP_FontAsset bold = GetOrCreate(BoldName);
            if (regular.fontWeightTable[BoldWeightIndex].regularTypeface != bold)
            {
                regular.fontWeightTable[BoldWeightIndex].regularTypeface = bold;
                EditorUtility.SetDirty(regular);
                AssetDatabase.SaveAssets();
            }

            return regular;
        }

        private static TMP_FontAsset GetOrCreate(string fontName)
        {
            string path = $"{Folder}/{fontName} SDF.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset != null)
            {
                return asset;
            }

            var font = AssetDatabase.LoadAssetAtPath<Font>($"{Folder}/{fontName}.ttf");
            asset = TMP_FontAsset.CreateFontAsset(font, SamplingSize, Padding, GlyphRenderMode.SDFAA, AtlasSize,
                AtlasSize);
            string ascii = new string(Enumerable.Range(' ', '~' - ' ' + 1).Select(code => (char)code).ToArray());
            if (!asset.TryAddCharacters(ascii + PolishAndSymbols, out string missing))
            {
                Debug.LogWarning($"Brak znaków w czcionce {fontName}: {missing}");
            }

            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(asset, path);
            foreach (Texture2D atlas in asset.atlasTextures)
            {
                atlas.name = $"{fontName} Atlas";
                AssetDatabase.AddObjectToAsset(atlas, asset);
            }

            asset.material.name = $"{fontName} Material";
            AssetDatabase.AddObjectToAsset(asset.material, asset);
            AssetDatabase.SaveAssets();
            return asset;
        }
    }
}
