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

        // Layout over the title picture: the sign and buttons on the left, the house on the right.
        private static readonly Vector2 SignPosition = new Vector2(70f, -50f);
        private static readonly Vector2 SignSize = new Vector2(880f, 270f);
        private static readonly Vector2 ButtonsPosition = new Vector2(230f, -360f);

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

            GameFont.ApplyToScene();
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
            CreateSign(main, palette);

            Transform column = MenuUiFactory.CreateColumn(main);
            MenuUiFactory.Anchor(column, new Vector2(0f, 1f), ButtonsPosition);

            var menu = canvas.AddComponent<MainMenu>();
            var serialized = new SerializedObject(menu);
            serialized.FindProperty("_commissions").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Zlecenia");
            serialized.FindProperty("_newHouse").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Nowa budowa swobodna");
            serialized.FindProperty("_continue").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Kontynuuj zapisany dom");
            serialized.FindProperty("_main").objectReferenceValue = main.gameObject;
            serialized.FindProperty("_commissionList").objectReferenceValue =
                CommissionUiBuilder.CreateList(canvas.transform);
            serialized.FindProperty("_settingsScreen").objectReferenceValue = SettingsUiBuilder.Create(canvas.transform);
            serialized.FindProperty("_settings").objectReferenceValue = MenuUiFactory.CreateButton(column, "Ustawienia");
            serialized.FindProperty("_quit").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wyjście");
            serialized.ApplyModifiedPropertiesWithoutUndo();

        }

        private static void CreateSign(Transform parent, ArtPalette palette)
        {
            var sign = new GameObject("Sign", typeof(RectTransform), typeof(Image));
            sign.transform.SetParent(parent, false);
            var image = sign.GetComponent<Image>();
            image.sprite = AiSpriteLoader.Load("ui_sign");
            image.enabled = image.sprite != null;
            image.raycastTarget = false;
            MenuUiFactory.Anchor(sign.transform, new Vector2(0f, 1f), SignPosition);
            ((RectTransform)sign.transform).sizeDelta = SignSize;

            TextMeshProUGUI title = MenuUiFactory.CreateText(sign.transform, "Symulator\nbudowy domu", 84f,
                palette.WoodText, SignSize);
            title.fontStyle = FontStyles.Bold;
            title.lineSpacing = -20f;
        }
    }
}
