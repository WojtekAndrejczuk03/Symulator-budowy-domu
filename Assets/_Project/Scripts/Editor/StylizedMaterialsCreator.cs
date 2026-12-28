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
        private const float GlassAlpha = 0.72f;

        // Windows look lit from inside.
        private const float GlassGlow = 0.35f;

        // How much lighter and darker the shades of roof tiles are.
        private const float LighterStep = 0.08f;
        private const float DarkerStep = 0.12f;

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

        /// <summary>
        /// Shades of a roof color for <see cref="RoofTilesMesh"/>: the color itself, a lighter and a darker one.
        /// </summary>
        public static Material[] LoadRoofShades(string paletteColorName)
        {
            Material plain = Load(paletteColorName);
            Color color = plain.GetColor("_BaseColor");
            return new[]
            {
                plain,
                LoadShade(plain, paletteColorName + "Light", Color.Lerp(color, Color.white, LighterStep)),
                LoadShade(plain, paletteColorName + "Dark", Color.Lerp(color, Color.black, DarkerStep))
            };
        }

        private static Material LoadShade(Material plain, string name, Color color)
        {
            string path = MaterialsFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(plain);
                AssetDatabase.CreateAsset(material, path);
            }

            material.CopyPropertiesFromMaterial(plain);
            material.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(material);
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
            materials[WallMeshBuilder.LeavesSubmesh] = Load(nameof(ArtPalette.GrassDark));
            materials[WallMeshBuilder.FlowerSubmesh] = Load(nameof(ArtPalette.FlowerPink));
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

            if (isGlass)
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                material.SetColor("_EmissionColor", color * GlassGlow);
            }

            material.enableInstancing = true; // flowers are drawn as instances
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", isGlass ? GlassSmoothness : MatteSmoothness);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return isNew;
        }
    }
}
