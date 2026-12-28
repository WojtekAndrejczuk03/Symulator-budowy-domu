using System;
using HouseBuilder.Building;
using HouseBuilder.Save;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>
    /// Pause menu under Esc. While a tool is drawing, Esc cancels the drawing instead.
    /// Leaving with unsaved changes needs a second click.
    /// </summary>
    // Runs before the tools: they react to the same Esc press and would already have stopped drawing.
    [DefaultExecutionOrder(-100)]
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private SaveController _save;
        [SerializeField] private GamePause _pause;
        [SerializeField] private GameObject _panel;
        [SerializeField] private GameObject _buttons;
        [SerializeField] private SettingsScreen _settingsScreen;

        [Header("Buttons")]
        [SerializeField] private Button _resume;
        [SerializeField] private Button _saveHouse;
        [SerializeField] private Button _loadHouse;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _mainMenu;
        [SerializeField] private Button _quit;

        private const string ConfirmText = "Dom niezapisany! Kliknij ponownie";

        // The leave button waiting for its second click, with its normal text.
        private Button _unconfirmed;
        private string _unconfirmedText;

        public bool IsPaused { get; private set; }

        private void Start()
        {
            _resume.onClick.AddListener(Resume);
            _saveHouse.onClick.AddListener(() =>
            {
                ResetConfirmation();
                _save.Save();
            });
            _loadHouse.onClick.AddListener(() =>
            {
                if (_save.Load())
                {
                    Resume();
                }
            });
            _settings.onClick.AddListener(() => ShowSettings(true));
            _settingsScreen.BackClicked += () => ShowSettings(false);
            _mainMenu.onClick.AddListener(() => Leave(_mainMenu, () => GameScenes.Load(GameScenes.MainMenu)));
            _quit.onClick.AddListener(() => Leave(_quit, GameScenes.Quit));
            _panel.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                return;
            }

            if (IsPaused && _settingsScreen.gameObject.activeSelf)
            {
                ShowSettings(false);
            }
            else if (IsPaused)
            {
                Resume();
            }
            else if (_pause.IsPaused)
            {
                // Another panel, e.g. the result of a commission, is on the screen.
            }
            else if (!(_controller.IsBuildMode && _controller.ActiveTool is { IsDrawing: true }))
            {
                Pause();
            }
        }

        public void Pause() => SetPaused(true);

        public void Resume() => SetPaused(false);

        private void SetPaused(bool paused)
        {
            IsPaused = paused;
            _pause.SetPaused(paused);
            ResetConfirmation();
            _loadHouse.interactable = _save.HasSave;
            ShowSettings(false);
            _panel.SetActive(paused);
        }

        private void ShowSettings(bool visible)
        {
            ResetConfirmation();
            _buttons.SetActive(!visible);
            _settingsScreen.gameObject.SetActive(visible);
        }

        private void Leave(Button button, Action leave)
        {
            if (!_save.HasUnsavedChanges || _unconfirmed == button)
            {
                leave();
                return;
            }

            ResetConfirmation();
            var label = button.GetComponentInChildren<TMP_Text>();
            _unconfirmed = button;
            _unconfirmedText = label.text;
            label.text = ConfirmText;
        }

        private void ResetConfirmation()
        {
            if (_unconfirmed != null)
            {
                _unconfirmed.GetComponentInChildren<TMP_Text>().text = _unconfirmedText;
                _unconfirmed = null;
            }
        }
    }
}
