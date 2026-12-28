using System;
using UnityEngine;

namespace HouseBuilder.Settings
{
    /// <summary>The player's preferences, kept between runs of the game.</summary>
    public static class GameSettings
    {
        public const float MinSensitivity = 0.2f;
        public const float MaxSensitivity = 3f;
        public const float DefaultSensitivity = 1f;

        public const float MinFieldOfView = 50f;
        public const float MaxFieldOfView = 90f;
        public const float DefaultFieldOfView = 60f;

        private const string SensitivityKey = "settings.mouseSensitivity";
        private const string FieldOfViewKey = "settings.fieldOfView";

        private static readonly Vector2Int WindowSize = new Vector2Int(1280, 720);

        public static event Action Changed;

        /// <summary>Multiplier of the normal mouse speed.</summary>
        public static float MouseSensitivity
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity), MinSensitivity, MaxSensitivity);
            set => Set(SensitivityKey, Mathf.Clamp(value, MinSensitivity, MaxSensitivity));
        }

        /// <summary>Vertical field of view, in degrees.</summary>
        public static float FieldOfView
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat(FieldOfViewKey, DefaultFieldOfView), MinFieldOfView, MaxFieldOfView);
            set => Set(FieldOfViewKey, Mathf.Clamp(value, MinFieldOfView, MaxFieldOfView));
        }

        /// <summary>Unity remembers the screen mode by itself.</summary>
        public static void SetFullScreen(bool fullScreen)
        {
            if (fullScreen)
            {
                Resolution desktop = Screen.currentResolution;
                Screen.SetResolution(desktop.width, desktop.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Screen.SetResolution(WindowSize.x, WindowSize.y, FullScreenMode.Windowed);
            }
        }

        public static void Save() => PlayerPrefs.Save();

        private static void Set(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            Changed?.Invoke();
        }
    }
}
