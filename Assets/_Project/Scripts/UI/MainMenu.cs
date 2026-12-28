using HouseBuilder.Save;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Main menu: pick a commission, build freely, continue the saved house, or quit.</summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _commissions;
        [SerializeField] private Button _newHouse;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _quit;
        [SerializeField] private GameObject _mainColumn;
        [SerializeField] private CommissionList _commissionList;

        private void Start()
        {
            _commissions.onClick.AddListener(() => ShowCommissions(true));
            _commissionList.BackClicked += () => ShowCommissions(false);
            _newHouse.onClick.AddListener(() => GameScenes.PlayFree(loadSave: false));
            _continue.onClick.AddListener(() => GameScenes.PlayFree(loadSave: true));
            _quit.onClick.AddListener(GameScenes.Quit);
            _continue.interactable = SaveService.Default.Exists;
            ShowCommissions(false);
        }

        private void ShowCommissions(bool visible)
        {
            _mainColumn.SetActive(!visible);
            _commissionList.gameObject.SetActive(visible);
        }
    }
}
