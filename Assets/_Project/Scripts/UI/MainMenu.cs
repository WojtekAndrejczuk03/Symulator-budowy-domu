using HouseBuilder.Save;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Main menu: start with an empty plot, continue the saved house, or quit.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _newHouse;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _quit;

        private void Start()
        {
            _newHouse.onClick.AddListener(() => Play(loadSave: false));
            _continue.onClick.AddListener(() => Play(loadSave: true));
            _quit.onClick.AddListener(GameScenes.Quit);
            _continue.interactable = SaveService.Default.Exists;
        }

        private static void Play(bool loadSave)
        {
            SaveController.LoadOnStart = loadSave;
            GameScenes.Load(GameScenes.Sandbox);
        }
    }
}
