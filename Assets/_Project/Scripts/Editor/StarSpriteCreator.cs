using System.IO;
using UnityEditor;
using UnityEngine;

namespace HouseBuilder.EditorTools
{
    /// <summary>Draws the white star used for the results of commissions; the UI gives it a color.</summary>
    public static class StarSpriteCreator
    {
        private const string Folder = "Assets/_Project/Art/UI";
        private const string SpritePath = Folder + "/star.png";
        private const int Size = 128;
        private const int Samples = 4;
        private const int Points = 5;
        private const float OuterRadius = 0.47f;
        private const float InnerRadius = 0.25f;

        public static Sprite GetOrCreate()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
            if (sprite != null)
            {
                return sprite;
            }

            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art", "UI");
            }

            File.WriteAllBytes(SpritePath, Draw());
            AssetDatabase.ImportAsset(SpritePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        }

        private static byte[] Draw()
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    // Several samples per pixel give smooth edges.
                    int inside = 0;
                    for (int i = 0; i < Samples * Samples; i++)
                    {
                        var point = new Vector2(x + (i % Samples + 0.5f) / Samples, y + (i / Samples + 0.5f) / Samples);
                        inside += IsInStar(point / Size - Vector2.one * 0.5f) ? 1 : 0;
                    }

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, (float)inside / (Samples * Samples)));
                }
            }

            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);
            return png;
        }

        // Folds the point into half of one arm, where the outline is a single line from tip to notch.
        private static bool IsInStar(Vector2 point)
        {
            float halfArm = Mathf.PI / Points;
            float angle = Mathf.Repeat(Mathf.Atan2(point.x, point.y), 2f * halfArm);
            angle = Mathf.Min(angle, 2f * halfArm - angle);

            Vector2 folded = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * point.magnitude;
            var tip = new Vector2(OuterRadius, 0f);
            Vector2 notch = new Vector2(Mathf.Cos(halfArm), Mathf.Sin(halfArm)) * InnerRadius;
            Vector2 edge = notch - tip;
            Vector2 toPoint = folded - tip;
            return edge.x * toPoint.y - edge.y * toPoint.x >= 0f;
        }
    }
}
