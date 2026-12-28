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

        // Unity's plane primitive is 10 × 10 m; the ground should reach the horizon.
        private const float GroundScale = 20f;

        private const string Controls =
            "WASD, mysz, Spacja, Shift: ruch   ·   B: spacer / budowa   ·   1–7: narzędzia   ·   PgUp / PgDn: kondygnacja\n" +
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
            Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 2f, 0f), Quaternion.identity);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(GroundScale, 1f, GroundScale);
            ground.GetComponent<MeshRenderer>().sharedMaterial =
                StylizedMaterialsCreator.Load(nameof(ArtPalette.GrassLight));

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
            serialized.FindProperty("_newHouse").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Nowa budowa");
            serialized.FindProperty("_continue").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Kontynuuj zapisany dom");
            serialized.FindProperty("_quit").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wyjście");
            serialized.ApplyModifiedPropertiesWithoutUndo();

            MenuUiFactory.CreateText(column, Controls, 24f, palette.UiText, new Vector2(1700f, 130f));
        }
    }
}
