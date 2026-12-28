using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Materials that combine a palette color with a light, nearly colorless AI-generated texture
    /// (see docs/CODEX_GRAFIKI.md), so one texture serves every color.
    /// </summary>
    public static class TexturedMaterialsCreator
    {
        private const string TexturesFolder = "Assets/_Project/Art/AI";
        private const string RoofTilesTexture = "tex_roof_tiles";

        // Side of the area covered by one copy of the texture (4 tiles), in meters.
        private const float RoofTilesSize = 4f / 3f;

        private const int AnisoLevel = 8;

        /// <summary>
        /// Roof tiles in a palette color. Without the texture file the material is plain, like the palette one.
        /// </summary>
        public static Material GetOrCreateRoofTiles(string paletteColorName)
        {
            Material plain = StylizedMaterialsCreator.Load(paletteColorName);
            string path = $"{StylizedMaterialsCreator.MaterialsFolder}/{paletteColorName}Tiles.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(plain);
                AssetDatabase.CreateAsset(material, path);
            }

            material.CopyPropertiesFromMaterial(plain);
            material.SetTexture("_BaseMap", LoadTiling(RoofTilesTexture));
            material.SetTextureScale("_BaseMap", Vector2.one / RoofTilesSize);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            return material;
        }

        private static Texture2D LoadTiling(string textureName)
        {
            string path = $"{TexturesFolder}/{textureName}.png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            {
                Debug.LogWarning($"Brak tekstury {path}: materiał będzie gładki.");
                return null;
            }

            if (importer.wrapMode != TextureWrapMode.Repeat || importer.anisoLevel != AnisoLevel)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.anisoLevel = AnisoLevel; // the roof is mostly seen at a low angle
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
