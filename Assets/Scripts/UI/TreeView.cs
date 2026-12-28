using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Evo
{
    /// <summary>The tree of life. Forms already found can be clicked to start again from there.</summary>
    public class TreeView : MonoBehaviour
    {
        const float ColW = 152f, RowH = 43f, NodeW = 136f, NodeH = 38f;
        static readonly Color Line = new Color(0.5f, 0.75f, 0.9f, 0.45f), DimLine = new Color(0.5f, 0.7f, 0.9f, 0.13f);

        GameManager gm;
        RectTransform content;
        readonly Dictionary<string, Vector2> place = new Dictionary<string, Vector2>();
        int rows;

        public bool Open => gameObject.activeSelf;

        public static TreeView Create(Transform canvas, GameManager gm)
        {
            var rt = UIKit.Rect(canvas, "Tree");
            UIKit.Stretch(rt);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.02f, 0.05f, 0.1f, 0.97f);
            var t = rt.gameObject.AddComponent<TreeView>();
            t.gm = gm;
            t.Layout("worm");
            rt.gameObject.SetActive(false);
            return t;
        }

        /// <summary>Each branch end gets its own row; a parent sits in the middle of its children.</summary>
        float Layout(string id)
        {
            var f = Forms.Get(id);
            float sum = 0f;
            int n = 0;
            foreach (var c in f.next)
            {
                if (place.ContainsKey(c)) continue;     // reachable from two sides, drawn once
                sum += Layout(c);
                n++;
            }
            float row = n > 0 ? sum / n : rows++;
            place[id] = new Vector2(f.tier - 8, row);
            return row;
        }

        public void Hide() => gameObject.SetActive(false);

        public void Show()
        {
            gameObject.SetActive(true);
            if (content != null) Destroy(content.gameObject);
            content = UIKit.Rect(transform, "Content");
            UIKit.Place(content, Vector2.one * 0.5f, Vector2.zero, new Vector2(1240, 700));

            int found = 0;
            foreach (var f in Forms.All) if (gm.Save.found.Contains(f.id)) found++;
            var title = UIKit.Label(content, "Tree of life", 28, TextAnchor.MiddleLeft);
            UIKit.Place(title.rectTransform, Vector2.up, new Vector2(14, -4), new Vector2(300, 38));
            var info = UIKit.Label(content, found + " of " + Forms.All.Count + " forms found. Click one to start again from there.", 16, TextAnchor.MiddleLeft, FontStyle.Normal);
            UIKit.Place(info.rectTransform, Vector2.up, new Vector2(200, -6), new Vector2(700, 38));
            info.color = Mats.Hex("A9C4DA");
            var close = UIKit.Button(content, "Close", 18, new Color(0.16f, 0.26f, 0.38f, 1f), Hide, out _);
            UIKit.Place((RectTransform)close.transform, Vector2.one, new Vector2(-10, -4), new Vector2(110, 38));

            // First row: from atom to colony.
            Form last = null;
            foreach (var f in Forms.All)
            {
                if (!f.Micro) continue;
                if (last != null) Link(last, f);
                last = f;
            }
            if (last != null) Link(last, Forms.Get(last.next[0]));
            foreach (var id in place.Keys)
                foreach (var n in Forms.Get(id).next) Link(Forms.Get(id), Forms.Get(n));
            foreach (var f in Forms.All) Node(f);
        }

        Vector2 At(Form f)
        {
            if (f.Micro) return new Vector2(84 + f.tier * ColW, -74);
            var p = place[f.id];
            return new Vector2(84 + p.x * ColW, -132 - p.y * RowH);
        }

        bool Found(Form f) => gm.Save.found.Contains(f.id);

        void Link(Form a, Form b)
        {
            Vector2 p = At(a), q = At(b);
            Color c = Found(a) && Found(b) ? Line : DimLine;
            if (a.Micro && !b.Micro)        // from the end of the first row down to the first animal
            {
                Seg(p, new Vector2(p.x, -104), c);
                Seg(new Vector2(p.x, -104), new Vector2(q.x, -104), c);
                Seg(new Vector2(q.x, -104), q, c);
                return;
            }
            if (q.x <= p.x)                 // back to the sea
            {
                float x = p.x - NodeW * 0.5f - 13f;
                Seg(p, new Vector2(x, p.y), c);
                Seg(new Vector2(x, p.y), new Vector2(x, q.y), c);
                Seg(new Vector2(x, q.y), q, c);
                return;
            }
            float mid = q.x - NodeW * 0.5f - 8f;
            Seg(p, new Vector2(mid, p.y), c);
            Seg(new Vector2(mid, p.y), new Vector2(mid, q.y), c);
            Seg(new Vector2(mid, q.y), q, c);
        }

        void Seg(Vector2 a, Vector2 b, Color c)
        {
            var img = UIKit.Rect(content, "Line").gameObject.AddComponent<Image>();
            img.color = c;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.up;
            rt.anchoredPosition = (a + b) * 0.5f;
            rt.sizeDelta = new Vector2(Mathf.Abs(a.x - b.x) + 2f, Mathf.Abs(a.y - b.y) + 2f);
        }

        void Node(Form f)
        {
            bool found = Found(f), here = gm.Form == f, done = gm.Save.mastered.Contains(f.id);
            Color c = here ? Mats.Hex("22A884") : !found ? Mats.Hex("121C2A") : done ? Mats.Hex("8A6A1E") : f.realm == Realm.Land ? Mats.Hex("3E5A33") : f.realm == Realm.Sea ? Mats.Hex("1F4A72") : Mats.Hex("3A3470");
            var b = UIKit.Button(content, "", 13, c, () =>
            {
                if (!found) return;
                Hide();
                if (!here) gm.StartFrom(f);
                else if (gm.Phase == Phase.Menu) gm.Play();
            }, out _);
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = Vector2.up;
            rt.anchoredPosition = At(f);
            rt.sizeDelta = new Vector2(NodeW, NodeH);
            b.interactable = found;
            var cb = b.colors;
            cb.disabledColor = Color.white;
            b.colors = cb;

            var pic = UIKit.Rect(rt, "Portrait").gameObject.AddComponent<RawImage>();
            pic.texture = Models.Portrait(f);
            pic.color = found ? Color.white : new Color(0f, 0f, 0f, 0.6f);     // only the outline until it is found
            pic.raycastTarget = false;
            UIKit.Place(pic.rectTransform, new Vector2(0, 0.5f), new Vector2(3, 0), new Vector2(35, 35));
            var t = UIKit.Label(rt, found ? f.name : "?", 13, TextAnchor.MiddleLeft);
            UIKit.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(41, 0), new Vector2(NodeW - 44, NodeH - 2));
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.lineSpacing = 0.85f;
            t.color = found ? Color.white : new Color(1, 1, 1, 0.35f);
        }
    }
}
