using HouseBuilder.UI;
using HouseBuilder.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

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

            Transform column = MenuUiFactory.CreateColumn(canvas.transform);
            MenuUiFactory.CreateText(column, "Symulator budowy domu", 84f, palette.UiText, new Vector2(1400f, 170f));

            var menu = canvas.AddComponent<MainMenu>();
            var serialized = new SerializedObject(menu);
            serialized.FindProperty("_commissions").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Zlecenia");
            serialized.FindProperty("_newHouse").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Nowa budowa swobodna");
            serialized.FindProperty("_continue").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Kontynuuj zapisany dom");
            serialized.FindProperty("_mainColumn").objectReferenceValue = column.gameObject;
            serialized.FindProperty("_commissionList").objectReferenceValue =
                CommissionUiBuilder.CreateList(canvas.transform);
            serialized.FindProperty("_quit").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wyjście");
            serialized.ApplyModifiedPropertiesWithoutUndo();

            MenuUiFactory.CreateText(column, Controls, 24f, palette.UiText, new Vector2(1700f, 130f));
        }
    }
}
