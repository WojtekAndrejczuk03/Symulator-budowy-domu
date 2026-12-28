using HouseBuilder.Building;
using HouseBuilder.Model;
using HouseBuilder.Save;
using HouseBuilder.UI;
using HouseBuilder.View;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>Screens of the commissions: the list in the main menu, the goals and the result.</summary>
    public static class CommissionUiBuilder
    {
        private const float HudMargin = 24f;
        private const float HudWidth = 470f;
        private const float Padding = 20f;
        private const float PanelAlpha = 0.88f;
        private const float ListVeilAlpha = 0.6f;
        private const float UnlitStarAlpha = 0.2f;
        private static readonly Vector2 ListButtonSize = new Vector2(980f, 92f);

        public static CommissionList CreateList(Transform canvas)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Color veil = palette.FrameWhite;
            veil.a = ListVeilAlpha; // calms down the title picture behind the list
            GameObject root = MenuUiFactory.CreateScreen(canvas, "CommissionList", veil);
            Transform column = MenuUiFactory.CreateColumn(root.transform);
            MenuUiFactory.CreateText(column, "Zlecenia", 64f, palette.UiText, new Vector2(900f, 100f));

            var list = root.AddComponent<CommissionList>();
            var serialized = new SerializedObject(list);
            SerializedProperty buttons = serialized.FindProperty("_buttons");
            SerializedProperty stars = serialized.FindProperty("_stars");
            buttons.arraySize = stars.arraySize = CommissionCatalog.All.Count;
            for (int i = 0; i < CommissionCatalog.All.Count; i++)
            {
                Button button = MenuUiFactory.CreateButton(column, $"Zlecenie {i + 1}");
                button.GetComponent<RectTransform>().sizeDelta = ListButtonSize;

                StarsView starsView = CreateStars(button.transform, 48f);
                Place(starsView.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(-Padding, 0f));

                var label = button.GetComponentInChildren<TextMeshProUGUI>();
                label.alignment = TextAlignmentOptions.Left;
                label.fontSize = 28f;
                Stretch(label.rectTransform, Padding, 200f);

                buttons.GetArrayElementAtIndex(i).objectReferenceValue = button;
                stars.GetArrayElementAtIndex(i).objectReferenceValue = starsView;
            }

            serialized.FindProperty("_back").objectReferenceValue = MenuUiFactory.CreateButton(column, "Wróć");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return list;
        }

        /// <summary>Goals in the upper right corner of the building scene.</summary>
        public static void CreateHud(Transform hud, BuildToolController controller, CommissionResult result)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            var panel = new GameObject("Commission", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            panel.transform.SetParent(hud, false);
            panel.transform.SetAsFirstSibling(); // under the pause menu and the messages
            var rect = panel.GetComponent<RectTransform>();
            Place(rect, Vector2.one, new Vector2(-HudMargin, -HudMargin));
            rect.sizeDelta = new Vector2(HudWidth, 0f);

            Color background = palette.FrameWhite;
            background.a = PanelAlpha;
            var image = panel.GetComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = background;
            image.raycastTarget = false;

            var layout = panel.GetComponent<VerticalLayoutGroup>();
            int padding = (int)Padding;
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.spacing = 10f;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            panel.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            TextMeshProUGUI title = CreateHudText(panel.transform, 30f, FontStyles.Bold);
            TextMeshProUGUI goals = CreateHudText(panel.transform, 22f, FontStyles.Normal);
            StarsView stars = CreateStars(panel.transform, 40f);
            TextMeshProUGUI hint = CreateHudText(panel.transform, 22f, FontStyles.Normal);

            var view = hud.gameObject.AddComponent<CommissionHud>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_controller").objectReferenceValue = controller;
            serialized.FindProperty("_result").objectReferenceValue = result;
            serialized.FindProperty("_panel").objectReferenceValue = panel;
            serialized.FindProperty("_title").objectReferenceValue = title;
            serialized.FindProperty("_goals").objectReferenceValue = goals;
            serialized.FindProperty("_hint").objectReferenceValue = hint;
            serialized.FindProperty("_stars").objectReferenceValue = stars;
            serialized.FindProperty("_metColor").colorValue = palette.GrassDark;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static CommissionResult CreateResult(Transform hud, GamePause pause, SaveController save)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            Color dim = palette.UiText;
            dim.a = 0.6f;
            GameObject screen = MenuUiFactory.CreateScreen(hud, "CommissionResult", dim);
            Transform column = MenuUiFactory.CreateColumn(screen.transform);
            MenuUiFactory.CreateText(column, "Zlecenie wykonane!", 60f, palette.FrameWhite, new Vector2(1000f, 100f));
            StarsView stars = CreateStars(column, 120f);
            TextMeshProUGUI message = MenuUiFactory.CreateText(column, "", 32f, palette.FrameWhite,
                new Vector2(1000f, 100f));

            var result = hud.gameObject.AddComponent<CommissionResult>();
            var serialized = new SerializedObject(result);
            serialized.FindProperty("_pause").objectReferenceValue = pause;
            serialized.FindProperty("_save").objectReferenceValue = save;
            serialized.FindProperty("_panel").objectReferenceValue = screen;
            serialized.FindProperty("_message").objectReferenceValue = message;
            serialized.FindProperty("_stars").objectReferenceValue = stars;
            serialized.FindProperty("_next").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Następne zlecenie");
            serialized.FindProperty("_keepBuilding").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Buduj dalej");
            serialized.FindProperty("_mainMenu").objectReferenceValue =
                MenuUiFactory.CreateButton(column, "Do menu głównego");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            screen.SetActive(false);
            return result;
        }

        private static StarsView CreateStars(Transform parent, float size)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            var row = new GameObject("Stars", typeof(RectTransform), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            var rowSize = new Vector2(size * Commission.MaxStars, size);
            row.GetComponent<RectTransform>().sizeDelta = rowSize;
            var element = row.GetComponent<LayoutElement>();
            element.preferredWidth = rowSize.x;
            element.preferredHeight = rowSize.y;

            Color unlit = palette.UiText;
            unlit.a = UnlitStarAlpha;
            var view = row.AddComponent<StarsView>();
            var serialized = new SerializedObject(view);
            serialized.FindProperty("_lit").colorValue = palette.AccentYellow;
            serialized.FindProperty("_unlit").colorValue = unlit;
            SerializedProperty stars = serialized.FindProperty("_stars");
            stars.arraySize = Commission.MaxStars;
            for (int i = 0; i < Commission.MaxStars; i++)
            {
                var star = new GameObject($"Star{i + 1}", typeof(RectTransform), typeof(Image));
                star.transform.SetParent(row.transform, false);
                var rect = star.GetComponent<RectTransform>();
                Place(rect, new Vector2(0f, 0.5f), new Vector2(i * size, 0f));
                rect.sizeDelta = Vector2.one * size;
                var image = star.GetComponent<Image>();
                image.sprite = StarSpriteCreator.GetOrCreate();
                image.color = unlit;
                image.raycastTarget = false;
                stars.GetArrayElementAtIndex(i).objectReferenceValue = image;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        private static TextMeshProUGUI CreateHudText(Transform parent, float fontSize, FontStyles style)
        {
            ArtPalette palette = ArtPaletteCreator.GetOrCreate();
            TextMeshProUGUI text = MenuUiFactory.CreateText(parent, "", fontSize, palette.UiText,
                new Vector2(HudWidth - 2f * Padding, 0f));
            text.alignment = TextAlignmentOptions.TopLeft;
            text.fontStyle = style;
            return text;
        }

        // Anchors a corner or side of the element to the same place of its parent.
        private static void Place(RectTransform rect, Vector2 anchor, Vector2 offset)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = offset;
        }

        private static void Stretch(RectTransform rect, float left, float right)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, 0f);
            rect.offsetMax = new Vector2(-right, 0f);
        }
    }
}
