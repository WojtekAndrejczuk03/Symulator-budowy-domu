using System.IO;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>
    /// Seamless texture of soft lighter and darker patches that multiplies the color of the ground and of
    /// the grass, so the meadow is not one flat color. Generated once; delete the file to generate it again.
    /// </summary>
    public static class GroundPatchesTexture
    {
        /// <summary>Area covered by one copy of the texture, in meters.</summary>
        public const float Size = 26f;

        private const string Folder = "Assets/_Project/Art/Textures";
        private const string Path = Folder + "/ground_patches.png";
        private const int Resolution = 256;
        private const int Seed = 21;

        // Patches per side of the texture; every next layer is weaker.
        private static readonly int[] Layers = { 4, 9, 20 };
        private const float LayerWeight = 0.5f;

        // Tints of the darkest and the lightest patches.
        private static readonly Color DarkPatch = new Color(0.72f, 0.86f, 0.78f);
        private static readonly Color LightPatch = new Color(1f, 1f, 0.9f);

        public static Texture2D GetOrCreate()
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
            if (texture != null)
            {
                return texture;
            }

            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art", "Textures");
            }

            var generated = new Texture2D(Resolution, Resolution, TextureFormat.RGB24, false);
            generated.SetPixels(CreatePixels());
            File.WriteAllBytes(Path, generated.EncodeToPNG());
            Object.DestroyImmediate(generated);
            AssetDatabase.ImportAsset(Path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        }

        private static Color[] CreatePixels()
        {
            var values = new float[Resolution * Resolution];
            var random = new System.Random(Seed);
            float weight = 1f;
            foreach (int cells in Layers)
            {
                AddLayer(values, random, cells, weight);
                weight *= LayerWeight;
            }

            float min = Mathf.Min(values);
            float max = Mathf.Max(values);
            var pixels = new Color[values.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.Lerp(DarkPatch, LightPatch, Mathf.InverseLerp(min, max, values[i]));
            }

            return pixels;
        }

        // Random values on a grid that wraps around, blended smoothly in between.
        private static void AddLayer(float[] values, System.Random random, int cells, float weight)
        {
            var grid = new float[cells, cells];
            for (int x = 0; x < cells; x++)
            {
                for (int y = 0; y < cells; y++)
                {
                    grid[x, y] = (float)random.NextDouble();
                }
            }

            for (int i = 0; i < values.Length; i++)
            {
                float x = (float)(i % Resolution) / Resolution * cells;
                float y = (float)(i / Resolution) / Resolution * cells;
                int x0 = (int)x, y0 = (int)y;
                int x1 = (x0 + 1) % cells, y1 = (y0 + 1) % cells;
                float bottom = Mathf.SmoothStep(grid[x0, y0], grid[x1, y0], x - x0);
                float top = Mathf.SmoothStep(grid[x0, y1], grid[x1, y1], x - x0);
                values[i] += weight * Mathf.SmoothStep(bottom, top, y - y0);
            }
        }
    }
}
