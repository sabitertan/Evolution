using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Evo
{
    /// <summary>The whole interface, built in code: recipe, bars, banner, menu, species choice.</summary>
    public class Hud : MonoBehaviour
    {
        static readonly Color Panel = new Color(0.04f, 0.09f, 0.16f, 0.72f), Solid = new Color(0.05f, 0.1f, 0.17f, 0.96f);
        static readonly Color Accent = Mats.Hex("22A884"), Quiet = new Color(0.16f, 0.26f, 0.38f, 0.95f), Soft = Mats.Hex("A9C4DA");
        static readonly Color NerveC = Mats.Hex("B8962A"), MuscleC = Mats.Hex("C9484E"), BoneC = Mats.Hex("6F8399");
        static readonly Vector2 Mid = Vector2.one * 0.5f, Top = new Vector2(0.5f, 1f), Bottom = new Vector2(0.5f, 0f);

        class Chip { public string item; public int need; public Text count; public RectTransform rt; public Image bg; public float pop; }
        class Bar { public RectTransform fill; public Text label; public Image img; }

        GameManager gm;
        RectTransform canvas, play, recipe, animal, menu, choice, apex;
        TreeView tree;
        RawImage portrait;
        Text title, era, traits, bannerName, bannerEra, bannerText, toast, tip, deathText, soundText;
        CanvasGroup banner, toastGroup;
        Image flash, hurt;
        Bar growth, health, breath;
        Button evolve;
        RectTransform points;
        Text pointsTitle, playText;
        readonly List<Chip> chips = new List<Chip>();
        const float BannerTime = 4.5f;
        float bannerFor, toastFor, flashA, hurtA;

        public bool SurgeHeld { get; private set; }
        /// <summary>Something covers the game, so the world waits.</summary>
        public bool Covered => tree.Open || apex.gameObject.activeSelf;
        public TreeView Tree => tree;

        public static Hud Create(GameManager gm)
        {
            var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            var s = go.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1280, 720);
            s.matchWidthOrHeight = 0.5f;
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
                es.GetComponent<EventSystem>().sendNavigationEvents = false;    // WASD must not move the focus
                es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            var h = go.AddComponent<Hud>();
            h.gm = gm;
            h.canvas = (RectTransform)go.transform;
            h.Build();
            return h;
        }

        // ------------------------------------------------------------ building

        void Build()
        {
            hurt = Cover("Hurt", new Color(0.8f, 0.05f, 0.05f, 0));
            play = UIKit.Rect(canvas, "Play");
            UIKit.Stretch(play);
            FloatingJoystick.Create(play);

            // Who am I
            var card = UIKit.Panel(play, "Form", Panel);
            UIKit.Place(card.rectTransform, Vector2.up, new Vector2(16, -16), new Vector2(330, 96));
            portrait = UIKit.Rect(card.transform, "Portrait").gameObject.AddComponent<RawImage>();
            portrait.raycastTarget = false;
            UIKit.Place(portrait.rectTransform, new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(80, 80));
            title = Put(UIKit.Label(card.transform, "", 23, TextAnchor.UpperLeft), Vector2.up, new Vector2(98, -13), new Vector2(225, 30));
            era = Put(UIKit.Label(card.transform, "", 15, TextAnchor.UpperLeft, FontStyle.Normal), Vector2.up, new Vector2(98, -42), new Vector2(225, 20));
            era.color = Soft;
            traits = Put(UIKit.Label(card.transform, "", 14, TextAnchor.UpperLeft, FontStyle.Normal), Vector2.up, new Vector2(98, -64), new Vector2(225, 20));

            // Corner buttons
            Corner("Tree", 0, ToggleTree);
            soundText = Corner("Sound", 1, () => { gm.ToggleSound(); RefreshSound(); });
            Corner("Menu", 2, gm.ToMenu);

            // Recipe
            recipe = UIKit.Rect(play, "Recipe");
            UIKit.Place(recipe, Bottom, new Vector2(0, 40), new Vector2(900, 86));

            // Animal bars
            animal = UIKit.Rect(play, "Animal");
            UIKit.Place(animal, Bottom, new Vector2(0, 40), new Vector2(520, 80));
            growth = MakeBar(animal, 0, 28, Accent);
            health = MakeBar(animal, 36, 18, Mats.Hex("D9534F"));
            breath = MakeBar(play, 0, 8, Mats.Hex("6FC7F2"));
            var brt = (RectTransform)breath.fill.parent;
            UIKit.Place(brt, Bottom, new Vector2(0, 22), new Vector2(520, 8));

            evolve = UIKit.Button(play, "EVOLVE  (E)", 28, Accent, gm.Choose, out _);
            UIKit.Place((RectTransform)evolve.transform, Bottom, new Vector2(0, 122), new Vector2(270, 60));

            // Trait points
            points = UIKit.Panel(play, "Points", Panel).rectTransform;
            UIKit.Place(points, new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(250, 222));
            pointsTitle = Put(UIKit.Label(points, "", 18, TextAnchor.MiddleCenter), Top, new Vector2(0, -8), new Vector2(240, 28));
            PointButton(0, "1  Nerves", "sense and pull farther", NerveC);
            PointButton(1, "2  Muscles", "faster, stronger bite", MuscleC);
            PointButton(2, "3  Bones", "more health", BoneC);

            // Banner
            var b = UIKit.Panel(play, "Banner", Panel);
            UIKit.Place(b.rectTransform, Top, new Vector2(0, -120), new Vector2(640, 150));
            banner = b.gameObject.AddComponent<CanvasGroup>();
            banner.blocksRaycasts = false;
            bannerEra = Put(UIKit.Label(b.transform, "", 17, TextAnchor.MiddleCenter, FontStyle.Normal), Top, new Vector2(0, -10), new Vector2(600, 24));
            bannerEra.color = Mats.Hex("7FE0C2");
            bannerName = Put(UIKit.Label(b.transform, "", 40, TextAnchor.MiddleCenter), Top, new Vector2(0, -34), new Vector2(600, 50));
            bannerText = Put(UIKit.Label(b.transform, "", 18, TextAnchor.UpperCenter, FontStyle.Normal), Top, new Vector2(0, -90), new Vector2(590, 50));
            bannerText.horizontalOverflow = HorizontalWrapMode.Wrap;

            tip = Put(UIKit.Label(play, "", 19, TextAnchor.MiddleCenter), Bottom, new Vector2(0, 138), new Vector2(900, 28));
            tip.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1.5f, -1.5f);

            var t = UIKit.Panel(play, "Toast", Panel);
            UIKit.Place(t.rectTransform, Top, new Vector2(0, -70), new Vector2(560, 38));
            toastGroup = t.gameObject.AddComponent<CanvasGroup>();
            toastGroup.blocksRaycasts = false;
            toast = UIKit.Label(t.transform, "", 18, TextAnchor.MiddleCenter);
            UIKit.Stretch(toast.rectTransform);

            deathText = Put(UIKit.Label(play, "", 40, TextAnchor.MiddleCenter), Mid, new Vector2(0, 60), new Vector2(1000, 120));
            deathText.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);

            if (Application.isMobilePlatform || UnityEngine.InputSystem.Touchscreen.current != null) TouchButton();

            BuildMenu();
            choice = UIKit.Rect(canvas, "Choice");
            UIKit.Stretch(choice);
            choice.gameObject.SetActive(false);
            apex = UIKit.Rect(canvas, "Apex");
            UIKit.Stretch(apex);
            apex.gameObject.SetActive(false);
            tree = TreeView.Create(canvas, gm);
            flash = Cover("Flash", new Color(1, 1, 1, 0));
            RefreshSound();
        }

        Image Cover(string name, Color c)
        {
            var img = UIKit.Rect(canvas, name).gameObject.AddComponent<Image>();
            UIKit.Stretch(img.rectTransform);
            img.color = c;
            img.raycastTarget = false;
            return img;
        }

        static Text Put(Text t, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            UIKit.Place(t.rectTransform, anchor, pos, size);
            return t;
        }

        Text Corner(string label, int i, System.Action act)
        {
            var b = UIKit.Button(play, label, 17, Quiet, act, out var text);
            UIKit.Place((RectTransform)b.transform, Vector2.one, new Vector2(-16 - i * 98, -16), new Vector2(90, 40));
            return text;
        }

        static Bar MakeBar(Transform parent, float y, float height, Color c)
        {
            var bg = UIKit.Panel(parent, "Bar", Panel);
            UIKit.Place(bg.rectTransform, Bottom, new Vector2(0, y), new Vector2(520, height));
            bg.pixelsPerUnitMultiplier = 56f / height;
            var f = UIKit.Panel(bg.transform, "Fill", c);
            f.pixelsPerUnitMultiplier = 56f / height;
            f.rectTransform.anchorMin = Vector2.zero;
            f.rectTransform.anchorMax = Vector2.one;
            f.rectTransform.offsetMin = f.rectTransform.offsetMax = Vector2.zero;
            var l = UIKit.Label(bg.transform, "", Mathf.RoundToInt(height * 0.62f), TextAnchor.MiddleCenter);
            UIKit.Stretch(l.rectTransform);
            return new Bar { fill = f.rectTransform, label = l, img = f };
        }

        static void Set(Bar b, float v, string label)
        {
            b.fill.anchorMax = new Vector2(Mathf.Clamp01(v), 1f);
            b.fill.gameObject.SetActive(v > 0.01f);
            if (b.label.text != label) b.label.text = label;
        }

        void PointButton(int i, string label, string effect, Color c)
        {
            var b = UIKit.Button(points, label, 19, c, () => gm.SpendPoint(i + 1), out var text);
            UIKit.Place((RectTransform)b.transform, Top, new Vector2(0, -40 - i * 59), new Vector2(230, 54));
            text.alignment = TextAnchor.UpperCenter;
            text.rectTransform.offsetMax = new Vector2(0, -6);
            var e = UIKit.Label(b.transform, effect, 14, TextAnchor.LowerCenter, FontStyle.Normal);
            UIKit.Stretch(e.rectTransform);
            e.rectTransform.offsetMin = new Vector2(0, 7);
        }

        void TouchButton()
        {
            var img = UIKit.Rect(play, "Surge").gameObject.AddComponent<Image>();
            img.sprite = UIKit.Circle;
            img.color = new Color(1, 1, 1, 0.25f);
            UIKit.Place(img.rectTransform, new Vector2(1, 0), new Vector2(-36, 36), new Vector2(130, 130));
            var l = UIKit.Label(img.transform, "SURGE", 22, TextAnchor.MiddleCenter);
            UIKit.Stretch(l.rectTransform);
            var tr = img.gameObject.AddComponent<EventTrigger>();
            void On(EventTriggerType type, bool held)
            {
                var e = new EventTrigger.Entry { eventID = type };
                e.callback.AddListener(_ => SurgeHeld = held);
                tr.triggers.Add(e);
            }
            On(EventTriggerType.PointerDown, true);
            On(EventTriggerType.PointerUp, false);
        }

        void BuildMenu()
        {
            menu = UIKit.Rect(canvas, "Menu");
            UIKit.Stretch(menu);
            var shade = menu.gameObject.AddComponent<Image>();
            shade.color = new Color(0.01f, 0.03f, 0.08f, 0.55f);
            var t = Put(UIKit.Label(menu, "EVOLUTION", 92, TextAnchor.MiddleCenter), Mid, new Vector2(0, 180), new Vector2(1000, 110));
            t.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(3, -3);
            Put(UIKit.Label(menu, "From a single atom to the top of the food chain", 24, TextAnchor.MiddleCenter, FontStyle.Normal), Mid, new Vector2(0, 108), new Vector2(1000, 34)).color = Soft;
            var b = UIKit.Button(menu, "", 30, Accent, gm.Play, out playText);
            UIKit.Place((RectTransform)b.transform, Mid, new Vector2(0, 20), new Vector2(380, 70));
            MenuButton("Start from an atom", -62, gm.NewGame);
            MenuButton("Tree of life", -128, ToggleTree);
            if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer) MenuButton("Quit", -194, Application.Quit);
            Put(UIKit.Label(menu, "WASD or drag to move     Space: pull harder / sprint     E: evolve     Tab: tree of life     M: sound", 17, TextAnchor.MiddleCenter, FontStyle.Normal),
                Bottom, new Vector2(0, 40), new Vector2(1200, 26)).color = Soft;
        }

        void MenuButton(string label, float y, System.Action act)
        {
            var b = UIKit.Button(menu, label, 22, Quiet, act, out _);
            UIKit.Place((RectTransform)b.transform, Mid, new Vector2(0, y), new Vector2(380, 54));
        }

        void RefreshSound() => soundText.text = Sfx.Muted ? "Muted" : "Sound";

        // ------------------------------------------------------------ called by the game

        public void ShowMenu(bool on)
        {
            menu.gameObject.SetActive(on);
            play.gameObject.SetActive(!on);
            playText.text = gm.Form.id == Forms.First && gm.Save.found.Count < 2 ? "Begin" : "Continue as " + gm.Form.name;
            playText.fontSize = playText.text.Length > 24 ? 22 : 28;
        }

        public void OnForm(Form f)
        {
            portrait.texture = Models.Portrait(f);
            title.text = f.name;
            title.fontSize = f.name.Length > 17 ? 19 : 23;
            era.text = f.era;
            deathText.text = "";
            recipe.gameObject.SetActive(f.Micro);
            animal.gameObject.SetActive(!f.Micro);
            foreach (var c in chips) Destroy(c.rt.gameObject);
            chips.Clear();
            if (!f.Micro) return;
            const float w = 168f;
            for (int i = 0; i < f.needs.Length; i++)
            {
                var item = Items.Get(f.needs[i].item);
                var bg = UIKit.Panel(recipe, "Need", Panel);
                UIKit.Place(bg.rectTransform, Mid, new Vector2((i - (f.needs.Length - 1) * 0.5f) * (w + 10f), 0), new Vector2(w, 72));
                var dot = UIKit.Rect(bg.transform, "Dot").gameObject.AddComponent<Image>();
                dot.sprite = UIKit.Circle;
                dot.color = item.color;
                dot.raycastTarget = false;
                UIKit.Place(dot.rectTransform, new Vector2(0, 0.5f), new Vector2(9, 0), new Vector2(52, 52));
                var s = UIKit.Label(dot.transform, item.symbol, item.symbol.Length > 3 ? 14 : 19, TextAnchor.MiddleCenter);
                UIKit.Stretch(s.rectTransform);
                float lum = item.color.r * 0.3f + item.color.g * 0.6f + item.color.b * 0.1f;
                s.color = lum > 0.6f ? Mats.Hex("14233A") : Color.white;
                var n = Put(UIKit.Label(bg.transform, item.name, 14, TextAnchor.UpperLeft, FontStyle.Normal), Vector2.up, new Vector2(69, -12), new Vector2(96, 20));
                n.color = Soft;
                var count = Put(UIKit.Label(bg.transform, "", 25, TextAnchor.UpperLeft), Vector2.up, new Vector2(69, -30), new Vector2(96, 32));
                chips.Add(new Chip { item = item.id, need = f.needs[i].count, count = count, rt = bg.rectTransform, bg = bg });
            }
        }

        public void Pop(string item)
        {
            foreach (var c in chips) if (c.item == item) c.pop = 1f;
        }

        public void Banner(Form f)
        {
            bannerEra.text = f.era;
            bannerName.text = f.name;
            bannerText.text = f.blurb;
            bannerFor = BannerTime;
            toastFor = 0f;
        }

        public void Toast(string s)
        {
            toast.text = s;
            toastFor = 2.6f;
        }

        public void Flash() => flashA = 0.6f;
        public void Hurt() => hurtA = 0.16f;

        public void Died(string s)
        {
            deathText.text = s + "\n<size=22>Life finds another way...</size>";
            bannerFor = 0f;
        }

        public void ToggleTree()
        {
            if (gm.Phase == Phase.Choosing || apex.gameObject.activeSelf) return;
            if (tree.Open) tree.Hide(); else tree.Show();
        }

        /// <summary>Escape: closes whatever is on top.</summary>
        public void Back()
        {
            if (tree.Open) tree.Hide();
            else if (apex.gameObject.activeSelf) apex.gameObject.SetActive(false);
            else if (gm.Phase == Phase.Choosing) gm.CancelChoice();
            else if (gm.Phase == Phase.Playing) gm.ToMenu();
        }

        static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
        }

        static Image Shade(Transform t)
        {
            var img = UIKit.Rect(t, "Shade").gameObject.AddComponent<Image>();
            UIKit.Stretch(img.rectTransform);
            img.color = new Color(0.01f, 0.03f, 0.07f, 0.8f);
            return img;
        }

        // ------------------------------------------------------------ choosing a species

        public void OpenChoice(Form from)
        {
            Clear(choice);
            choice.gameObject.SetActive(true);
            Shade(choice);
            Put(UIKit.Label(choice, from.next.Length > 1 ? "Choose your path" : "Your next step", 44, TextAnchor.MiddleCenter), Top, new Vector2(0, -44), new Vector2(900, 60));
            const float w = 330f;
            for (int i = 0; i < from.next.Length; i++)
            {
                var f = Forms.Get(from.next[i]);
                var card = UIKit.Panel(choice, f.name, Solid, true);
                UIKit.Place(card.rectTransform, Mid, new Vector2((i - (from.next.Length - 1) * 0.5f) * (w + 24f), -6), new Vector2(w, 470));
                var pic = UIKit.Rect(card.transform, "Portrait").gameObject.AddComponent<RawImage>();
                pic.texture = Models.Portrait(f);
                pic.raycastTarget = false;
                UIKit.Place(pic.rectTransform, Top, new Vector2(0, -8), new Vector2(180, 180));
                Put(UIKit.Label(card.transform, f.name, 26, TextAnchor.MiddleCenter), Top, new Vector2(0, -190), new Vector2(w, 32));
                bool moves = f.realm != from.realm;
                string home = f.realm == Realm.Sea ? moves ? "Returns to the sea" : "Lives in the sea" : moves ? "Leaves the water" : "Lives on land";
                string food = f.diet == Diet.Any ? "eats everything" : f.diet == Diet.Meat ? "hunts for meat" : "eats plants";
                var h = Put(UIKit.Label(card.transform, home + ", " + food, 15, TextAnchor.MiddleCenter, FontStyle.Normal), Top, new Vector2(0, -222), new Vector2(w, 22));
                h.color = Mats.Hex("7FE0C2");
                var t = Put(UIKit.Label(card.transform, f.blurb, 16, TextAnchor.UpperCenter, FontStyle.Normal), Top, new Vector2(0, -250), new Vector2(w - 32, 62));
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                Stat(card.transform, 0, "Size", Mathf.Sqrt(f.size / 11f));
                Stat(card.transform, 1, "Speed", (f.speed - 3f) / 8.5f);
                Stat(card.transform, 2, "Health", Mathf.Sqrt(f.hp / 760f));
                Stat(card.transform, 3, "Bite", Mathf.Sqrt(f.bite / 66f));
                var b = UIKit.Button(card.transform, from.next.Length > 1 ? "Evolve  (" + (i + 1) + ")" : "Evolve  (1)", 22, Accent, () => gm.Evolve(f), out _);
                UIKit.Place((RectTransform)b.transform, Bottom, new Vector2(0, 16), new Vector2(w - 40, 52));
            }
            var back = UIKit.Button(choice, "Not yet", 20, Quiet, gm.CancelChoice, out _);
            UIKit.Place((RectTransform)back.transform, Bottom, new Vector2(0, 26), new Vector2(200, 48));
        }

        static void Stat(Transform card, int i, string label, float v)
        {
            float y = -320 - i * 19;
            Put(UIKit.Label(card, label, 14, TextAnchor.MiddleLeft, FontStyle.Normal), Vector2.up, new Vector2(24, y), new Vector2(60, 16)).color = Soft;
            var bg = UIKit.Panel(card, "Stat", new Color(1, 1, 1, 0.1f));
            UIKit.Place(bg.rectTransform, Vector2.up, new Vector2(88, y - 3), new Vector2(215, 10));
            bg.pixelsPerUnitMultiplier = 6f;
            var f = UIKit.Panel(bg.transform, "Fill", Mats.Hex("4CC9A4"));
            f.pixelsPerUnitMultiplier = 6f;
            UIKit.Place(f.rectTransform, new Vector2(0, 0.5f), Vector2.zero, new Vector2(Mathf.Max(10f, 215f * Mathf.Clamp01(v)), 10));
        }

        public void CloseChoice() => choice.gameObject.SetActive(false);

        public void ShowApex(Form f)
        {
            Clear(apex);
            apex.gameObject.SetActive(true);
            Shade(apex);
            int all = 0;
            foreach (var x in Forms.All) if (x.Apex) all++;
            Put(UIKit.Label(apex, "YOU REACHED THE TOP", 50, TextAnchor.MiddleCenter), Mid, new Vector2(0, 270), new Vector2(1100, 64));
            var pic = UIKit.Rect(apex, "Portrait").gameObject.AddComponent<RawImage>();
            pic.texture = Models.Portrait(f);
            pic.raycastTarget = false;
            UIKit.Place(pic.rectTransform, Mid, new Vector2(0, 105), new Vector2(250, 250));
            Put(UIKit.Label(apex, f.name, 36, TextAnchor.MiddleCenter), Mid, new Vector2(0, -42), new Vector2(900, 44));
            Put(UIKit.Label(apex, f.blurb, 20, TextAnchor.MiddleCenter, FontStyle.Normal), Mid, new Vector2(0, -82), new Vector2(1000, 30)).color = Soft;
            Put(UIKit.Label(apex, "Apex species: " + gm.Save.mastered.Count + " of " + all, 20, TextAnchor.MiddleCenter), Mid, new Vector2(0, -120), new Vector2(900, 30)).color = Mats.Hex("7FE0C2");
            void B(string label, float x, Color c, System.Action act)
            {
                var b = UIKit.Button(apex, label, 22, c, () => { apex.gameObject.SetActive(false); act(); }, out _);
                UIKit.Place((RectTransform)b.transform, Mid, new Vector2(x, -200), new Vector2(290, 60));
            }
            B("Keep playing", -310, Quiet, () => { });
            B("Try another branch", 0, Accent, tree.Show);
            B("Start from an atom", 310, Quiet, gm.NewGame);
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            flashA = Mathf.Max(0f, flashA - dt * 1.4f);
            hurtA = Mathf.Max(0f, hurtA - dt * 0.5f);
            flash.color = new Color(1, 1, 1, flashA);
            hurt.color = new Color(0.8f, 0.05f, 0.05f, hurtA);
            play.gameObject.SetActive(gm.Phase != Phase.Menu && gm.Phase != Phase.Choosing && !Covered);
            if (!play.gameObject.activeSelf) return;

            bannerFor -= dt;
            toastFor -= dt;
            banner.alpha = Mathf.Clamp01(Mathf.Min(bannerFor * 1.5f, (BannerTime - bannerFor) * 2f));
            toastGroup.alpha = Mathf.Clamp01(toastFor * 2f);

            var p = World.Player;
            var f = gm.Form;
            if (p == null) return;
            Set(breath, p.dead ? 0f : p.stamina, "");
            if (p is Cluster c)
            {
                foreach (var chip in chips)
                {
                    int have = p.dead ? 0 : c.Count(chip.item);
                    bool done = have >= chip.need;
                    chip.count.text = have + " / " + chip.need;
                    chip.count.color = done ? Mats.Hex("7DF0B5") : Color.white;
                    chip.bg.color = done ? new Color(0.06f, 0.3f, 0.24f, 0.8f) : Panel;
                    chip.pop = Mathf.Max(0f, chip.pop - dt * 4f);
                    chip.rt.localScale = Vector3.one * (1f + chip.pop * 0.12f);
                }
                traits.text = "Size " + (c.Pieces + 1);
            }
            else if (p is Animal a)
            {
                float hp = Mathf.Max(0f, a.hp);
                Set(growth, a.growth / f.goal, "Growth  " + Mathf.FloorToInt(a.growth) + " / " + Mathf.RoundToInt(f.goal));
                Set(health, hp / a.MaxHp, Mathf.CeilToInt(hp) + " / " + Mathf.CeilToInt(a.MaxHp));
                var t = gm.Save.traits;
                traits.text = "Nerves " + t.nerves + "   Muscles " + t.muscles + "   Bones " + t.bones;
            }

            bool can = gm.Phase == Phase.Playing && gm.Ready && !f.Micro && !f.Apex;
            evolve.gameObject.SetActive(can);
            if (can) evolve.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.04f);
            points.gameObject.SetActive(gm.Save.points > 0 && !f.Micro && !p.dead);
            if (points.gameObject.activeSelf) pointsTitle.text = gm.Save.points == 1 ? "1 trait to choose" : gm.Save.points + " traits to choose";
            tip.text = can || p.dead ? "" : Tip(f);
        }

        /// <summary>One line of help for each new kind of play.</summary>
        static string Tip(Form f)
        {
            switch (f.id)
            {
                case "atom": return "Move close to pull atoms in. Hold Space to pull harder.";
                case "molecule": return "Green ring: you can tear it apart. Red ring: it can tear you apart.";
                case "protein": return "Close the ring of lipids to form a membrane.";
                case "worm": return "Eat to grow. White ring: your own species, you never eat each other. Hold Space to sprint.";
                case "amphibian": return "Welcome to land. Trees and rocks can shield you from bigger animals.";
                default:
                    return f.Micro ? "" : f.diet == Diet.Plants ? "Plants feed you best." : f.diet == Diet.Meat ? "Meat feeds you best. Hunt animals with a green ring." : "";
            }
        }
    }
}
