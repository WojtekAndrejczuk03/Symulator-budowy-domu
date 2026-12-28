using System;
using System.IO;
using HouseBuilder.Building;
using HouseBuilder.Commands;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Save
{
    /// <summary>
    /// Quick save (F5) and quick load (F9) with a short message on the screen.
    /// Loading goes through the command stack, so Ctrl+Z brings the previous house back.
    /// </summary>
    public class SaveController : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private float _messageTime = 2.5f;

        private SaveService _service;
        private float _hideMessageAt;

        /// <summary>Set by the main menu: the next scene starts with the saved house.</summary>
        public static bool LoadOnStart { get; set; }

        /// <summary>True if the building changed since it was last saved or loaded.</summary>
        public bool HasUnsavedChanges { get; private set; }

        public bool HasSave => _service.Exists;

        private void Awake()
        {
            _service = SaveService.Default;
            _message.gameObject.SetActive(false);
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _controller.Building.BuildingChanged += OnBuildingChanged;

            if (LoadOnStart)
            {
                LoadOnStart = false;
                if (Load())
                {
                    _controller.Commands.Clear(); // there is no earlier house to go back to
                }
            }
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
            }
        }

        private void OnBuildingChanged(int floor) => HasUnsavedChanges = true;

        private void Update()
        {
            // Unscaled time: the message must also disappear while the game is paused.
            if (_message.gameObject.activeSelf && Time.unscaledTime >= _hideMessageAt)
            {
                _message.gameObject.SetActive(false);
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || _controller.IsSuspended)
            {
                return;
            }

            if (keyboard.f5Key.wasPressedThisFrame) Save();
            else if (keyboard.f9Key.wasPressedThisFrame) Load();
        }

        public bool Save()
        {
            try
            {
                _service.Save(_controller.Building);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Zapis nie powiódł się: {exception}", this);
                ShowMessage("Nie udało się zapisać domu");
                return false;
            }

            HasUnsavedChanges = false;
            ShowMessage("Dom zapisany");
            return true;
        }

        public bool Load()
        {
            if (!_service.Exists)
            {
                ShowMessage("Brak zapisanego domu");
                return false;
            }

            try
            {
                _controller.Commands.Execute(new ReplaceBuildingCommand(_service.Load()));
            }
            catch (Exception exception) when (exception is IOException or InvalidDataException
                                                  or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Wczytanie nie powiodło się: {exception}", this);
                ShowMessage("Nie udało się wczytać zapisu");
                return false;
            }

            HasUnsavedChanges = false;
            ShowMessage("Dom wczytany");
            return true;
        }

        private void ShowMessage(string text)
        {
            _message.text = text;
            _message.gameObject.SetActive(true);
            _hideMessageAt = Time.unscaledTime + _messageTime;
        }
    }
}
