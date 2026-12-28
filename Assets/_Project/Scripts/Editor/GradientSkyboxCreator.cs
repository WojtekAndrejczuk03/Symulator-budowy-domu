using HouseBuilder.View;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Creates or updates the gradient skybox material with sky colors from the palette.
    /// Menu: HouseBuilder → Art → Create Gradient Skybox.
    /// </summary>
    public static class GradientSkyboxCreator
    {
        public const string MaterialPath = StylizedMaterialsCreator.MaterialsFolder + "/GradientSky.mat";
        private const string ShaderName = "HouseBuilder/Gradient Skybox";

        [MenuItem("HouseBuilder/Art/Create Gradient Skybox")]
        public static void CreateFromMenu()
        {
            Material material = CreateOrUpdate();
            if (material != null)
            {
                Debug.Log($"Skybox gotowy: {MaterialPath}. Ustawisz go na scenie przez Apply Lighting Style.");
                EditorGUIUtility.PingObject(material);
            }
        }

        /// <summary>Returns the skybox material, creating it if needed, or null if the shader is missing.</summary>
        public static Material CreateOrUpdate()
        {
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError($"Nie znaleziono shadera: {ShaderName}");
                return null;
            }

            if (!AssetDatabase.IsValidFolder(StylizedMaterialsCreator.MaterialsFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Materials", "Stylized");
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            // Only colors; heights and the size of the sun tuned in the inspector survive re-runs.
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            material.SetColor("_TopColor", palette.SkyTop);
            material.SetColor("_MiddleColor", palette.SkyMiddle);
            material.SetColor("_HorizonColor", palette.SkyHorizon);
            material.SetColor("_BottomColor", palette.Ground);
            material.SetColor("_SunColor", palette.SunDisc);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            return material;
        }
    }
}
