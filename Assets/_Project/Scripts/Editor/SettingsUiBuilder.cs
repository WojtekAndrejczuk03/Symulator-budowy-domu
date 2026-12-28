using HouseBuilder.UI;
using HouseBuilder.View;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>The settings screen: options on the left, the list of keys on the right.</summary>
    public static class SettingsUiBuilder
    {
        private static readonly Vector2 PanelSize = new Vector2(1640f, 940f);
        private static readonly Vector2 SliderSize = new Vector2(420f, 28f);
        private const float OptionsX = 130f;
        private const float OptionsWidth = 560f;
        private const float KeysX = 800f;
        private const float KeysWidth = 270f;
        private const float ActionsWidth = 460f;
        private const float ContentTop = -210f;
        private const float FontSize = 26f;
        private const float KeysLineSpacing = 18f;

        private static readonly (string Keys, string Action)[] Controls =
        {
            ("W A S D", "chodzenie"),
            ("Mysz", "rozglądanie się"),
            ("Spacja / Shift", "skok / bieg"),
            ("B", "spacer lub budowa"),
            ("1–9, kółko myszy", "wybór narzędzia"),
            ("Lewy przycisk", "postaw"),
            ("Prawy przycisk", "anuluj"),
            ("Q / E", "zmiana rodzaju lub koloru"),
            ("R", "obrót, zakres malowania"),
            ("E", "otwórz drzwi lub furtkę"),
            ("PgUp / PgDn", "piętro / parter"),
            ("Ctrl+Z / Ctrl+Y", "cofnij / ponów"),
            ("F5 / F9", "zapisz / wczytaj"),
            ("Enter", "oddaj dom w zleceniu"),
            ("Esc", "pauza")
        };

        public static SettingsScreen Create(Transform parent)
        {
            RectTransform root = MenuUiFactory.CreateGroup(parent, "Settings");
            RectTransform panel = WoodUi.CreatePanel(root, PanelSize);
            Text(panel, "Ustawienia", 56f, new Vector2(OptionsX, -80f), PanelSize.x - 2f * OptionsX, FontStyles.Bold)
                .alignment = TextAlignmentOptions.Top;

            var screen = root.gameObject.AddComponent<SettingsScreen>();
            var serialized = new SerializedObject(screen);
            Header(panel, "Gra", OptionsX, OptionsWidth);
            Option(panel, serialized, "Czułość myszy", "_sensitivity", ContentTop - 70f);
            Option(panel, serialized, "Pole widzenia", "_fieldOfView", ContentTop - 180f);
            serialized.FindProperty("_fullScreen").objectReferenceValue = Button(panel, "Pełny ekran", ContentTop - 310f);
            serialized.FindProperty("_defaults").objectReferenceValue =
                Button(panel, "Przywróć domyślne", ContentTop - 400f);
            serialized.FindProperty("_back").objectReferenceValue = Button(panel, "Wróć", ContentTop - 530f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Header(panel, "Sterowanie", KeysX, KeysWidth + ActionsWidth);
            string keys = "", actions = "";
            foreach ((string key, string action) in Controls)
            {
                keys += key + "\n";
                actions += action + "\n";
            }

            Text(panel, keys, FontSize, new Vector2(KeysX, ContentTop - 70f), KeysWidth, FontStyles.Bold)
                .lineSpacing = KeysLineSpacing;
            Text(panel, actions, FontSize, new Vector2(KeysX + KeysWidth, ContentTop - 70f), ActionsWidth,
                FontStyles.Normal).lineSpacing = KeysLineSpacing;

            root.gameObject.SetActive(false);
            return screen;
        }

        private static void Header(Transform panel, string text, float x, float width) =>
            Text(panel, text, 36f, new Vector2(x, ContentTop), width, FontStyles.Bold);

        // Name and value above a slider. Fields of the screen: the slider and "<name>Value".
        private static void Option(Transform panel, SerializedObject screen, string label, string field, float top)
        {
            Text(panel, label, FontSize, new Vector2(OptionsX, top), OptionsWidth, FontStyles.Normal);
            TextMeshProUGUI value = Text(panel, "", FontSize, new Vector2(OptionsX + SliderSize.x + 30f, top + -46f), 110f,
                FontStyles.Bold);
            Slider slider = CreateSlider(panel);
            MenuUiFactory.Anchor(slider.transform, new Vector2(0f, 1f), new Vector2(OptionsX, top - 48f));
            screen.FindProperty(field).objectReferenceValue = slider;
            screen.FindProperty(field + "Value").objectReferenceValue = value;
        }

        private static Button Button(Transform panel, string text, float top)
        {
            Button button = MenuUiFactory.CreateButton(panel, text);
            MenuUiFactory.Anchor(button.transform, new Vector2(0f, 1f), new Vector2(OptionsX, top));
            var rect = (RectTransform)button.transform;
            Vector2 topLeft = rect.anchoredPosition;
            rect.pivot = Vector2.one / 2f; // grows from its middle under the mouse
            rect.anchoredPosition = topLeft + new Vector2(rect.sizeDelta.x, -rect.sizeDelta.y) / 2f;
            return button;
        }

        private static TextMeshProUGUI Text(Transform panel, string text, float fontSize, Vector2 position, float width,
            FontStyles style)
        {
            Color color = ArtPaletteCreator.GetOrCreate().WoodText;
            TextMeshProUGUI label = MenuUiFactory.CreateText(panel, text, fontSize, color, new Vector2(width, 60f));
            label.alignment = TextAlignmentOptions.TopLeft;
            label.fontStyle = style;
            MenuUiFactory.Anchor(label.transform, new Vector2(0f, 1f), position);
            return label;
        }

        private static Slider CreateSlider(Transform parent)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Sprite bar = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

            var root = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            ((RectTransform)root.transform).sizeDelta = SliderSize;

            Image back = Part(root.transform, "Background", bar, palette.UiText);
            back.type = Image.Type.Sliced;
            RectTransform fillArea = MenuUiFactory.CreateGroup(root.transform, "FillArea");
            Image fill = Part(fillArea, "Fill", bar, palette.AccentYellow);
            fill.type = Image.Type.Sliced;
            RectTransform handleArea = MenuUiFactory.CreateGroup(root.transform, "HandleArea");
            handleArea.offsetMin = new Vector2(SliderSize.y / 2f, 0f);
            handleArea.offsetMax = new Vector2(-SliderSize.y / 2f, 0f);
            Image handle = Part(handleArea, "Handle", knob, palette.FrameWhite);
            handle.rectTransform.sizeDelta = new Vector2(SliderSize.y * 1.8f, SliderSize.y * 0.8f);

            var slider = root.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            return slider;
        }

        private static Image Part(Transform parent, string name, Sprite sprite, Color color)
        {
            var part = new GameObject(name, typeof(RectTransform), typeof(Image));
            part.transform.SetParent(parent, false);
            var rect = part.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = part.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            return image;
        }
    }
}
