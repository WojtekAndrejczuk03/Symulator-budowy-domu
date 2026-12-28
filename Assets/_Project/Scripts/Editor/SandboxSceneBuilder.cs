using HouseBuilder.Building;
using HouseBuilder.Model;
using HouseBuilder.Player;
using HouseBuilder.Save;
using HouseBuilder.Settings;
using HouseBuilder.UI;
using HouseBuilder.View;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Builds the sandbox test scene from code, so scene files never have to be edited by hand.
    /// Menu: HouseBuilder → Utwórz scenę testową.
    /// </summary>
    public static class SandboxSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string MaterialsFolder = "Assets/_Project/Materials";
        public const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";
        private const string TmpResourcesFolder = "Assets/TextMesh Pro";

        private const string UnlitShader = UrpMaterialUtility.UnlitShader;

        private const float PlayerHeight = 1.8f;
        private const float PlayerRadius = 0.3f;

        // Narrower than the default 0.08, so the player fits into 0.72 m doors and stairs between walls.
        private const float PlayerSkinWidth = 0.03f;
        private const float EyeHeight = 1.65f;

        /// <summary>Spawn slightly above the ground so the character controller does not start inside it.</summary>
        public const float PlayerSpawnHeight = 0.1f;
        private const float EdgeMarkerThickness = 0.08f;
        private const float HudFontSize = 28f;
        private const float HudMargin = 24f;
        private const float ToolbarSlotBrightness = 0.85f;
        private const float ToolbarSpacing = 10f;
        private static readonly Vector2 ToolbarSlotSize = new Vector2(152f, 132f);
        private static readonly Vector2 PausePanelSize = new Vector2(780f, 820f);
        private const float ToolbarIconSize = 72f;
        private const float ToolbarIconTopMargin = 16f;

        // The sign stands above the active slot, which is bigger than the others.
        private const float HintBottom = 188f;
        private const float HintHeight = 68f;
        private const float HintFontSize = 27f;
        private const int HintSidePadding = 64;

        // Order = tools given to the BuildToolController.
        private static readonly string[] ToolIcons =
        {
            "icon_foundation", "icon_wall", "icon_window", "icon_door", "icon_stairs", "icon_roof", "icon_fence",
            "icon_paint", "icon_eraser"
        };

        [MenuItem("HouseBuilder/Utwórz scenę testową")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            // In batch mode (-executeMethod from the console) there is nobody to ask.
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null && !Application.isBatchMode &&
                !EditorUtility.DisplayDialog("Scena testowa",
                    $"Scena {ScenePath} już istnieje. Zbudować ją od nowa?", "Tak", "Anuluj"))
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder(TmpResourcesFolder))
            {
                Debug.LogError("Brak zasobów TextMeshPro. Kliknij Window → TextMeshPro → " +
                               "Import TMP Essential Resources i uruchom budowanie sceny ponownie.");
                return;
            }

            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            if (inputActions == null)
            {
                Debug.LogError($"Brak pliku akcji wejścia: {InputActionsPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Object.DestroyImmediate(Camera.main.gameObject); // the player brings its own camera

            float plotLength = GridSettings.PlotSize * GridSettings.CellSize;
            var plotCenter = new Vector3(plotLength / 2f, 0f, plotLength / 2f);

            SurroundingsBuilder.CreateLandscape();
            SurroundingsBuilder.CreateBoundary();
            GameObject grid = CreateGrid();
            Camera playerCamera = CreatePlayer(inputActions, new Vector3(plotCenter.x, PlayerSpawnHeight, 5f));
            GridCursor gridCursor = CreateGridCursor(playerCamera);
            BuildToolController controller = CreateBuilding();
            SurroundingsBuilder.CreateGrass(controller, playerCamera);
            SurroundingsBuilder.CreateFlowers(controller);
            FoundationTool foundationTool = CreateFoundationTool(controller, gridCursor);
            WallTool wallTool = CreateLineTool<WallTool>(controller, gridCursor);
            FenceTool fenceTool = CreateLineTool<FenceTool>(controller, gridCursor);
            OpeningTool windowTool = CreateOpeningTool(controller, gridCursor, playerCamera, WallModule.Window);
            OpeningTool doorTool = CreateOpeningTool(controller, gridCursor, playerCamera, WallModule.Door);
            EraseTool eraseTool = CreateEraseTool(controller, gridCursor, playerCamera);
            StairsTool stairsTool = CreateStairsTool(controller, gridCursor);
            RoofTool roofTool = CreateRoofTool(controller, gridCursor);
            PaintTool paintTool = CreatePaintTool(controller, gridCursor, playerCamera);
            // Element index + 1 = number key (see docs/GDD.md).
            ConfigureController(controller, gridCursor, grid,
                foundationTool, wallTool, windowTool, doorTool, stairsTool, roofTool, fenceTool, paintTool, eraseTool);
            Transform hud = CreateHud();
            CreateModeLabel(hud, controller);
            CreateToolbar(hud, controller);
            CreateToolHint(hud, controller);
            DoorInteractor doors = CreateDoorInteractor(hud, controller, playerCamera);
            SaveController save = CreateSaveController(hud, controller);
            GamePause pause = CreatePauseMenu(hud, controller, save, doors);
            CommissionUiBuilder.CreateHud(hud, controller, CommissionUiBuilder.CreateResult(hud, pause, save));
            LightingStyleApplier.Apply();

            GameFont.ApplyToScene();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings();

            Debug.Log($"Scena testowa gotowa: {ScenePath}");
        }

        private static GameObject CreateGrid()
        {
            var grid = new GameObject("PlotGrid", typeof(MeshFilter), typeof(MeshRenderer), typeof(GridVisual));
            var renderer = grid.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = GetOrCreateMaterial("GridLines", UnlitShader, new Color(0.2f, 0.32f, 0.16f));
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return grid;
        }

        /// <summary>
        /// First-person player with its own camera, standing at <paramref name="position"/> and facing +Z.
        /// Also used by other scene builders.
        /// </summary>
        public static Camera CreatePlayer(InputActionAsset inputActions, Vector3 position)
        {
            var player = new GameObject("Player");
            player.transform.position = position;

            var controller = player.AddComponent<CharacterController>();
            controller.height = PlayerHeight;
            controller.radius = PlayerRadius;
            controller.skinWidth = PlayerSkinWidth;
            controller.center = new Vector3(0f, PlayerHeight / 2f, 0f);

            var cameraObject = new GameObject("PlayerCamera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, EyeHeight, 0f);

            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<CameraSettings>();
            camera.nearClipPlane = 0.05f;
            cameraObject.AddComponent<AudioListener>();

            var fps = player.AddComponent<FirstPersonController>();
            var serialized = new SerializedObject(fps);
            serialized.FindProperty("_actions").objectReferenceValue = inputActions;
            serialized.FindProperty("_cameraPivot").objectReferenceValue = cameraObject.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return camera;
        }

        private static GridCursor CreateGridCursor(Camera playerCamera)
        {
            var cursorRoot = new GameObject("GridCursor");

            GameObject cellHighlight = CreateMarker(PrimitiveType.Quad, "CellHighlight", cursorRoot.transform,
                GetOrCreateMaterial("CellHighlight", UnlitShader, new Color(1f, 0.85f, 0.2f)));
            cellHighlight.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            float cellVisualSize = GridSettings.CellSize * 0.9f;
            cellHighlight.transform.localScale = new Vector3(cellVisualSize, cellVisualSize, 1f);

            GameObject edgeHighlight = CreateMarker(PrimitiveType.Cube, "EdgeHighlight", cursorRoot.transform,
                GetOrCreateMaterial("EdgeHighlight", UnlitShader, new Color(1f, 0.45f, 0.1f)));
            edgeHighlight.transform.localScale =
                new Vector3(GridSettings.CellSize, EdgeMarkerThickness, EdgeMarkerThickness);

            var gridCursor = cursorRoot.AddComponent<GridCursor>();
            var serialized = new SerializedObject(gridCursor);
            serialized.FindProperty("_camera").objectReferenceValue = playerCamera;
            serialized.FindProperty("_cellHighlight").objectReferenceValue = cellHighlight.transform;
            serialized.FindProperty("_edgeHighlight").objectReferenceValue = edgeHighlight.transform;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return gridCursor;
        }

        private static BuildToolController CreateBuilding()
        {
            var buildingObject = new GameObject("Building");
            var controller = buildingObject.AddComponent<BuildToolController>();

            var view = buildingObject.AddComponent<BuildingView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_slabMaterial").objectReferenceValue =
                TexturedMaterialsCreator.Paving();

            Material[] wallMaterials = StylizedMaterialsCreator.LoadWallMaterials();
            serialized.FindProperty("_upperSlabMaterial").objectReferenceValue =
                wallMaterials[WallMeshBuilder.WoodSubmesh];
            SerializedProperty finishes = serialized.FindProperty("_wallMaterials");
            finishes.arraySize = WallFinishes.Count;
            for (int i = 0; i < WallFinishes.Count; i++)
            {
                finishes.GetArrayElementAtIndex(i).objectReferenceValue =
                    wallMaterials[WallMeshBuilder.FinishSubmesh((WallFinish)i)];
            }

            serialized.FindProperty("_frameMaterial").objectReferenceValue = wallMaterials[WallMeshBuilder.FrameSubmesh];
            serialized.FindProperty("_glassMaterial").objectReferenceValue = wallMaterials[WallMeshBuilder.GlassSubmesh];
            serialized.FindProperty("_woodMaterial").objectReferenceValue = wallMaterials[WallMeshBuilder.WoodSubmesh];
            serialized.FindProperty("_leavesMaterial").objectReferenceValue =
                wallMaterials[WallMeshBuilder.LeavesSubmesh];
            serialized.FindProperty("_flowerMaterial").objectReferenceValue =
                wallMaterials[WallMeshBuilder.FlowerSubmesh];

            // Order = RoofData.Color.
            string[] roofColors = { nameof(ArtPalette.RoofTeal), nameof(ArtPalette.RoofRaspberry) };
            SerializedProperty roofMaterials = serialized.FindProperty("_roofMaterials");
            SerializedProperty tileMaterials = serialized.FindProperty("_roofTileMaterials");
            SerializedProperty shadeMaterials = serialized.FindProperty("_roofShadeMaterials");
            roofMaterials.arraySize = tileMaterials.arraySize = roofColors.Length;
            shadeMaterials.arraySize = roofColors.Length * RoofTilesMesh.ShadeCount;
            for (int i = 0; i < roofColors.Length; i++)
            {
                roofMaterials.GetArrayElementAtIndex(i).objectReferenceValue =
                    StylizedMaterialsCreator.Load(roofColors[i]);
                tileMaterials.GetArrayElementAtIndex(i).objectReferenceValue =
                    TexturedMaterialsCreator.RoofTiles(roofColors[i]);

                Material[] shades = StylizedMaterialsCreator.LoadRoofShades(roofColors[i]);
                for (int shade = 0; shade < shades.Length; shade++)
                {
                    shadeMaterials.GetArrayElementAtIndex(i * shades.Length + shade).objectReferenceValue =
                        shades[shade];
                }
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();

            var fences = buildingObject.AddComponent<FenceView>();
            serialized = new SerializedObject(fences);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_fenceMaterial").objectReferenceValue =
                wallMaterials[WallMeshBuilder.FrameSubmesh];
            serialized.FindProperty("_gateMaterial").objectReferenceValue =
                wallMaterials[WallMeshBuilder.WoodSubmesh];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return controller;
        }

        private static void ConfigureController(BuildToolController controller, GridCursor gridCursor,
            GameObject grid, params MonoBehaviour[] tools)
        {
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_grid").objectReferenceValue = grid;

            SerializedProperty toolsProperty = serialized.FindProperty("_tools");
            toolsProperty.arraySize = tools.Length;
            for (int i = 0; i < tools.Length; i++)
            {
                toolsProperty.GetArrayElementAtIndex(i).objectReferenceValue = tools[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static FoundationTool CreateFoundationTool(BuildToolController controller, GridCursor gridCursor)
        {
            var toolObject = new GameObject("FoundationTool");

            GameObject preview = CreateMarker(PrimitiveType.Quad, "RectPreview", toolObject.transform,
                GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true));
            preview.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var guidesObject = new GameObject("GuideLines", typeof(MeshFilter), typeof(MeshRenderer));
            guidesObject.transform.SetParent(toolObject.transform, false);
            guidesObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var guides = guidesObject.AddComponent<GuideLinesView>();
            var guidesSerialized = new SerializedObject(guides);
            guidesSerialized.FindProperty("_lineMaterial").objectReferenceValue =
                GetOrCreateMaterial("GuideLine", UnlitShader, new Color(0.55f, 0.8f, 1f));
            guidesSerialized.FindProperty("_alignedMaterial").objectReferenceValue =
                GetOrCreateMaterial("GuideLineAligned", UnlitShader, new Color(1f, 0.95f, 0.35f));
            guidesSerialized.ApplyModifiedPropertiesWithoutUndo();

            var tool = toolObject.AddComponent<FoundationTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_preview").objectReferenceValue = preview.GetComponent<MeshRenderer>();
            serialized.FindProperty("_guides").objectReferenceValue = guides;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        // Tools drawing along grid edges: walls and fences.
        private static T CreateLineTool<T>(BuildToolController controller, GridCursor gridCursor) where T : LineTool
        {
            var toolObject = new GameObject(typeof(T).Name);

            GameObject segment = CreateMarker(PrimitiveType.Cube, "SegmentPreview", toolObject.transform,
                GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true));

            var tool = toolObject.AddComponent<T>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_segmentTemplate").objectReferenceValue = segment.GetComponent<MeshRenderer>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        private static OpeningTool CreateOpeningTool(BuildToolController controller, GridCursor gridCursor,
            Camera playerCamera, WallModule module)
        {
            var toolObject = new GameObject($"{module}Tool");
            Material previewMaterial = GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true);

            GameObject highlight = CreateMarker(PrimitiveType.Cube, "WallHighlight", toolObject.transform,
                previewMaterial);

            var tool = toolObject.AddComponent<OpeningTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_camera").objectReferenceValue = playerCamera;
            serialized.FindProperty("_module").enumValueIndex = (int)module;
            serialized.FindProperty("_highlight").objectReferenceValue = highlight.GetComponent<MeshRenderer>();

            if (module == WallModule.Door)
            {
                // The leaf mesh has one submesh per wall material; the preview draws them all in one color.
                var leaf = new GameObject("LeafPreview", typeof(MeshFilter), typeof(MeshRenderer));
                leaf.transform.SetParent(toolObject.transform, false);
                var renderer = leaf.GetComponent<MeshRenderer>();
                var materials = new Material[WallMeshBuilder.SubmeshCount];
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = previewMaterial;
                }

                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                serialized.FindProperty("_leafPreview").objectReferenceValue = leaf.GetComponent<MeshFilter>();
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        private static PaintTool CreatePaintTool(BuildToolController controller, GridCursor gridCursor,
            Camera playerCamera)
        {
            var toolObject = new GameObject("PaintTool");
            GameObject highlight = CreateMarker(PrimitiveType.Cube, "WallHighlight", toolObject.transform,
                GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true));

            var tool = toolObject.AddComponent<PaintTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_camera").objectReferenceValue = playerCamera;
            serialized.FindProperty("_highlight").objectReferenceValue = highlight.GetComponent<MeshRenderer>();

            // Order = WallFinish.
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Color[] colors = { palette.WallCream, palette.WallPeach, palette.WallBrick };
            SerializedProperty finishColors = serialized.FindProperty("_finishColors");
            finishColors.arraySize = colors.Length;
            for (int i = 0; i < colors.Length; i++)
            {
                finishColors.GetArrayElementAtIndex(i).colorValue = colors[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        private static StairsTool CreateStairsTool(BuildToolController controller, GridCursor gridCursor)
        {
            var toolObject = new GameObject("StairsTool");

            var preview = new GameObject("StairsPreview", typeof(MeshFilter), typeof(MeshRenderer));
            preview.transform.SetParent(toolObject.transform, false);
            var renderer = preview.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true);
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            var tool = toolObject.AddComponent<StairsTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_preview").objectReferenceValue = preview.GetComponent<MeshFilter>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        private static RoofTool CreateRoofTool(BuildToolController controller, GridCursor gridCursor)
        {
            var toolObject = new GameObject("RoofTool");

            var preview = new GameObject("RoofPreview", typeof(MeshFilter), typeof(MeshRenderer));
            preview.transform.SetParent(toolObject.transform, false);
            Material material = GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true);
            var materials = new Material[RoofMeshBuilder.SubmeshCount];
            System.Array.Fill(materials, material);
            var renderer = preview.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;

            var tool = toolObject.AddComponent<RoofTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_preview").objectReferenceValue = preview.GetComponent<MeshFilter>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        // "[E] open the door" under the crosshair, shown while looking at a door.
        private static DoorInteractor CreateDoorInteractor(Transform hud, BuildToolController controller, Camera playerCamera)
        {
            TextMeshProUGUI prompt = CreateCenteredLabel(hud, "DoorPrompt", -60f);
            prompt.gameObject.SetActive(false);

            var interactor = playerCamera.transform.parent.gameObject.AddComponent<DoorInteractor>();
            var serialized = new SerializedObject(interactor);
            serialized.FindProperty("_camera").objectReferenceValue = playerCamera;
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_prompt").objectReferenceValue = prompt;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return interactor;
        }

        // F5 / F9 with a message above the crosshair.
        private static SaveController CreateSaveController(Transform hud, BuildToolController controller)
        {
            var save = controller.gameObject.AddComponent<SaveController>();
            var serialized = new SerializedObject(save);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_message").objectReferenceValue = CreateCenteredLabel(hud, "SaveMessage", 330f);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return save;
        }

        // Esc: a dimmed screen with a column of buttons.
        private static GamePause CreatePauseMenu(Transform hud, BuildToolController controller, SaveController save,
            DoorInteractor doors)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Color dim = palette.UiText;
            dim.a = 0.6f;
            GameObject screen = MenuUiFactory.CreateScreen(hud, "PauseMenu", dim);
            screen.transform.SetSiblingIndex(hud.childCount - 2); // over the HUD, but under the save message
            RectTransform panel = WoodUi.CreatePanel(screen.transform, PausePanelSize);
            Transform column = MenuUiFactory.CreateColumn(panel);
            MenuUiFactory.CreateText(column, "Pauza", 60f, palette.WoodText, new Vector2(560f, 100f));

            var player = doors.GetComponent<FirstPersonController>();
            var playerSerialized = new SerializedObject(player);
            playerSerialized.FindProperty("_escapeFreesCursor").boolValue = false;
            playerSerialized.ApplyModifiedPropertiesWithoutUndo();

            var pause = hud.gameObject.AddComponent<GamePause>();
            var serialized = new SerializedObject(pause);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_player").objectReferenceValue = player;
            serialized.FindProperty("_doors").objectReferenceValue = doors;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var menu = hud.gameObject.AddComponent<PauseMenu>();
            serialized = new SerializedObject(menu);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_save").objectReferenceValue = save;
            serialized.FindProperty("_pause").objectReferenceValue = pause;
            serialized.FindProperty("_panel").objectReferenceValue = screen;
            serialized.FindProperty("_buttons").objectReferenceValue = panel.gameObject;
            serialized.FindProperty("_settingsScreen").objectReferenceValue = SettingsUiBuilder.Create(screen.transform);
            serialized.FindProperty("_resume").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wróć do budowy");
            serialized.FindProperty("_saveHouse").objectReferenceValue = MenuUiFactory.CreateButton(column, "Zapisz");
            serialized.FindProperty("_loadHouse").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wczytaj");
            serialized.FindProperty("_settings").objectReferenceValue = MenuUiFactory.CreateButton(column, "Ustawienia");
            serialized.FindProperty("_mainMenu").objectReferenceValue = MenuUiFactory.CreateButton(column, "Menu główne");
            serialized.FindProperty("_quit").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wyjście z gry");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            screen.SetActive(false);
            MenuUiFactory.CreateEventSystem();
            return pause;
        }

        private static TextMeshProUGUI CreateCenteredLabel(Transform hud, string name, float offset)
        {
            var labelObject = new GameObject(name, typeof(RectTransform));
            labelObject.transform.SetParent(hud, false);
            var rect = labelObject.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(0f, offset);
            rect.sizeDelta = new Vector2(700f, 40f);

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = HudFontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
            return label;
        }

        private static EraseTool CreateEraseTool(BuildToolController controller, GridCursor gridCursor,
            Camera playerCamera)
        {
            var toolObject = new GameObject("EraseTool");

            GameObject highlight = CreateMarker(PrimitiveType.Cube, "EraseHighlight", toolObject.transform,
                GetOrCreateMaterial("BuildPreview", UnlitShader, Color.white, transparent: true));

            var tool = toolObject.AddComponent<EraseTool>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_cursor").objectReferenceValue = gridCursor;
            serialized.FindProperty("_camera").objectReferenceValue = playerCamera;
            serialized.FindProperty("_highlight").objectReferenceValue = highlight.GetComponent<MeshRenderer>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return tool;
        }

        private static GameObject CreateMarker(PrimitiveType type, string name, Transform parent, Material material)
        {
            GameObject marker = GameObject.CreatePrimitive(type);
            marker.name = name;
            marker.transform.SetParent(parent, false);
            Object.DestroyImmediate(marker.GetComponent<Collider>());

            var renderer = marker.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return marker;
        }

        // Screen-space canvas with the crosshair in the middle.
        private static Transform CreateHud()
        {
            GameObject canvasObject = MenuUiFactory.CreateCanvas("HUD");

            var crosshair = new GameObject("Crosshair", typeof(RectTransform));
            crosshair.transform.SetParent(canvasObject.transform, false);

            CreateCrosshairBar(crosshair.transform, "Horizontal", new Vector2(16f, 2f));
            CreateCrosshairBar(crosshair.transform, "Vertical", new Vector2(2f, 16f));
            return canvasObject.transform;
        }

        private static void CreateModeLabel(Transform hud, BuildToolController controller)
        {
            var labelObject = new GameObject("ModeLabel", typeof(RectTransform));
            labelObject.transform.SetParent(hud, false);

            var rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(HudMargin, -HudMargin);
            rect.sizeDelta = new Vector2(1100f, 40f);

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = HudFontSize;
            label.alignment = TextAlignmentOptions.TopLeft;
            label.color = ArtPaletteCreator.GetOrCreate().WoodText;
            label.raycastTarget = false;

            var modeHud = labelObject.AddComponent<BuildModeHud>();
            var serialized = new SerializedObject(modeHud);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_label").objectReferenceValue = label;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Sign above the tool bar, as wide as its text.
        private static void CreateToolHint(Transform hud, BuildToolController controller)
        {
            var holder = new GameObject("ToolHint", typeof(RectTransform));
            holder.transform.SetParent(hud, false);
            var holderRect = holder.GetComponent<RectTransform>();
            holderRect.anchorMin = holderRect.anchorMax = holderRect.pivot = new Vector2(0.5f, 0f);
            holderRect.anchoredPosition = new Vector2(0f, HintBottom);
            holderRect.sizeDelta = new Vector2(0f, HintHeight);

            var sign = new GameObject("Sign", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup),
                typeof(ContentSizeFitter));
            sign.transform.SetParent(holder.transform, false);
            sign.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, HintHeight);
            var image = sign.GetComponent<Image>();
            WoodUi.MakeButton(image, HintHeight);
            image.raycastTarget = false;

            var layout = sign.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(HintSidePadding, HintSidePadding, 0, 0);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            sign.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var text = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(sign.transform, false);
            text.fontSize = HintFontSize;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.color = ArtPaletteCreator.GetOrCreate().WoodText;
            text.raycastTarget = false;

            var hint = holder.AddComponent<ToolHintHud>();
            var serialized = new SerializedObject(hint);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_sign").objectReferenceValue = sign;
            serialized.FindProperty("_label").objectReferenceValue = text;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // Tool bar at the bottom: a row of rounded slots, filled by ToolbarHud at runtime.
        private static void CreateToolbar(Transform hud, BuildToolController controller)
        {
            var bar = new GameObject("Toolbar", typeof(RectTransform), typeof(HorizontalLayoutGroup),
                typeof(ContentSizeFitter));
            bar.transform.SetParent(hud, false);

            var barRect = bar.GetComponent<RectTransform>();
            barRect.anchorMin = barRect.anchorMax = barRect.pivot = new Vector2(0.5f, 0f);
            barRect.anchoredPosition = new Vector2(0f, HudMargin);

            var layout = bar.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = ToolbarSpacing;
            layout.childAlignment = TextAnchor.LowerCenter;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            var fitter = bar.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Disabled template; the layout ignores it.
            var slot = new GameObject("SlotTemplate", typeof(RectTransform), typeof(Image));
            slot.transform.SetParent(bar.transform, false);
            var slotRect = slot.GetComponent<RectTransform>();
            slotRect.sizeDelta = ToolbarSlotSize;
            slotRect.pivot = new Vector2(0.5f, 0f); // the active slot grows upwards
            var slotImage = slot.GetComponent<Image>();
            WoodUi.MakeSlot(slotImage);
            slotImage.raycastTarget = false;
            slot.SetActive(false);

            var icon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            icon.transform.SetParent(slot.transform, false);
            var iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = iconRect.anchorMax = iconRect.pivot = new Vector2(0.5f, 1f);
            iconRect.anchoredPosition = new Vector2(0f, -ToolbarIconTopMargin);
            iconRect.sizeDelta = Vector2.one * ToolbarIconSize;
            var iconImage = icon.GetComponent<Image>();
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;

            TextMeshProUGUI keyLabel = CreateSlotLabel(slot.transform, "Key", 20f, TextAlignmentOptions.TopLeft,
                FontStyles.Bold);
            TextMeshProUGUI nameLabel = CreateSlotLabel(slot.transform, "Name", 19f, TextAlignmentOptions.Bottom,
                FontStyles.Bold);

            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Color slotColor = Color.white * ToolbarSlotBrightness;
            slotColor.a = 1f;

            var toolbar = bar.AddComponent<ToolbarHud>();
            var serialized = new SerializedObject(toolbar);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_slotTemplate").objectReferenceValue = slotImage;
            serialized.FindProperty("_keyLabelTemplate").objectReferenceValue = keyLabel;
            serialized.FindProperty("_nameLabelTemplate").objectReferenceValue = nameLabel;
            serialized.FindProperty("_iconTemplate").objectReferenceValue = iconImage;
            SerializedProperty icons = serialized.FindProperty("_icons");
            icons.arraySize = ToolIcons.Length;
            for (int i = 0; i < ToolIcons.Length; i++)
            {
                icons.GetArrayElementAtIndex(i).objectReferenceValue = AiSpriteLoader.Load(ToolIcons[i]);
            }

            serialized.FindProperty("_slotColor").colorValue = slotColor;
            serialized.FindProperty("_activeColor").colorValue = Color.white; // the full brightness of the wood
            serialized.FindProperty("_textColor").colorValue = palette.WoodText;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TextMeshProUGUI CreateSlotLabel(Transform slot, string name, float fontSize,
            TextAlignmentOptions alignment, FontStyles style)
        {
            var labelObject = new GameObject(name, typeof(RectTransform));
            labelObject.transform.SetParent(slot, false);

            var rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(16f, 17f);
            rect.offsetMax = new Vector2(-16f, -14f);

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.alignment = alignment;
            label.raycastTarget = false;
            return label;
        }

        private static void CreateCrosshairBar(Transform parent, string name, Vector2 size)
        {
            var bar = new GameObject(name, typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(parent, false);
            bar.GetComponent<RectTransform>().sizeDelta = size;

            var image = bar.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.85f);
            image.raycastTarget = false;
        }

        private static Material GetOrCreateMaterial(string name, string shaderName, Color color,
            bool transparent = false)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError($"Nie znaleziono shadera: {shaderName}");
                shader = Shader.Find("Standard");
            }

            material = new Material(shader);
            material.SetColor("_BaseColor", color);
            if (transparent)
            {
                UrpMaterialUtility.MakeTransparent(material);
            }

            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void AddSceneToBuildSettings()
        {
            foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            {
                if (existing.path == ScenePath)
                {
                    return;
                }
            }

            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes)
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
