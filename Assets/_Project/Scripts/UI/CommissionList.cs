using System;
using HouseBuilder.Model;
using HouseBuilder.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Commissions in the main menu, with the best results. Locked ones cannot be clicked.</summary>
    public class CommissionList : MonoBehaviour
    {
        // One per commission of the catalog, in the same order.
        [SerializeField] private Button[] _buttons;
        [SerializeField] private StarsView[] _stars;
        [SerializeField] private Button _back;

        public event Action BackClicked;

        private void Start()
        {
            _back.onClick.AddListener(() => BackClicked?.Invoke());

            CommissionProgress progress = ProgressService.Default.Load();
            for (int i = 0; i < _buttons.Length; i++)
            {
                Commission commission = CommissionCatalog.All[i];
                bool unlocked = progress.IsUnlocked(CommissionCatalog.All, i);
                string description = unlocked ? commission.Description : "Najpierw ukończ poprzednie zlecenie.";
                _buttons[i].GetComponentInChildren<TMP_Text>().text =
                    $"<b>{i + 1}. {commission.Title}</b>\n<size=75%>{description}</size>";
                _buttons[i].interactable = unlocked;
                _buttons[i].onClick.AddListener(() => GameScenes.PlayCommission(commission));
                _stars[i].Show(progress.GetStars(commission));
            }
        }
    }
}
