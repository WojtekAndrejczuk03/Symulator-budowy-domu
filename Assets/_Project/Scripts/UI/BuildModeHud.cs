using HouseBuilder.Building;
using TMPro;
using UnityEngine;

namespace HouseBuilder.UI
{
    /// <summary>Shows the current mode, build tool and storey in a corner of the screen.</summary>
    public class BuildModeHud : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private TMP_Text _label;

        // Start, not OnEnable: the controller sets up its tools in Awake.
        private void Start()
        {
            _controller.StateChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_controller != null)
            {
                _controller.StateChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            IBuildTool tool = _controller.ActiveTool;
            string floor = _controller.ActiveFloor == 0 ? "parter" : "piętro";
            _label.text = _controller.IsBuildMode
                ? $"Budowa · {tool?.DisplayName ?? "brak narzędzia"} · {floor}   <alpha=#CC>[B] spacer   [PgUp/PgDn] kondygnacja"
                : "Spacer   <alpha=#CC>[B] budowa";
        }
    }
}
