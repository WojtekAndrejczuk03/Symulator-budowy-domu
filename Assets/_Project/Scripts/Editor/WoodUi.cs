using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Wooden look of buttons, panels and tool slots. The pictures are sliced, so their carved ends and
    /// corners keep their shape in every size. Without the picture files the plain Unity frame is used.
    /// </summary>
    public static class WoodUi
    {
        // Parts of the pictures that must not be stretched, in pixels: left, bottom, right, top.
        private static readonly Vector4 ButtonBorder = new Vector4(150f, 0f, 150f, 0f);
        private static readonly Vector4 PanelBorder = new Vector4(110f, 110f, 110f, 110f);
        private static readonly Vector4 SlotBorder = new Vector4(52f, 52f, 52f, 52f);

        private const float PanelScale = 1.5f;
        private const float SlotScale = 2.2f;

        /// <summary>A plank; <paramref name="height"/> is the height the button is shown with.</summary>
        public static void MakeButton(Image image, float height)
        {
            Sprite sprite = AiSpriteLoader.Load("ui_button", ButtonBorder);
            Apply(image, sprite, sprite != null ? sprite.rect.height / height : 1f);
        }

        public static void MakePanel(Image image) =>
            Apply(image, AiSpriteLoader.Load("ui_panel", PanelBorder), PanelScale);

        public static void MakeSlot(Image image) =>
            Apply(image, AiSpriteLoader.Load("ui_slot", SlotBorder), SlotScale);

        /// <summary>A framed notice board in the middle of the parent.</summary>
        public static RectTransform CreatePanel(Transform parent, Vector2 size)
        {
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            MakePanel(panel.GetComponent<Image>());
            var rect = panel.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            return rect;
        }

        private static void Apply(Image image, Sprite sprite, float scale)
        {
            image.sprite = sprite != null
                ? sprite
                : AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = sprite != null ? scale : 1f;
        }
    }
}
