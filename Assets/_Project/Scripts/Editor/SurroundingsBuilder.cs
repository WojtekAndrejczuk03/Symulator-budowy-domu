using HouseBuilder.Building;
using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>Adds everything around the plot to a scene: ground, grass, trees, hills, clouds and the boundary.</summary>
    public static class SurroundingsBuilder
    {
        private const string GrassShader = "HouseBuilder/Stylized Grass";
        private const string GroundMaterialPath = StylizedMaterialsCreator.MaterialsFolder + "/Ground.mat";
        private const string GrassMaterialPath = StylizedMaterialsCreator.MaterialsFolder + "/Grass.mat";

        // Built-in layer skipped by Physics.DefaultRaycastLayers, so building tools ignore the scenery.
        private const string SceneryLayer = "Ignore Raycast";

        // The ground reaches past the end of the fog, so its edge is never visible.
        private const float GroundMargin = 130f;

        // How far past the plot the player can walk.
        private const float WalkMargin = 12f;
        private const float BoundaryHeight = 30f;
        private const float BoundaryThickness = 1f;

        private static float PlotLength => GridSettings.PlotSize * GridSettings.CellSize;
        private static Vector3 PlotCenter => new Vector3(PlotLength / 2f, 0f, PlotLength / 2f);

        /// <summary>Ground, trees, hills and clouds. Enough for a backdrop, e.g. in the main menu.</summary>
        public static void CreateLandscape()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            float scale = (PlotLength + GroundMargin * 2f) / 10f; // Unity's plane primitive is 10 × 10 m
            ground.transform.position = PlotCenter;
            ground.transform.localScale = new Vector3(scale, 1f, scale);
            ground.GetComponent<MeshRenderer>().sharedMaterial = CreateOrUpdateGroundMaterial(scale * 10f);

            int layer = LayerMask.NameToLayer(SceneryLayer);
            var scenery = new GameObject("Scenery") { layer = layer }.AddComponent<Scenery>();
            var serialized = new SerializedObject(scenery);
            serialized.FindProperty("_wood").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.WoodHoney));
            serialized.FindProperty("_leavesDark").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.GrassDark));
            serialized.FindProperty("_leavesLight").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.GrassLight));
            serialized.FindProperty("_flowers").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.FlowerPink));
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var clouds = new GameObject("Clouds") { layer = layer }.AddComponent<CloudField>();
            clouds.transform.position = PlotCenter;
            serialized = new SerializedObject(clouds);
            serialized.FindProperty("_material").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.FrameWhite));
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Grass that reacts to building; needs the controller of the sandbox scene.</summary>
        public static void CreateGrass(BuildToolController controller, Camera camera)
        {
            var grass = new GameObject("Grass").AddComponent<GrassField>();
            var serialized = new SerializedObject(grass);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_camera").objectReferenceValue = camera;
            serialized.FindProperty("_material").objectReferenceValue = CreateOrUpdateGrassMaterial();
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Flowers in the grass; like the grass, they need the controller of the sandbox scene.</summary>
        public static void CreateFlowers(BuildToolController controller)
        {
            var flowers = new GameObject("Flowers").AddComponent<FlowerField>();
            var serialized = new SerializedObject(flowers);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_middle").objectReferenceValue =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.AccentYellow));

            string[] colors = { nameof(ArtPalette.FrameWhite), nameof(ArtPalette.FlowerPink) };
            SerializedProperty petals = serialized.FindProperty("_petals");
            petals.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++)
            {
                petals.GetArrayElementAtIndex(i).objectReferenceValue = StylizedMaterialsCreator.Load(colors[i]);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Invisible walls that keep the player near the plot.</summary>
        public static void CreateBoundary()
        {
            var root = new GameObject("Boundary") { layer = LayerMask.NameToLayer(SceneryLayer) };
            float distance = PlotLength / 2f + WalkMargin;
            Vector3[] sides = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };
            foreach (Vector3 side in sides)
            {
                var wall = root.AddComponent<BoxCollider>();
                wall.center = PlotCenter + side * distance + Vector3.up * (BoundaryHeight / 2f);
                wall.size = side.x == 0f
                    ? new Vector3(distance * 2f, BoundaryHeight, BoundaryThickness)
                    : new Vector3(BoundaryThickness, BoundaryHeight, distance * 2f);
            }
        }

        // Patches lie on the ground exactly where the grass shader puts them on the blades.
        private static Material CreateOrUpdateGroundMaterial(float groundLength)
        {
            Material plain = StylizedMaterialsCreator.Load(nameof(ArtPalette.GrassLight));
            var material = AssetDatabase.LoadAssetAtPath<Material>(GroundMaterialPath);
            if (material == null)
            {
                material = new Material(plain);
                AssetDatabase.CreateAsset(material, GroundMaterialPath);
            }

            material.CopyPropertiesFromMaterial(plain);
            material.SetTexture("_BaseMap", GroundPatchesTexture.GetOrCreate());

            // The UV of Unity's plane goes from 1 to 0 as X and Z grow.
            float repeats = groundLength / GroundPatchesTexture.Size;
            float end = (PlotCenter.x + groundLength / 2f) / GroundPatchesTexture.Size;
            material.SetTextureScale("_BaseMap", Vector2.one * -repeats);
            material.SetTextureOffset("_BaseMap", Vector2.one * end);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateOrUpdateGrassMaterial()
        {
            Shader shader = Shader.Find(GrassShader);
            if (shader == null)
            {
                Debug.LogError($"Nie znaleziono shadera: {GrassShader}");
                return null;
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(GrassMaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, GrassMaterialPath);
            }

            // Wind and distances are left alone so values tuned in the inspector survive re-runs.
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            material.SetColor("_RootColor", palette.GrassDark);
            material.SetColor("_TipColor", palette.GrassLight);
            material.SetTexture("_PatchMap", GroundPatchesTexture.GetOrCreate());
            material.SetFloat("_PatchSize", GroundPatchesTexture.Size);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            return material;
        }
    }
}
