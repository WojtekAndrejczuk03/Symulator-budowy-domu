using System;
using System.IO;
using HouseBuilder.Model;
using HouseBuilder.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Screen after handing a house over: stars, and the way to the next commission.</summary>
    public class CommissionResult : MonoBehaviour
    {
        [SerializeField] private GamePause _pause;
        [SerializeField] private SaveController _save;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private StarsView _stars;
        [SerializeField] private Button _next;
        [SerializeField] private Button _keepBuilding;
        [SerializeField] private Button _mainMenu;

        private static readonly string[] Messages =
        {
            "", "Klient zadowolony. Da się jeszcze lepiej!", "Bardzo dobra robota!", "Dom marzeń! Lepiej się nie da."
        };

        private Commission _nextCommission;

        private void Start()
        {
            _next.onClick.AddListener(() => GameScenes.PlayCommission(_nextCommission));
            _keepBuilding.onClick.AddListener(Hide);
            _mainMenu.onClick.AddListener(() => GameScenes.Load(GameScenes.MainMenu));
            _panel.SetActive(false);
        }

        /// <summary>Saves the house and the result, and shows them.</summary>
        public void Show(Commission commission, int stars)
        {
            _save.Save();
            string message = Messages[stars];
            if (!TryRecord(commission, stars))
            {
                message += "\nNie udało się zapisać wyniku.";
            }

            _message.text = message;
            _stars.Show(stars);
            _nextCommission = CommissionCatalog.Next(commission);
            _next.gameObject.SetActive(_nextCommission != null);
            _pause.SetPaused(true);
            _panel.SetActive(true);
        }

        private void Hide()
        {
            _panel.SetActive(false);
            _pause.SetPaused(false);
        }

        private bool TryRecord(Commission commission, int stars)
        {
            try
            {
                CommissionProgress progress = ProgressService.Default.Load();
                progress.Record(commission.Id, stars);
                ProgressService.Default.Save(progress);
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Zapis wyniku nie powiódł się: {exception}", this);
                return false;
            }
        }
    }
}
