using System;
using HouseBuilder.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Settings and the list of keys; opened from the main menu and from the pause menu.</summary>
    public class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private Slider _sensitivity;
        [SerializeField] private TMP_Text _sensitivityValue;
        [SerializeField] private Slider _fieldOfView;
        [SerializeField] private TMP_Text _fieldOfViewValue;
        [SerializeField] private Button _fullScreen;
        [SerializeField] private Button _defaults;
        [SerializeField] private Button _back;

        private TMP_Text _fullScreenLabel;
        private bool _isFullScreen;

        public event Action BackClicked;

        private void Awake()
        {
            _fullScreenLabel = _fullScreen.GetComponentInChildren<TMP_Text>();
            _sensitivity.minValue = GameSettings.MinSensitivity;
            _sensitivity.maxValue = GameSettings.MaxSensitivity;
            _fieldOfView.minValue = GameSettings.MinFieldOfView;
            _fieldOfView.maxValue = GameSettings.MaxFieldOfView;
            _fieldOfView.wholeNumbers = true;
            Refresh();

            _sensitivity.onValueChanged.AddListener(value =>
            {
                GameSettings.MouseSensitivity = value;
                Refresh();
            });
            _fieldOfView.onValueChanged.AddListener(value =>
            {
                GameSettings.FieldOfView = value;
                Refresh();
            });
            _fullScreen.onClick.AddListener(ToggleFullScreen);
            _defaults.onClick.AddListener(RestoreDefaults);
            _back.onClick.AddListener(() => BackClicked?.Invoke());
        }

        private void OnEnable()
        {
            _isFullScreen = Screen.fullScreen;
            Refresh();
        }

        private void OnDisable() => GameSettings.Save();

        private void ToggleFullScreen()
        {
            // Screen.fullScreen changes only at the end of the frame, so the new state is kept here.
            _isFullScreen = !_isFullScreen;
            GameSettings.SetFullScreen(_isFullScreen);
            Refresh();
        }

        private void RestoreDefaults()
        {
            GameSettings.MouseSensitivity = GameSettings.DefaultSensitivity;
            GameSettings.FieldOfView = GameSettings.DefaultFieldOfView;
            Refresh();
        }

        private void Refresh()
        {
            _sensitivity.SetValueWithoutNotify(GameSettings.MouseSensitivity);
            _fieldOfView.SetValueWithoutNotify(GameSettings.FieldOfView);
            _sensitivityValue.text = $"{GameSettings.MouseSensitivity * 100f:0}%";
            _fieldOfViewValue.text = $"{GameSettings.FieldOfView:0}°";
            _fullScreenLabel.text = _isFullScreen ? "Pełny ekran: tak" : "Pełny ekran: nie";
        }
    }
}
