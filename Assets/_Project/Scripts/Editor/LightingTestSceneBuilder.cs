using System.Collections.Generic;
using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Builds a scene for judging the art style: plain grey blocks to see the lighting without colored
    /// materials, and next to them a small stylized house with every wall module, made by the same
    /// mesh builders as the game. Menu: HouseBuilder → Art → Utwórz scenę testu światła.
    /// </summary>
    public static class LightingTestSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/LightingTest.unity";
        private const string MaterialsFolder = "Assets/_Project/Materials/LightingTest";
        private const string LitShader = "Universal Render Pipeline/Lit";

        private const float Smoothness = 0.15f;
        private const float GroundSize = 200f; // large enough to fade into the fog
        private const float WallHeight = 3f;

        // The player starts in front of the preview house, facing its door.
        private static readonly Vector3 PlayerPosition =
            new Vector3(11.5f, SandboxSceneBuilder.PlayerSpawnHeight, -5f);

        // Footprint of the preview house, to the right of the grey blocks.
        private static readonly RectInt PreviewFootprint = new RectInt(10, 0, 4, 3);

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

            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(SandboxSceneBuilder.InputActionsPath);
            if (inputActions == null)
            {
                Debug.LogError($"Brak pliku akcji wejścia: {SandboxSceneBuilder.InputActionsPath}");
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
                new Vector3(8f, WallHeight, GridSettings.WallThickness), light);
            CreateBlock(root, "WallLeft", new Vector3(-4f, WallHeight / 2f, 1f),
                new Vector3(GridSettings.WallThickness, WallHeight, 6f), light);
            CreateBlock(root, "WallFrontA", new Vector3(-2.5f, WallHeight / 2f, -2f),
                new Vector3(3f, WallHeight, GridSettings.WallThickness), light);
            CreateBlock(root, "WallFrontB", new Vector3(2.5f, WallHeight / 2f, -2f),
                new Vector3(3f, WallHeight, GridSettings.WallThickness), light);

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

            CreateModulePreview();

            // The player brings its own camera.
            Object.DestroyImmediate(Camera.main.gameObject);
            SandboxSceneBuilder.CreatePlayer(inputActions, PlayerPosition);

            LightingStyleApplier.Apply();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"Scena testu światła gotowa: {ScenePath}");
        }

        private static void CreateModulePreview()
        {
            var cells = new List<Vector2Int>();
            foreach (Vector2Int cell in PreviewFootprint.allPositionsWithin)
            {
                cells.Add(cell);
            }

            var walls = new List<WallData>();
            foreach (OutlineEdge outline in OutlineService.GetOutlineEdges(cells))
            {
                walls.Add(new WallData(outline.Edge, PreviewModule(outline), exterior: true));
            }

            // An interior wall: meets the back wall in a T-joint and ends freely in the middle of the room.
            int interiorX = PreviewFootprint.xMin + 1;
            for (int y = PreviewFootprint.yMax - 2; y < PreviewFootprint.yMax; y++)
            {
                walls.Add(new WallData(new EdgeId(new Vector2Int(interiorX, y), EdgeDir.East), WallModule.Solid));
            }

            var root = new GameObject("ModulePreview").transform;

            CreatePreviewPart(root, "Slab", 0f, new[] { StylizedMaterialsCreator.Load(nameof(ArtPalette.Path)) },
                mesh => SlabMeshBuilder.Build(mesh, cells));
            CreatePreviewPart(root, "Walls", GridMath.FloorElevation(0), StylizedMaterialsCreator.LoadWallMaterials(),
                mesh => WallMeshBuilder.Build(mesh, walls));
        }

        // Front: window, door, window, wall. Sides: windows next to the corners and in the middle.
        // Back: one window.
        private static WallModule PreviewModule(OutlineEdge outline)
        {
            Vector2Int cell = outline.InsideCell;
            int x = cell.x - PreviewFootprint.xMin;
            int y = cell.y - PreviewFootprint.yMin;

            if (outline.Outward == Vector2Int.down)
            {
                return x == 1 ? WallModule.Door : x == 3 ? WallModule.Solid : WallModule.Window;
            }

            if (outline.Outward == Vector2Int.up)
            {
                return x == 2 ? WallModule.Window : WallModule.Solid;
            }

            if (outline.Outward == Vector2Int.left)
            {
                return y == 1 ? WallModule.Window : WallModule.Solid;
            }

            return y == 1 ? WallModule.Solid : WallModule.Window;
        }

        // The mesh is not an asset: Unity stores it inside the scene file.
        private static void CreatePreviewPart(Transform parent, string name, float height, Material[] materials,
            System.Action<Mesh> build)
        {
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = new Vector3(0f, height, 0f);

            var mesh = new Mesh { name = $"Preview{name}" };
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterials = materials;

            build(mesh);
            part.GetComponent<MeshCollider>().sharedMesh = mesh; // after building, so the collider gets the shape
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
