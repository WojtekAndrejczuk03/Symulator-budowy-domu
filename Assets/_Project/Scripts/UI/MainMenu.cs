using HouseBuilder.Save;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Main menu: pick a commission, build freely, continue the saved house, settings, or quit.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _commissions;
        [SerializeField] private Button _newHouse;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _quit;

        [Header("Screens")]
        [SerializeField] private GameObject _main;
        [SerializeField] private CommissionList _commissionList;
        [SerializeField] private SettingsScreen _settingsScreen;

        private void Start()
        {
            _commissions.onClick.AddListener(() => Show(_commissionList.gameObject));
            _settings.onClick.AddListener(() => Show(_settingsScreen.gameObject));
            _commissionList.BackClicked += () => Show(_main);
            _settingsScreen.BackClicked += () => Show(_main);
            _newHouse.onClick.AddListener(() => GameScenes.PlayFree(loadSave: false));
            _continue.onClick.AddListener(() => GameScenes.PlayFree(loadSave: true));
            _quit.onClick.AddListener(GameScenes.Quit);
            _continue.interactable = SaveService.Default.Exists;
            Show(_main);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Show(_main);
            }
        }

        private void Show(GameObject screen)
        {
            _main.SetActive(screen == _main);
            _commissionList.gameObject.SetActive(screen == _commissionList.gameObject);
            _settingsScreen.gameObject.SetActive(screen == _settingsScreen.gameObject);
        }
    }
}
