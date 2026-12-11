using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Builds a scene of plain grey blocks for judging the lighting style without any colored materials.
    /// Menu: HouseBuilder → Art → Utwórz scenę testu światła.
    /// </summary>
    public static class LightingTestSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/LightingTest.unity";
        private const string MaterialsFolder = "Assets/_Project/Materials/LightingTest";
        private const string LitShader = "Universal Render Pipeline/Lit";

        private const float Smoothness = 0.15f;
        private const float GroundSize = 200f; // large enough to fade into the fog
        private const float WallHeight = 3f;
        private const float WallThickness = 0.28f;

        private static readonly Vector3 CameraPosition = new Vector3(-7f, 5f, -11f);
        private static readonly Vector3 CameraTarget = new Vector3(1f, 1f, 2f);

        [MenuItem("HouseBuilder/Art/Utwórz scenę testu światła")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null && !Application.isBatchMode &&
                !EditorUtility.DisplayDialog("Scena testu światła",
                    $"Scena {ScenePath} już istnieje. Zbudować ją od nowa?", "Tak", "Anuluj"))
            {
                return;
            }

            // DefaultGameObjects gives a camera and a directional light.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Material ground = GetOrCreateGreyMaterial("TestGround", 0.6f);
            Material grey = GetOrCreateGreyMaterial("TestGrey", 0.5f);
            Material light = GetOrCreateGreyMaterial("TestLight", 0.9f);
            Material dark = GetOrCreateGreyMaterial("TestDark", 0.25f);

            var root = new GameObject("TestBlocks").transform;

            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Ground";
            plane.transform.localScale = Vector3.one * (GroundSize / 10f); // Unity's plane is 10 × 10 m
            plane.GetComponent<MeshRenderer>().sharedMaterial = ground;

            // A wall corner with a door gap, roughly house-sized, to judge shadows and ambient in corners.
            CreateBlock(root, "WallBack", new Vector3(0f, WallHeight / 2f, 4f),
                new Vector3(8f, WallHeight, WallThickness), light);
            CreateBlock(root, "WallLeft", new Vector3(-4f, WallHeight / 2f, 1f),
                new Vector3(WallThickness, WallHeight, 6f), light);
            CreateBlock(root, "WallFrontA", new Vector3(-2.5f, WallHeight / 2f, -2f),
                new Vector3(3f, WallHeight, WallThickness), light);
            CreateBlock(root, "WallFrontB", new Vector3(2.5f, WallHeight / 2f, -2f),
                new Vector3(3f, WallHeight, WallThickness), light);

            CreateBlock(root, "CubeSmall", new Vector3(5f, 0.5f, -4f), Vector3.one, grey);
            CreateBlock(root, "CubeTall", new Vector3(7f, 1.5f, 0f), new Vector3(1.5f, 3f, 1.5f), grey);
            CreateBlock(root, "CubeDark", new Vector3(-6f, 0.75f, -5f), Vector3.one * 1.5f, dark);

            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Sphere";
            sphere.transform.SetParent(root, false);
            sphere.transform.position = new Vector3(2f, 0.75f, -5f);
            sphere.transform.localScale = Vector3.one * 1.5f;
            sphere.GetComponent<MeshRenderer>().sharedMaterial = grey;

            // Distant blocks to show the fog gradient.
            for (int i = 0; i < 5; i++)
            {
                float distance = 25f + i * 20f;
                CreateBlock(root, $"FogCube{distance:0}m", new Vector3(-10f + i * 6f, 2f, distance),
                    new Vector3(3f, 4f, 3f), grey);
            }

            Transform cameraTransform = Camera.main.transform;
            cameraTransform.position = CameraPosition;
            cameraTransform.LookAt(CameraTarget);

            LightingStyleApplier.Apply();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"Scena testu światła gotowa: {ScenePath}");
        }

        private static void CreateBlock(Transform parent, string name, Vector3 position, Vector3 size,
            Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.position = position;
            block.transform.localScale = size;
            block.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Material GetOrCreateGreyMaterial(string name, float value)
        {
            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Materials", "LightingTest");
            }

            string path = $"{MaterialsFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(LitShader));
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", new Color(value, value, value));
            material.SetFloat("_Smoothness", Smoothness);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
