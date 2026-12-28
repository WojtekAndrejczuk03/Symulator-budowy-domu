using HouseBuilder.Model;
using HouseBuilder.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HouseBuilder.UI
{
    /// <summary>Moves between the main menu and the building plot, and quits the game.</summary>
    public static class GameScenes
    {
        public const string MainMenu = "MainMenu";
        public const string Sandbox = "Sandbox";

        public static void Load(string scene)
        {
            Time.timeScale = 1f; // the pause menu stops the time
            SceneManager.LoadScene(scene);
        }

        public static void PlayFree(bool loadSave)
        {
            GameSession.StartFree(loadSave);
            Load(Sandbox);
        }

        public static void PlayCommission(Commission commission)
        {
            GameSession.StartCommission(commission);
            Load(Sandbox);
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
