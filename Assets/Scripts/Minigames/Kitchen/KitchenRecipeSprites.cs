using System.Collections.Generic;
using UnityEngine;

namespace TamagoStitch
{
    public static class KitchenRecipeSprites
    {
        private static readonly Dictionary<RecipeType, Sprite> Cache = new();

        /// <summary>Loaded from Resources/Kitchen/Recettes_02 (sliced sprite names match CakeSpriteName).</summary>
        private static Dictionary<string, Sprite> _artSpritesByName;

        private static readonly Dictionary<string, RecipeType> CakeNames = new()
        {
            { "Cookie", RecipeType.Cookies },
            { "Brownie", RecipeType.Brownie },
            { "GateauxChocolat", RecipeType.GateauChocolat },
            { "G\u00e2teauxFraises", RecipeType.GateauFraises },
            { "3Couleurs", RecipeType.Macarons },
            { "TarteFruitsRouges", RecipeType.TarteFruitsRouges },
            { "Donut", RecipeType.DonutMiel },
            { "EclaireChocolat", RecipeType.EclairChocolat },
            { "TarteCitron", RecipeType.TarteCitron },
            { "QuicheFromage", RecipeType.QuicheFromage },
            { "TarteTomate", RecipeType.TarteTomate },
            { "SoupeLegumes", RecipeType.SoupeLegumes },
        };

        public static Sprite GetByCakeSpriteName(string cakeSpriteName)
        {
            if (string.IsNullOrEmpty(cakeSpriteName)) return null;
            return CakeNames.TryGetValue(cakeSpriteName, out RecipeType recipeType)
                ? Get(recipeType)
                : null;
        }

        public static Sprite Get(RecipeType recipeType)
        {
            if (recipeType == RecipeType.BadDish) return null;
            if (Cache.TryGetValue(recipeType, out Sprite sprite)) return sprite;

            if (TryGetArtSprite(recipeType, out sprite))
            {
                Cache[recipeType] = sprite;
                return sprite;
            }

            sprite = CreateRecipeSprite(recipeType);
            Cache[recipeType] = sprite;
            return sprite;
        }

        private static bool TryGetArtSprite(RecipeType recipeType, out Sprite sprite)
        {
            sprite = null;
            string sliceName = recipeType switch
            {
                RecipeType.QuicheFromage => "QuicheFromage",
                RecipeType.TarteTomate => "TarteTomate",
                RecipeType.SoupeLegumes => "SoupeLegumes",
                _ => null
            };
            if (sliceName == null) return false;

            EnsureArtSheetLoaded();
            return _artSpritesByName != null && _artSpritesByName.TryGetValue(sliceName, out sprite) && sprite != null;
        }

        private static void EnsureArtSheetLoaded()
        {
            if (_artSpritesByName != null) return;

            _artSpritesByName = new Dictionary<string, Sprite>();
            var loaded = Resources.LoadAll<Sprite>("Kitchen/Recettes_02");
            for (int i = 0; i < loaded.Length; i++)
            {
                var s = loaded[i];
                if (s == null || string.IsNullOrEmpty(s.name)) continue;
                if (!_artSpritesByName.ContainsKey(s.name))
                    _artSpritesByName[s.name] = s;
            }
        }

        private static Sprite CreateRecipeSprite(RecipeType recipeType)
        {
            const int size = 96;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                name = $"Recipe_{recipeType}"
            };

            var px = new Color32[size * size];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);

            switch (recipeType)
            {
                case RecipeType.QuicheFromage:
                    DrawQuiche(px, size, size);
                    break;
                case RecipeType.TarteTomate:
                    DrawTomatoTart(px, size, size);
                    break;
                case RecipeType.SoupeLegumes:
                    DrawSoup(px, size, size);
                    break;
                case RecipeType.DonutMiel:
                    DrawDonut(px, size, size);
                    break;
                case RecipeType.Macarons:
                    DrawMacarons(px, size, size);
                    break;
                default:
                    DrawCake(px, size, size, recipeType);
                    break;
            }

            tex.SetPixels32(px);
            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = tex.name;
            return sprite;
        }

        private static void DrawCake(Color32[] px, int w, int h, RecipeType recipeType)
        {
            Color32 main = recipeType switch
            {
                RecipeType.Cookies => new Color32(194, 130, 70, 255),
                RecipeType.Brownie => new Color32(95, 50, 30, 255),
                RecipeType.GateauFraises => new Color32(255, 120, 150, 255),
                RecipeType.TarteFruitsRouges => new Color32(210, 50, 85, 255),
                RecipeType.EclairChocolat => new Color32(120, 70, 35, 255),
                RecipeType.GateauChocolat => new Color32(85, 45, 25, 255),
                RecipeType.TarteCitron => new Color32(245, 220, 75, 255),
                _ => new Color32(235, 170, 95, 255)
            };

            Color32 accent = recipeType switch
            {
                RecipeType.GateauFraises or RecipeType.TarteFruitsRouges => new Color32(255, 230, 235, 255),
                RecipeType.TarteCitron => new Color32(255, 245, 150, 255),
                _ => new Color32(255, 238, 212, 255)
            };

            FillEllipse(px, w, h, 48, 68, 34, 12, new Color32(235, 235, 242, 255));
            FillRect(px, w, h, 25, 38, 46, 25, main);
            FillEllipse(px, w, h, 48, 38, 23, 10, accent);
            FillEllipse(px, w, h, 48, 63, 23, 9, main);
            FillRect(px, w, h, 34, 48, 28, 5, accent);

            if (recipeType is RecipeType.Cookies or RecipeType.GateauChocolat or RecipeType.Brownie or RecipeType.EclairChocolat)
            {
                FillCircle(px, w, h, 40, 34, 3, new Color32(70, 35, 22, 255));
                FillCircle(px, w, h, 57, 32, 3, new Color32(70, 35, 22, 255));
            }
            else
            {
                FillCircle(px, w, h, 38, 32, 4, new Color32(255, 100, 120, 255));
                FillCircle(px, w, h, 58, 32, 4, new Color32(255, 100, 120, 255));
            }
        }

        private static void DrawDonut(Color32[] px, int w, int h)
        {
            FillEllipse(px, w, h, 48, 52, 31, 25, new Color32(207, 137, 64, 255));
            FillEllipse(px, w, h, 48, 48, 27, 19, new Color32(244, 191, 82, 255));
            FillEllipse(px, w, h, 48, 52, 12, 10, new Color32(255, 255, 255, 0));
            FillRect(px, w, h, 36, 33, 3, 7, new Color32(255, 245, 180, 255));
            FillRect(px, w, h, 56, 58, 3, 7, new Color32(255, 245, 180, 255));
            FillRect(px, w, h, 61, 42, 3, 7, new Color32(255, 120, 140, 255));
        }

        private static void DrawMacarons(Color32[] px, int w, int h)
        {
            DrawMacaron(px, w, h, 32, 39, new Color32(255, 148, 180, 255));
            DrawMacaron(px, w, h, 50, 53, new Color32(115, 210, 245, 255));
            DrawMacaron(px, w, h, 66, 37, new Color32(245, 218, 95, 255));
        }

        private static void DrawMacaron(Color32[] px, int w, int h, int cx, int cy, Color32 color)
        {
            FillEllipse(px, w, h, cx, cy - 4, 15, 7, color);
            FillRect(px, w, h, cx - 13, cy - 4, 26, 7, new Color32(255, 245, 225, 255));
            FillEllipse(px, w, h, cx, cy + 5, 15, 7, color);
        }

        private static void DrawQuiche(Color32[] px, int w, int h)
        {
            FillEllipse(px, w, h, 48, 59, 33, 18, new Color32(192, 124, 62, 255));
            FillEllipse(px, w, h, 48, 52, 28, 18, new Color32(246, 213, 104, 255));
            FillCircle(px, w, h, 38, 48, 5, new Color32(132, 93, 61, 255));
            FillCircle(px, w, h, 57, 53, 4, new Color32(255, 245, 176, 255));
            FillCircle(px, w, h, 50, 42, 4, new Color32(122, 182, 82, 255));
            DrawLine(px, w, h, 26, 57, 70, 57, new Color32(160, 91, 44, 255), 2);
        }

        private static void DrawTomatoTart(Color32[] px, int w, int h)
        {
            FillEllipse(px, w, h, 48, 60, 34, 17, new Color32(184, 113, 55, 255));
            FillEllipse(px, w, h, 48, 52, 29, 17, new Color32(246, 210, 116, 255));
            for (int i = 0; i < 5; i++)
            {
                float angle = i / 5f * Mathf.PI * 2f;
                FillCircle(px, w, h, 48 + Mathf.Cos(angle) * 16f, 51 + Mathf.Sin(angle) * 8f, 7, new Color32(220, 65, 52, 255));
            }
            FillCircle(px, w, h, 48, 51, 7, new Color32(220, 65, 52, 255));
            DrawLine(px, w, h, 34, 43, 63, 59, new Color32(105, 185, 84, 255), 2);
        }

        private static void DrawSoup(Color32[] px, int w, int h)
        {
            FillEllipse(px, w, h, 48, 66, 34, 12, new Color32(226, 235, 242, 255));
            FillRect(px, w, h, 22, 48, 52, 17, new Color32(248, 248, 252, 255));
            FillEllipse(px, w, h, 48, 48, 28, 15, new Color32(235, 126, 55, 255));
            FillEllipse(px, w, h, 48, 65, 26, 9, new Color32(215, 225, 235, 255));
            FillCircle(px, w, h, 38, 45, 4, new Color32(122, 204, 86, 255));
            FillCircle(px, w, h, 52, 52, 3, new Color32(255, 216, 79, 255));
            FillRect(px, w, h, 57, 43, 8, 4, new Color32(122, 204, 86, 255));
        }

        private static void FillRect(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 c)
        {
            for (int py = y; py < y + rh; py++)
            for (int pxX = x; pxX < x + rw; pxX++)
                Set(px, w, h, pxX, py, c);
        }

        private static void FillCircle(Color32[] px, int w, int h, float cx, float cy, float r, Color32 c)
        {
            FillEllipse(px, w, h, cx, cy, r, r, c);
        }

        private static void FillEllipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - ry)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + ry)); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rx)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + rx)); x++)
            {
                float nx = (x + 0.5f - cx) / rx;
                float ny = (y + 0.5f - cy) / ry;
                if (nx * nx + ny * ny <= 1f) Set(px, w, h, x, y, c);
            }
        }

        private static void DrawLine(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color32 c, int thickness)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                for (int y = -thickness; y <= thickness; y++)
                for (int x = -thickness; x <= thickness; x++)
                    if (x * x + y * y <= thickness * thickness) Set(px, w, h, x0 + x, y0 + y, c);

                if (x0 == x1 && y0 == y1) break;
                int e2 = err * 2;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        private static void Set(Color32[] px, int w, int h, int x, int y, Color32 c)
        {
            if (x < 0 || x >= w || y < 0 || y >= h) return;
            px[y * w + x] = c;
        }
    }
}
