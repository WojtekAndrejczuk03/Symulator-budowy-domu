using HouseBuilder.UI;
using HouseBuilder.View;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Builds the main menu scene from code and puts the game's scenes into the build settings.
    /// Menu: HouseBuilder → Utwórz menu główne.
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        private const string ScenesFolder = "Assets/_Project/Scenes";
        private const string ScenePath = ScenesFolder + "/" + GameScenes.MainMenu + ".unity";
        private const string SandboxPath = ScenesFolder + "/" + GameScenes.Sandbox + ".unity";

        // Above the edge of the plot, looking over it at the trees.
        private static readonly Vector3 CameraPosition = new Vector3(25f, 4f, 22f);
        private static readonly Quaternion CameraRotation = Quaternion.Euler(2f, 0f, 0f);

        // Layout over the title picture: the name in the sky, buttons on the left, the house on the right.
        private static readonly Vector2 TitlePosition = new Vector2(0f, -70f);
        private static readonly Vector2 ButtonsPosition = new Vector2(130f, -10f);
        private static readonly Vector2 ControlsPosition = new Vector2(0f, 30f);
        private const float ControlsBackgroundAlpha = 0.8f;

        private const string Controls =
            "WASD, mysz, Spacja, Shift: ruch   ·   B: spacer / budowa   ·   1–9: narzędzia   ·   PgUp / PgDn: kondygnacja\n" +
            "R, Q / E: obrót i wariant   ·   Ctrl+Z / Ctrl+Y: cofnij / ponów   ·   F5 / F9: zapis / wczytanie   ·   Esc: pauza";

        /// <summary>Both scenes of the game, e.g. from the console with -executeMethod.</summary>
        [MenuItem("HouseBuilder/Utwórz wszystkie sceny gry")]
        public static void BuildAll()
        {
            SandboxSceneBuilder.Build();
            Build();
        }

        [MenuItem("HouseBuilder/Utwórz menu główne")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null && !Application.isBatchMode &&
                !EditorUtility.DisplayDialog("Menu główne",
                    $"Scena {ScenePath} już istnieje. Zbudować ją od nowa?", "Tak", "Anuluj"))
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Camera.main.transform.SetPositionAndRotation(CameraPosition, CameraRotation);
            SurroundingsBuilder.CreateLandscape();

            CreateMenu();
            LightingStyleApplier.Apply();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true), // the game starts here
                new EditorBuildSettingsScene(SandboxPath, true)
            };
            Debug.Log($"Menu główne gotowe: {ScenePath}");
        }

        private static void CreateMenu()
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            GameObject canvas = MenuUiFactory.CreateCanvas("MainMenu");
            MenuUiFactory.CreateEventSystem();

            // Without the picture the landscape of the scene shows instead.
            Sprite picture = AiSpriteLoader.Load("title");
            if (picture != null)
            {
                MenuUiFactory.CreateBackground(canvas.transform, picture);
            }

            Transform main = MenuUiFactory.CreateGroup(canvas.transform, "Main");
            TextMeshProUGUI title = MenuUiFactory.CreateText(main, "Symulator budowy domu", 110f, palette.UiText,
                new Vector2(1600f, 170f));
            title.fontStyle = FontStyles.Bold;
            MenuUiFactory.Anchor(title.transform, new Vector2(0.5f, 1f), TitlePosition);

            Transform column = MenuUiFactory.CreateColumn(main);
            MenuUiFactory.Anchor(column, new Vector2(0f, 0.5f), ButtonsPosition);

            var menu = canvas.AddComponent<MainMenu>();
            var serialized = new SerializedObject(menu);
            serialized.FindProperty("_commissions").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Zlecenia");
            serialized.FindProperty("_newHouse").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Nowa budowa swobodna");
            serialized.FindProperty("_continue").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Kontynuuj zapisany dom");
            serialized.FindProperty("_mainColumn").objectReferenceValue = main.gameObject;
            serialized.FindProperty("_commissionList").objectReferenceValue =
                CommissionUiBuilder.CreateList(canvas.transform);
            serialized.FindProperty("_quit").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wyjście");
            serialized.ApplyModifiedPropertiesWithoutUndo();

            CreateControls(main, palette);
        }

        private static void CreateControls(Transform parent, ArtPalette palette)
        {
            Color color = palette.FrameWhite;
            color.a = ControlsBackgroundAlpha;
            GameObject panel = MenuUiFactory.CreateScreen(parent, "Controls", color);
            var image = panel.GetComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;

            var size = new Vector2(1720f, 96f);
            MenuUiFactory.Anchor(panel.transform, new Vector2(0.5f, 0f), ControlsPosition);
            ((RectTransform)panel.transform).sizeDelta = size;
            MenuUiFactory.CreateText(panel.transform, Controls, 24f, palette.UiText, size);
        }
    }
}
