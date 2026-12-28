using HouseBuilder.Building;
using TMPro;
using UnityEngine;

namespace HouseBuilder.UI
{
    /// <summary>
    /// Wooden sign above the tool bar with the active tool's current choice, e.g. the kind of a roof
    /// and the keys that change it. Hidden outside build mode and in the pause menu.
    /// </summary>
    public class ToolHintHud : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private GameObject _sign;
        [SerializeField] private TMP_Text _label;

        // After the tools, which update their state in Update.
        private void LateUpdate()
        {
            IBuildTool tool = _controller.ActiveTool;
            bool visible = tool != null && _controller.IsBuildMode && !_controller.IsSuspended;
            if (_sign.activeSelf != visible)
            {
                _sign.SetActive(visible);
            }

            if (visible)
            {
                _label.text = tool.Hint; // the label ignores an unchanged text
            }
        }
    }
}
