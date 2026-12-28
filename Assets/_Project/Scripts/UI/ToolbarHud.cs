using System.Collections.Generic;
using HouseBuilder.Building;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>
    /// Tool bar at the bottom of the screen, shown in build mode: one slot per number key,
    /// the active tool raised and highlighted. Empty slots (tools not made yet) are dimmed.
    /// </summary>
    public class ToolbarHud : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;

        // A disabled slot that is copied for every tool: background image, icon, key and name labels.
        [SerializeField] private Image _slotTemplate;
        [SerializeField] private TMP_Text _keyLabelTemplate;
        [SerializeField] private TMP_Text _nameLabelTemplate;
        [SerializeField] private Image _iconTemplate;

        // Order = tools; a tool without an icon shows only its name.
        [SerializeField] private Sprite[] _icons;

        [Header("Colors")]
        [SerializeField] private Color _slotColor = Color.white;
        [SerializeField] private Color _activeColor = Color.yellow;
        [SerializeField] private Color _textColor = Color.black;
        [SerializeField, Range(0f, 1f)] private float _emptyAlpha = 0.35f;
        [SerializeField] private float _activeScale = 1.12f;

        private readonly List<Slot> _slots = new List<Slot>();

        private struct Slot
        {
            public Image Background;
            public TMP_Text Key;
            public TMP_Text Name;
            public Image Icon;
        }

        // Start, not Awake: the controller sets up its tools in Awake.
        private void Start()
        {
            if (_controller == null || _slotTemplate == null || _keyLabelTemplate == null || _nameLabelTemplate == null
                || _iconTemplate == null)
            {
                Debug.LogError("ToolbarHud: brakuje referencji w scenie. Przebuduj scenę: " +
                               "HouseBuilder → Utwórz scenę testową.", this);
                enabled = false;
                return;
            }

            CreateSlots();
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

        private void CreateSlots()
        {
            int keyIndex = _keyLabelTemplate.transform.GetSiblingIndex();
            int nameIndex = _nameLabelTemplate.transform.GetSiblingIndex();
            int iconIndex = _iconTemplate.transform.GetSiblingIndex();

            for (int i = 0; i < _controller.SlotCount; i++)
            {
                Image background = Instantiate(_slotTemplate, _slotTemplate.transform.parent);
                background.name = $"Slot{i + 1}";
                background.gameObject.SetActive(true);

                var slot = new Slot
                {
                    Background = background,
                    Key = background.transform.GetChild(keyIndex).GetComponent<TMP_Text>(),
                    Name = background.transform.GetChild(nameIndex).GetComponent<TMP_Text>(),
                    Icon = background.transform.GetChild(iconIndex).GetComponent<Image>()
                };

                IBuildTool tool = _controller.GetTool(i);
                slot.Key.text = (i + 1).ToString();
                slot.Name.text = tool != null ? tool.DisplayName : "";
                Sprite icon = i < _icons.Length ? _icons[i] : null;
                slot.Icon.sprite = icon;
                slot.Icon.enabled = icon != null;
                _slots.Add(slot);
            }
        }

        private void Refresh()
        {
            _slotTemplate.transform.parent.gameObject.SetActive(_controller.IsBuildMode);

            for (int i = 0; i < _slots.Count; i++)
            {
                Slot slot = _slots[i];
                bool isEmpty = _controller.GetTool(i) == null;
                bool isActive = i == _controller.ActiveSlot;

                Color background = isActive ? _activeColor : _slotColor;
                Color text = _textColor;
                if (isEmpty)
                {
                    background.a *= _emptyAlpha;
                    text.a *= _emptyAlpha;
                }

                slot.Background.color = background;
                slot.Key.color = text;
                slot.Name.color = text;
                slot.Background.transform.localScale = Vector3.one * (isActive ? _activeScale : 1f);
            }
        }
    }
}
