using System.Collections.Generic;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Named colors of the art style. The single source of colors for materials, sky and lighting.
    /// Values and their purpose are documented in docs/ART.md.
    /// </summary>
    public class ArtPalette : ScriptableObject
    {
        [Header("Walls")]
        [SerializeField] private Color _wallCream = new Color32(0xF4, 0xE9, 0xD8, 0xFF);
        [SerializeField] private Color _wallPeach = new Color32(0xF7, 0xC9, 0xA9, 0xFF);
        [SerializeField] private Color _wallBrick = new Color32(0xD9, 0x8A, 0x6C, 0xFF);

        [Header("Roofs")]
        [SerializeField] private Color _roofTeal = new Color32(0x4F, 0xB3, 0xBF, 0xFF);
        [SerializeField] private Color _roofRaspberry = new Color32(0xD9, 0x6C, 0x75, 0xFF);

        [Header("Details")]
        [SerializeField] private Color _woodHoney = new Color32(0xC9, 0x8B, 0x4E, 0xFF);
        [SerializeField] private Color _frameWhite = new Color32(0xFF, 0xF8, 0xF0, 0xFF);
        [SerializeField] private Color _glass = new Color32(0xFF, 0xA8, 0x45, 0xFF);
        [SerializeField] private Color _flowerPink = new Color32(0xF5, 0x8F, 0xA0, 0xFF);

        [Header("Ground")]
        [SerializeField] private Color _grassLight = new Color32(0x84, 0xC8, 0x62, 0xFF);
        [SerializeField] private Color _grassDark = new Color32(0x4C, 0x9A, 0x4C, 0xFF);
        [SerializeField] private Color _path = new Color32(0xD8, 0xCF, 0xC4, 0xFF);
        [SerializeField] private Color _soil = new Color32(0xB5, 0x8A, 0x63, 0xFF);
        [SerializeField] private Color _accentYellow = new Color32(0xFF, 0xD1, 0x66, 0xFF);

        [Header("Sky and ambient")]
        [SerializeField] private Color _skyTop = new Color32(0xB9, 0xA9, 0xDC, 0xFF);
        [SerializeField] private Color _skyMiddle = new Color32(0xFF, 0xC0, 0xB4, 0xFF);
        [SerializeField] private Color _skyHorizon = new Color32(0xFF, 0xBE, 0x92, 0xFF);
        [SerializeField] private Color _ground = new Color32(0x8F, 0xBF, 0x7A, 0xFF);
        [SerializeField] private Color _sun = new Color32(0xFF, 0xD8, 0xB0, 0xFF);
        [SerializeField] private Color _sunDisc = new Color32(0xFF, 0xC8, 0x50, 0xFF);

        [Header("UI")]
        [SerializeField] private Color _uiText = new Color32(0x5B, 0x46, 0x36, 0xFF);
        [SerializeField] private Color _woodText = new Color32(0x3A, 0x22, 0x12, 0xFF);

        public Color WallCream => _wallCream;
        public Color WallPeach => _wallPeach;
        public Color WallBrick => _wallBrick;
        public Color RoofTeal => _roofTeal;
        public Color RoofRaspberry => _roofRaspberry;
        public Color WoodHoney => _woodHoney;
        public Color FrameWhite => _frameWhite;
        public Color Glass => _glass;
        public Color FlowerPink => _flowerPink;
        public Color GrassLight => _grassLight;
        public Color GrassDark => _grassDark;
        public Color Path => _path;
        public Color Soil => _soil;
        public Color AccentYellow => _accentYellow;
        public Color SkyTop => _skyTop;
        public Color SkyMiddle => _skyMiddle;
        public Color SkyHorizon => _skyHorizon;
        public Color Ground => _ground;
        public Color Sun => _sun;
        public Color SunDisc => _sunDisc;
        public Color UiText => _uiText;
        public Color WoodText => _woodText;

        /// <summary>
        /// Colors used on surfaces, each of which gets its own material. Sky and light colors are left out.
        /// </summary>
        public IReadOnlyList<(string Name, Color Color)> SurfaceColors => new[]
        {
            (nameof(WallCream), _wallCream),
            (nameof(WallPeach), _wallPeach),
            (nameof(WallBrick), _wallBrick),
            (nameof(RoofTeal), _roofTeal),
            (nameof(RoofRaspberry), _roofRaspberry),
            (nameof(WoodHoney), _woodHoney),
            (nameof(FrameWhite), _frameWhite),
            (nameof(Glass), _glass),
            (nameof(FlowerPink), _flowerPink),
            (nameof(GrassLight), _grassLight),
            (nameof(GrassDark), _grassDark),
            (nameof(Path), _path),
            (nameof(Soil), _soil),
            (nameof(AccentYellow), _accentYellow),
        };
    }
}
