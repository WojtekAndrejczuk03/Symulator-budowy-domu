using HouseBuilder.View;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Creates or updates one matte URP/Lit material per surface color of the palette.
    /// Menu: HouseBuilder → Art → Create Stylized Materials. Re-running updates existing materials in place.
    /// </summary>
    public static class StylizedMaterialsCreator
    {
        public const string MaterialsFolder = "Assets/_Project/Materials/Stylized";

        private const float MatteSmoothness = 0.15f;
        private const float GlassSmoothness = 0.6f;
        private const float GlassAlpha = 0.6f;

        [MenuItem("HouseBuilder/Art/Create Stylized Materials")]
        public static void CreateOrUpdateAll()
        {
            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Materials", "Stylized");
            }

            Shader lit = Shader.Find(UrpMaterialUtility.LitShader);
            if (lit == null)
            {
                Debug.LogError($"Nie znaleziono shadera: {UrpMaterialUtility.LitShader}");
                return;
            }

            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            int created = 0;
            foreach ((string name, Color color) in palette.SurfaceColors)
            {
                if (CreateOrUpdate(name, color, lit, isGlass: name == nameof(ArtPalette.Glass)))
                {
                    created++;
                }
            }

            AssetDatabase.SaveAssets();
            int updated = palette.SurfaceColors.Count - created;
            Debug.Log($"Materiały w {MaterialsFolder}: utworzono {created}, zaktualizowano {updated}.");
        }

        /// <summary>
        /// Loads the stylized material for a palette color (e.g. nameof(ArtPalette.WallCream)),
        /// creating all of them first if it is missing.
        /// </summary>
        public static Material Load(string paletteColorName)
        {
            string path = $"{MaterialsFolder}/{paletteColorName}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                CreateOrUpdateAll();
                material = AssetDatabase.LoadAssetAtPath<Material>(path);
            }

            return material;
        }

        /// <summary>Wall materials in the submesh order of <see cref="WallMeshBuilder"/>.</summary>
        public static Material[] LoadWallMaterials()
        {
            var materials = new Material[WallMeshBuilder.SubmeshCount];
            materials[WallMeshBuilder.WallSubmesh] = TexturedMaterialsCreator.Plaster(nameof(ArtPalette.WallCream));
            materials[WallMeshBuilder.PeachSubmesh] = TexturedMaterialsCreator.Plaster(nameof(ArtPalette.WallPeach));
            materials[WallMeshBuilder.BrickSubmesh] = TexturedMaterialsCreator.Bricks();
            materials[WallMeshBuilder.FrameSubmesh] = Load(nameof(ArtPalette.FrameWhite));
            materials[WallMeshBuilder.GlassSubmesh] = Load(nameof(ArtPalette.Glass));
            materials[WallMeshBuilder.WoodSubmesh] = TexturedMaterialsCreator.WoodPlanks();
            return materials;
        }

        /// <summary>Returns true when a new material was created.</summary>
        private static bool CreateOrUpdate(string name, Color color, Shader lit, bool isGlass)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = material == null;
            if (isNew)
            {
                material = new Material(lit);
                AssetDatabase.CreateAsset(material, path);
            }
            else if (material.shader != lit)
            {
                material.shader = lit;
            }

            if (isGlass)
            {
                color.a = GlassAlpha;
                UrpMaterialUtility.MakeTransparent(material);
            }

            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", isGlass ? GlassSmoothness : MatteSmoothness);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return isNew;
        }
    }
}
