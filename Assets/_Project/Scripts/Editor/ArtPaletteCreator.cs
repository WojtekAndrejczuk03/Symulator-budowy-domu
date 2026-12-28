using HouseBuilder.View;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Creates the palette asset with default colors. Menu: HouseBuilder → Art → Create Palette.
    /// An existing palette is never overwritten, so colors tweaked in the inspector stay.
    /// </summary>
    public static class ArtPaletteCreator
    {
        public const string PalettePath = ArtFolder + "/ArtPalette.asset";
        private const string ArtFolder = "Assets/_Project/Art";

        [MenuItem("HouseBuilder/Art/Create Palette")]
        public static void CreateFromMenu()
        {
            bool existed = AssetDatabase.LoadAssetAtPath<ArtPalette>(PalettePath) != null;
            ArtPalette palette = GetOrCreate();
            Debug.Log(existed ? $"Paleta już istnieje: {PalettePath}" : $"Utworzono paletę: {PalettePath}");
            Selection.activeObject = palette;
            EditorGUIUtility.PingObject(palette);
        }

        /// <summary>
        /// Overwrites the palette asset with the default colors from <see cref="ArtPalette"/> and updates the
        /// materials that use them. Sky, light and textured materials follow when the scenes are built.
        /// </summary>
        [MenuItem("HouseBuilder/Art/Reset Palette to Defaults")]
        public static void ResetToDefaults()
        {
            ArtPalette palette = GetOrCreate();
            var defaults = ScriptableObject.CreateInstance<ArtPalette>();
            defaults.name = palette.name; // the name of an asset must match its file
            EditorUtility.CopySerialized(defaults, palette);
            Object.DestroyImmediate(defaults);
            EditorUtility.SetDirty(palette);
            StylizedMaterialsCreator.CreateOrUpdateAll();
        }

        /// <summary>Loads the palette, creating it with default colors if it does not exist yet.</summary>
        public static ArtPalette GetOrCreate()
        {
            var palette = AssetDatabase.LoadAssetAtPath<ArtPalette>(PalettePath);
            if (palette != null)
            {
                return palette;
            }

            if (!AssetDatabase.IsValidFolder(ArtFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Art");
            }

            palette = ScriptableObject.CreateInstance<ArtPalette>();
            AssetDatabase.CreateAsset(palette, PalettePath);
            AssetDatabase.SaveAssets();
            return palette;
        }
    }
}
