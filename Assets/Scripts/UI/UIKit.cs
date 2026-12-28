using System;
using UnityEngine;
using UnityEngine.UI;

namespace Evo
{
    /// <summary>Small helpers for building the uGUI interface in code.</summary>
    public static class UIKit
    {
        static Font font;
        static Sprite rounded, circle;

        static Font Font => font != null ? font : font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        public static Sprite Rounded => rounded != null ? rounded : rounded = Disc(64, 28);
        public static Sprite Circle => circle != null ? circle : circle = Disc(128, 0);

        static Sprite Disc(int n, int border)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float r = n * 0.5f;
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = r - new Vector2(x + 0.5f - r, y + 0.5f - r).magnitude;
                px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(d) * 255f));
            }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, Vector4.one * border);
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// <summary>Anchors and pivots a rect at the same normalized point.</summary>
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Color c, bool blocksClicks = false)
        {
            var img = Rect(parent, name).gameObject.AddComponent<Image>();
            img.sprite = Rounded;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1.6f;
            img.color = c;
            img.raycastTarget = blocksClicks;
            return img;
        }

        public static Text Label(Transform parent, string s, int size, TextAnchor align, FontStyle style = FontStyle.Bold)
        {
            var t = Rect(parent, "Text").gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = s;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = align;
            t.color = Color.white;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        public static Button Button(Transform parent, string label, int size, Color c, Action onClick, out Text text)
        {
            var img = Panel(parent, "Button", c, true);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            b.onClick.AddListener(() => onClick());
            text = Label(img.transform, label, size, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);
            return b;
        }

        static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx" };

        public static string Num(double v)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (v < 1000) return v < 10 && v != Math.Floor(v) ? v.ToString("0.0", inv) : Math.Floor(v).ToString("0", inv);
            int u = 0;
            while (v >= 1000 && u < Units.Length - 1) { v /= 1000; u++; }
            return (v < 100 ? v.ToString("0.0", inv) : v.ToString("0", inv)) + Units[u];
        }
    }
}
