using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TamagoStitch
{
    public static class UiShapeFactory
    {
        private static readonly Dictionary<string, Sprite> RoundedSprites = new();
        private static readonly Dictionary<string, Sprite> BackdropSprites = new();
        private static Sprite _circleSprite;

        public static void ApplyRounded(Image image, int radius = 10)
        {
            if (image == null) return;
            image.sprite = GetRoundedSprite(radius);
            image.type = Image.Type.Sliced;
        }

        public static void ApplyBackdrop(Image image, Color top, Color middle, Color bottom, Color accent)
        {
            if (image == null) return;
            image.sprite = GetBackdropSprite(top, middle, bottom, accent);
            image.type = Image.Type.Simple;
            image.color = Color.white;
        }

        public static Sprite GetCircleSprite()
        {
            if (_circleSprite != null) return _circleSprite;

            const int size = 64;
            Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
            Vector2 center = new(size * 0.5f, size * 0.5f);
            float radius = size * 0.5f - 1f;

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                texture.SetPixel(x, y, distance <= radius ? Color.white : Color.clear);
            }

            texture.Apply();
            texture.name = "Generated_UI_Circle";
            _circleSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            _circleSprite.name = "Generated_UI_Circle";
            return _circleSprite;
        }

        public static Shadow AddShadow(GameObject target, Color color, Vector2 distance)
        {
            if (target == null) return null;
            Shadow shadow = target.GetComponent<Shadow>() ?? target.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
            shadow.useGraphicAlpha = true;
            return shadow;
        }

        public static Outline AddOutline(GameObject target, Color color, Vector2 distance)
        {
            if (target == null) return null;
            Outline outline = target.GetComponent<Outline>() ?? target.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
            outline.useGraphicAlpha = true;
            return outline;
        }

        private static Sprite GetRoundedSprite(int radius)
        {
            const int size = 64;
            radius = Mathf.Clamp(radius, 1, size / 2);
            string key = $"{size}:{radius}";
            if (RoundedSprites.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D texture = new(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                bool inside = IsInsideRoundedRect(x, y, size, radius);
                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }

            texture.Apply();
            texture.name = $"Generated_UI_Rounded_{radius}";

            Vector4 border = Vector4.one * radius;
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                border);
            sprite.name = texture.name;
            RoundedSprites[key] = sprite;
            return sprite;
        }

        private static Sprite GetBackdropSprite(Color top, Color middle, Color bottom, Color accent)
        {
            const int width = 96;
            const int height = 160;
            string key = $"{ColorUtility.ToHtmlStringRGBA(top)}:{ColorUtility.ToHtmlStringRGBA(middle)}:{ColorUtility.ToHtmlStringRGBA(bottom)}:{ColorUtility.ToHtmlStringRGBA(accent)}";
            if (BackdropSprites.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float t = y / (float)(height - 1);
                Color baseColor = t < 0.52f
                    ? Color.Lerp(bottom, middle, t / 0.52f)
                    : Color.Lerp(middle, top, (t - 0.52f) / 0.48f);

                float stripe = Mathf.PingPong((x * 0.065f) + (y * 0.035f), 1f);
                if (stripe < 0.075f)
                    baseColor = Color.Lerp(baseColor, accent, 0.14f);

                float stitch = ((x * 13 + y * 7) % 53) / 52f;
                if (stitch > 0.92f)
                    baseColor = Color.Lerp(baseColor, Color.white, 0.045f);

                texture.SetPixel(x, y, baseColor);
            }

            texture.Apply();
            texture.name = "Generated_UI_Backdrop";
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = texture.name;
            BackdropSprites[key] = sprite;
            return sprite;
        }

        private static bool IsInsideRoundedRect(int x, int y, int size, int radius)
        {
            float px = x + 0.5f;
            float py = y + 0.5f;

            float left = radius;
            float right = size - radius;
            float bottom = radius;
            float top = size - radius;

            if (px >= left && px <= right) return true;
            if (py >= bottom && py <= top) return true;

            Vector2 center = new(px < left ? left : right, py < bottom ? bottom : top);
            return Vector2.Distance(new Vector2(px, py), center) <= radius;
        }
    }
}
