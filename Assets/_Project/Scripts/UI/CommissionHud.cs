using System.Collections.Generic;
using System.Text;
using HouseBuilder.Building;
using HouseBuilder.Model;
using HouseBuilder.Save;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.UI
{
    /// <summary>
    /// The current commission in a corner of the screen: goals crossed out as they are met, and the stars
    /// the house would get now. Enter hands the house over. Hidden when building freely.
    /// </summary>
    public class CommissionHud : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private CommissionResult _result;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _goals;
        [SerializeField] private TMP_Text _hint;
        [SerializeField] private StarsView _stars;
        [SerializeField] private Color _metColor = Color.green;

        private Commission _commission;
        private int _starCount;
        private bool _isDirty = true;

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _commission = GameSession.Commission;
            _panel.SetActive(_commission != null);
            if (_commission == null)
            {
                enabled = false;
                return;
            }

            _title.text = _commission.Title;
            _controller.Building.BuildingChanged += OnBuildingChanged;
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
            }
        }

        private void OnBuildingChanged(int floor) => _isDirty = true;

        private void Update()
        {
            // One command can change several storeys; the goals are checked once.
            if (_isDirty)
            {
                _isDirty = false;
                Refresh();
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && !_controller.IsSuspended && _starCount > 0
                && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
            {
                _result.Show(_commission, _starCount);
            }
        }

        private void Refresh()
        {
            _starCount = _commission.Stars(_controller.Building);
            _stars.Show(_starCount);

            var text = new StringBuilder();
            AppendGoals(text, _commission.Required);
            text.Append("\n<b>Na dodatkowe gwiazdki</b>\n");
            AppendGoals(text, _commission.Bonus);
            _goals.text = text.ToString();
            _hint.text = _starCount > 0 ? "<b>[Enter] oddaj dom</b>" : "Spełnij cele, żeby oddać dom";
        }

        private void AppendGoals(StringBuilder text, IReadOnlyList<CommissionGoal> goals)
        {
            foreach (CommissionGoal goal in goals)
            {
                GoalProgress progress = goal.Check(_controller.Building);
                if (progress.IsMet)
                {
                    text.Append($"<color=#{ColorUtility.ToHtmlStringRGB(_metColor)}><s>{goal.Text}</s></color>\n");
                }
                else if (progress.IsUpperLimit || progress.Limit > 1)
                {
                    text.Append($"{goal.Text}   <b>{progress.Current}/{progress.Limit}</b>\n");
                }
                else
                {
                    text.Append($"{goal.Text}\n");
                }
            }
        }
    }
}
