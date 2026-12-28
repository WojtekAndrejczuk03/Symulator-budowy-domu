using HouseBuilder.UI;
using HouseBuilder.View;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>Menu elements in the colors of the palette, shared by the main menu and the pause menu.</summary>
    public static class MenuUiFactory
    {
        private const float ButtonFontSize = 30f;
        private const float Spacing = 16f;
        private const float DisabledAlpha = 0.25f;
        private const float NormalBrightness = 0.88f;
        private static readonly Vector2 ButtonSize = new Vector2(560f, 72f);
        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

        /// <summary>Screen-space canvas that scales with the resolution and receives clicks.</summary>
        public static GameObject CreateCanvas(string name)
        {
            var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            return canvasObject;
        }

        public static void CreateEventSystem()
        {
            _ = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        /// <summary>Full-screen background tinting everything behind it.</summary>
        public static GameObject CreateScreen(Transform parent, string name, Color color)
        {
            var screen = new GameObject(name, typeof(RectTransform), typeof(Image));
            screen.transform.SetParent(parent, false);
            var rect = screen.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            screen.GetComponent<Image>().color = color;
            return screen;
        }

        /// <summary>Full-screen group without a background.</summary>
        public static RectTransform CreateGroup(Transform parent, string name)
        {
            var group = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            group.SetParent(parent, false);
            group.anchorMin = Vector2.zero;
            group.anchorMax = Vector2.one;
            group.offsetMin = group.offsetMax = Vector2.zero;
            return group;
        }

        /// <summary>Picture covering the whole screen; what does not fit is cut off, never stretched.</summary>
        public static void CreateBackground(Transform parent, Sprite picture)
        {
            var background = new GameObject("Background", typeof(RectTransform), typeof(Image),
                typeof(AspectRatioFitter));
            background.transform.SetParent(parent, false);
            var image = background.GetComponent<Image>();
            image.sprite = picture;
            image.raycastTarget = false;

            var fitter = background.GetComponent<AspectRatioFitter>();
            // Mode first: without a mode the editor overwrites the ratio with that of the current rectangle.
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = picture.rect.width / picture.rect.height;
        }

        /// <summary>Attaches an element to a point of its parent, given as 0–1 of the parent size.</summary>
        public static void Anchor(Transform element, Vector2 anchor, Vector2 position)
        {
            var rect = (RectTransform)element;
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
        }

        /// <summary>Column in the middle of the parent, as tall as its contents.</summary>
        public static Transform CreateColumn(Transform parent)
        {
            var column = new GameObject("Column", typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            column.transform.SetParent(parent, false);

            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.spacing = Spacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            var fitter = column.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return column.transform;
        }

        public static TextMeshProUGUI CreateText(Transform parent, string text, float fontSize, Color color,
            Vector2 size)
        {
            var labelObject = new GameObject("Text", typeof(RectTransform));
            labelObject.transform.SetParent(parent, false);
            labelObject.GetComponent<RectTransform>().sizeDelta = size;

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.raycastTarget = false;
            return label;
        }

        public static Button CreateButton(Transform parent, string text)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            var buttonObject = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            buttonObject.GetComponent<RectTransform>().sizeDelta = ButtonSize;

            var image = buttonObject.GetComponent<Image>();
            WoodUi.MakeButton(image, ButtonSize.y);

            // Multiplied by the picture: the plank lights up under the mouse.
            Color normal = Color.white * NormalBrightness;
            normal.a = 1f;
            Color disabled = normal;
            disabled.a = DisabledAlpha;
            var button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = colors.selectedColor = normal;
            colors.highlightedColor = Color.white;
            colors.pressedColor = palette.WoodHoney;
            colors.disabledColor = disabled;
            button.colors = colors;
            buttonObject.AddComponent<HoverScale>();

            // Only the mouse is used; without this a clicked button would react to Space later.
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            TextMeshProUGUI label = CreateText(buttonObject.transform, text, ButtonFontSize, palette.WoodText, ButtonSize);
            label.name = "Label";
            label.fontStyle = FontStyles.Bold;
            return button;
        }
    }
}
