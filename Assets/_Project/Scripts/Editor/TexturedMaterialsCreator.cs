using HouseBuilder.View;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Materials that combine a palette color with a light, nearly colorless AI-generated texture
    /// (see docs/CODEX_GRAFIKI.md), so one texture serves every color.
    /// Without the texture file a material is plain, like the palette one.
    /// </summary>
    public static class TexturedMaterialsCreator
    {
        private const string TexturesFolder = "Assets/_Project/Art/AI";
        private const int AnisoLevel = 8;

        // Area covered by one copy of each texture, in meters.
        private static readonly Vector2 RoofTilesSize = Vector2.one * (4f / 3f); // 4 × 4 tiles
        private static readonly Vector2 PlanksSize = new Vector2(0.6f, 2f); // 3 planks
        private static readonly Vector2 PavingSize = Vector2.one * 2f;
        private static readonly Vector2 PlasterSize = Vector2.one * 2f;
        private static readonly Vector2 BricksSize = Vector2.one;

        public static Material RoofTiles(string paletteColorName) =>
            GetOrCreate($"{paletteColorName}Tiles", paletteColorName, "tex_roof_tiles", RoofTilesSize);

        public static Material Plaster(string paletteColorName) =>
            GetOrCreate($"{paletteColorName}Plaster", paletteColorName, "tex_plaster", PlasterSize,
                TextureWrapMode.Mirror); // irregular marks do not meet at the borders, their reflections do

        public static Material Bricks() =>
            GetOrCreate("Bricks", nameof(ArtPalette.WallBrick), "tex_bricks", BricksSize);

        public static Material WoodPlanks() =>
            GetOrCreate("WoodPlanks", nameof(ArtPalette.WoodHoney), "tex_wood_planks", PlanksSize);

        public static Material Paving() =>
            GetOrCreate("Paving", nameof(ArtPalette.Path), "tex_paving", PavingSize);

        private static Material GetOrCreate(string materialName, string paletteColorName, string textureName,
            Vector2 size, TextureWrapMode wrapMode = TextureWrapMode.Repeat)
        {
            Material plain = StylizedMaterialsCreator.Load(paletteColorName);
            string path = $"{StylizedMaterialsCreator.MaterialsFolder}/{materialName}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(plain);
                AssetDatabase.CreateAsset(material, path);
            }

            material.CopyPropertiesFromMaterial(plain);
            material.SetTexture("_BaseMap", LoadTiling(textureName, wrapMode));
            material.SetTextureScale("_BaseMap", new Vector2(1f / size.x, 1f / size.y));
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            return material;
        }

        private static Texture2D LoadTiling(string textureName, TextureWrapMode wrapMode)
        {
            string path = $"{TexturesFolder}/{textureName}.png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            {
                Debug.LogWarning($"Brak tekstury {path}: materiał będzie gładki.");
                return null;
            }

            if (importer.wrapMode != wrapMode || importer.anisoLevel != AnisoLevel)
            {
                importer.wrapMode = wrapMode;
                importer.anisoLevel = AnisoLevel; // floors and roofs are mostly seen at a low angle
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
