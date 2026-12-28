using System;
using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>
    /// Every body in the game, generated from code. Each one is built once and then cloned.
    /// Animals are 1 unit long, face +Z, and swimmers are centred while walkers stand on y = 0.
    /// </summary>
    public static partial class Models
    {
        static readonly Dictionary<string, GameObject> protos = new Dictionary<string, GameObject>();
        static Transform shelf;

        /// <summary>A fresh copy of a prototype that is built on first use.</summary>
        static GameObject Copy(string key, Transform parent, Func<Transform, GameObject> build)
        {
            if (!protos.TryGetValue(key, out var p) || p == null)
            {
                if (shelf == null)
                {
                    shelf = new GameObject("Prototypes").transform;
                    shelf.gameObject.SetActive(false);      // nothing on the shelf wakes up
                }
                p = protos[key] = build(shelf);
                p.name = key;
            }
            var go = UnityEngine.Object.Instantiate(p, parent, false);
            go.name = key;
            return go;
        }

        public static GameObject Body(Form f, Transform parent) =>
            Copy("form_" + f.id, parent, shelf => f.Micro ? Core(f, shelf) : Animal(f, shelf));

        public static GameObject Of(Item i, Transform parent) => Copy("item_" + i.id, parent, shelf => BuildItem(i, shelf));

        public static GameObject Prop(string kind, Transform parent) => Copy("prop_" + kind, parent, shelf => BuildProp(kind, shelf));

        static GameObject Root(Transform parent)
        {
            var go = new GameObject("Root");
            go.transform.SetParent(parent, false);
            return go;
        }

        static Color Hex(string s) => Mats.Hex(s);
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Ring R(float x, float y, float z, float rx, float ry) => new Ring(x, y, z, rx, ry);
        static Ring R(float y, float z, float r) => new Ring(0, y, z, r, r);

        // ------------------------------------------------------------ portraits

        static readonly Dictionary<string, RenderTexture> portraits = new Dictionary<string, RenderTexture>();
        static Camera studio;

        /// <summary>A small picture of a form for the interface, rendered once.</summary>
        public static Texture Portrait(Form f)
        {
            if (portraits.TryGetValue(f.id, out var rt) && rt != null && rt.IsCreated()) return rt;
            if (studio == null)
            {
                studio = new GameObject("Portrait camera").AddComponent<Camera>();
                studio.enabled = false;
                studio.clearFlags = CameraClearFlags.SolidColor;
                studio.backgroundColor = new Color(0.05f, 0.1f, 0.16f, 0f);
                studio.orthographic = true;
                studio.nearClipPlane = 0.1f;
                studio.farClipPlane = 60f;
            }
            if (rt == null) rt = portraits[f.id] = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            // Far above the world, so nothing else is in the picture.
            var at = new Vector3(0f, 500f, 0f);
            var go = Body(f, null);
            go.transform.position = at;
            go.transform.rotation = Quaternion.Euler(0f, 128f, 0f);
            Bounds b = default;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                if (b.size == Vector3.zero) b = r.bounds; else b.Encapsulate(r.bounds);
            studio.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
            studio.transform.position = b.center - studio.transform.forward * 30f;
            studio.orthographicSize = Mathf.Max(b.extents.x, b.extents.y * 0.9f + b.extents.z * 0.4f) * 1.08f;
            studio.targetTexture = rt;
            studio.Render();
            studio.targetTexture = null;
            go.SetActive(false);
            UnityEngine.Object.Destroy(go);
            return rt;
        }

        // ------------------------------------------------------------ microscopic cores

        static readonly Color C = Hex("49536B"), H = Hex("EAF2FF"), N = Hex("4C7DFF"), O = Hex("FF4D4D");

        static GameObject Core(Form f, Transform shelf)
        {
            var root = Root(shelf);
            var t = root.transform;
            var solid = Mats.Solid(0.75f, 0.9f);
            var k = new Kit();
            switch (f.id)
            {
                case "atom":
                    k.Ball(Vector3.zero, 0.5f, C).Make(t, "Core", solid);
                    for (int i = 0; i < 2; i++)
                    {
                        var orbit = new GameObject("Orbit").transform;
                        orbit.SetParent(t, false);
                        orbit.localRotation = Quaternion.Euler(i == 0 ? 28f : -32f, 0f, i == 0 ? 20f : -28f);
                        Kit.Part(orbit, "Path", Kit.Halo(0.05f), Mats.Flat(new Color(0.5f, 0.9f, 1f, 0.5f)), Vector3.zero, Vector3.one * 0.95f);
                        orbit.gameObject.AddComponent<Spinner>().speed = new Vector3(0, i == 0 ? 170f : -130f, 0);
                        new Kit().Ball(0.93f, 0, 0, 0.09f, Hex("8FF2FF")).Ball(-0.93f, 0, 0, 0.09f, Hex("8FF2FF")).Make(orbit, "Electrons", Mats.Solid(0.5f, 0.5f, 0.9f));
                    }
                    break;
                case "molecule":
                    Atoms(k, (V(0, 0, 0), 0.42f, C), (V(0.62f, 0, 0.12f), 0.36f, O), (V(-0.55f, 0, 0.2f), 0.38f, N),
                        (V(0, 0.05f, -0.55f), 0.24f, H), (V(-0.85f, 0, 0.62f), 0.24f, H), (V(-0.95f, 0, -0.18f), 0.24f, H));
                    k.Make(t, "Core", solid);
                    break;
                case "complex":
                    Atoms(k, (V(-0.65f, 0, 0), 0.4f, C), (V(0, 0.1f, 0.3f), 0.42f, C), (V(0.65f, 0, 0), 0.4f, C),
                        (V(0, 0.1f, 0.92f), 0.34f, O), (V(-0.75f, 0, -0.65f), 0.34f, N), (V(0.8f, 0, -0.62f), 0.34f, O),
                        (V(1.15f, 0, 0.35f), 0.23f, H), (V(-1.15f, 0, 0.35f), 0.23f, H), (V(0, -0.2f, -0.3f), 0.23f, H));
                    k.Make(t, "Core", solid);
                    break;
                case "amino":
                    Atoms(k, (V(0, 0, 0), 0.46f, Hex("7CF0C4")), (V(0.15f, 0.35f, 0.3f), 0.26f, Hex("FFC24A")), (V(-0.5f, 0, -0.2f), 0.24f, N));
                    k.Make(t, "Core", solid);
                    break;
                case "protein":
                    Coil(k, 0.85f, 0.17f, 3.2f, Hex("FF8FA8"), Hex("8F7BFF"));
                    k.Make(t, "Core", solid);
                    break;
                case "protocell":
                    MembraneBall(t, 1.9f, Hex("6BE8C8"), 0.16f);
                    for (int i = 0; i < 30; i++)
                    {
                        float a = Mathf.PI * 2f * i / 30f;
                        k.Ball(Mathf.Cos(a) * 1.9f, 0, Mathf.Sin(a) * 1.9f, 0.15f, Hex("FFD86B"));
                    }
                    k.Make(t, "Lipids", solid);
                    break;
                case "cell":
                    CellBody(t, 1.2f, Hex("5FE0B0"), Hex("A06BFF"), true);
                    break;
                case "colony":
                    for (int i = 0; i < 7; i++)
                    {
                        var c = new GameObject("Cell").transform;
                        c.SetParent(t, false);
                        float a = i * Mathf.PI / 3f;
                        c.localPosition = i == 6 ? V(0, 0.25f, 0) : V(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.98f;
                        CellBody(c, 0.66f, i % 2 == 0 ? Hex("5FE0B0") : Hex("7BE36B"), Hex("A06BFF"), false);
                    }
                    break;
            }
            return root;
        }

        static void Atoms(Kit k, params (Vector3 p, float r, Color c)[] atoms)
        {
            foreach (var a in atoms)
            {
                k.Ball(a.p, a.r, a.c);
                if (a.p != Vector3.zero) k.Loft(Kit.Plain(Hex("C9D4E6")), 8, new Ring(a.p * 0.1f, 0.09f), new Ring(a.p * 0.5f, 0.09f), new Ring(a.p * 0.95f, 0.09f));
            }
        }

        static void Coil(Kit k, float radius, float thick, float turns, Color a, Color b)
        {
            var rings = new Ring[(int)(turns * 8f) + 1];
            for (int i = 0; i < rings.Length; i++)
            {
                float f = i / (rings.Length - 1f), ang = f * turns * Mathf.PI * 2f;
                rings[i] = new Ring(V(Mathf.Cos(ang) * radius * 0.6f, Mathf.Sin(ang) * radius * 0.6f, (f - 0.5f) * radius * 2f), thick);
            }
            k.Loft((f, d) => Color.Lerp(a, b, f), 10, rings);
        }

        static void MembraneBall(Transform t, float r, Color c, float alpha, float wobble = 0.05f) =>
            Kit.Part(t, "Membrane", Kit.Sphere, Mats.Membrane(c, alpha, wobble), Vector3.zero, V(r, r * 0.8f, r));

        static void CellBody(Transform t, float r, Color skin, Color nucleus, bool organelles)
        {
            var k = new Kit().Ball(V(0.1f, -0.1f, 0) * r, r * 0.34f, nucleus);
            if (organelles)
                for (int i = 0; i < 3; i++)
                {
                    float a = i * 2.1f + 0.5f;
                    Mito(k, V(Mathf.Cos(a), -0.1f, Mathf.Sin(a)) * r * 0.62f, r * 0.22f, a * 60f);
                    k.Ball(V(Mathf.Cos(a + 1f), 0.1f, Mathf.Sin(a + 1f)) * r * 0.55f, r * 0.08f, Hex("5FE0D0"));
                }
            k.Make(t, "Inside", Mats.Solid(0.6f, 0.8f));
            MembraneBall(t, r, skin, 0.24f);
        }

        static void Mito(Kit k, Vector3 p, float r, float turn)
        {
            Vector3 d = Quaternion.Euler(0, turn, 0) * Vector3.forward * r;
            k.Loft((f, a) => Mathf.Repeat(f * 5f, 1f) < 0.4f ? Hex("FFC08A") : Hex("FF8A3D"), 12,
                new Ring(p - d, 0.02f), new Ring(p - d * 0.8f, r * 0.4f), new Ring(p, r * 0.5f), new Ring(p + d * 0.8f, r * 0.4f), new Ring(p + d, 0.02f));
        }

        // ------------------------------------------------------------ loose items

        static GameObject BuildItem(Item item, Transform shelf)
        {
            var root = Root(shelf);
            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);
            float r = item.radius;
            Color c = item.color;
            var k = new Kit();
            var mat = Mats.Solid(0.7f, 0.9f, item.Food ? 0.06f : 0.02f);
            switch (item.id)
            {
                case "water": Atoms(k, (Vector3.zero, 0.34f, O), (V(0.3f, 0, 0.24f), 0.2f, H), (V(-0.3f, 0, 0.24f), 0.2f, H)); break;
                case "methane": Atoms(k, (Vector3.zero, 0.34f, C), (V(0.36f, 0, 0.2f), 0.19f, H), (V(-0.36f, 0, 0.2f), 0.19f, H), (V(0, 0.1f, -0.4f), 0.19f, H), (V(0, 0.4f, 0.05f), 0.19f, H)); break;
                case "ammonia": Atoms(k, (Vector3.zero, 0.34f, N), (V(0.36f, 0, 0.2f), 0.19f, H), (V(-0.36f, 0, 0.2f), 0.19f, H), (V(0, 0, -0.4f), 0.19f, H)); break;
                case "cyanide": Atoms(k, (Vector3.zero, 0.3f, C), (V(0.46f, 0, 0), 0.29f, N), (V(-0.42f, 0, 0), 0.19f, H)); break;
                case "amine": Atoms(k, (Vector3.zero, 0.34f, N), (V(0.32f, 0, 0.24f), 0.2f, H), (V(-0.32f, 0, 0.24f), 0.2f, H)); break;
                case "carboxyl": Atoms(k, (Vector3.zero, 0.32f, C), (V(0.36f, 0, 0.26f), 0.28f, O), (V(-0.36f, 0, 0.26f), 0.28f, O), (V(-0.62f, 0, 0.05f), 0.17f, H)); break;
                case "side": Atoms(k, (Vector3.zero, 0.34f, c), (V(0.36f, 0, 0.2f), 0.19f, H), (V(-0.36f, 0, 0.2f), 0.19f, H), (V(0, 0, -0.4f), 0.19f, H)); break;
                case "gly": case "ala": case "ser": case "val":
                    k.Ball(Vector3.zero, 0.38f, c).Ball(0.12f, 0.28f, 0.24f, 0.18f, Color.Lerp(c, Color.white, 0.55f)); break;
                case "lipid":
                    k.Ball(0, 0, 0.32f, 0.24f, c);
                    k.Both(s => k.Loft(Kit.Plain(Hex("FFF1C2")), 8, R(0.09f * s, 0, 0.2f, 0.06f, 0.06f), R(0.14f * s, 0, -0.1f, 0.06f, 0.06f), R(0.08f * s, 0, -0.5f, 0.04f, 0.04f)));
                    break;
                case "protein": Coil(k, 0.45f, 0.11f, 2.2f, Hex("FF8FA8"), Hex("8F7BFF")); break;
                case "rna":
                    var strand = new Ring[9];
                    for (int i = 0; i < 9; i++)
                    {
                        float z = (i / 8f - 0.5f) * 1.1f;
                        strand[i] = R(Mathf.Sin(z * 6f) * 0.16f, 0, z, 0.06f, 0.06f);
                        if (i % 2 == 1) k.Ball(strand[i].p + V(0.16f, 0.05f, 0), 0.09f, i % 4 == 1 ? Hex("FFC24A") : Hex("FF7FB2"));
                    }
                    k.Loft(Kit.Plain(c), 8, strand);
                    break;
                case "nucleus":
                    k.Ball(Vector3.zero, 0.55f, c);
                    for (int i = 0; i < 9; i++) k.Ball(Quaternion.Euler(i * 47f, i * 80f, 0) * V(0, 0, 0.5f), 0.12f, Hex("D8B8FF"));
                    break;
                case "mito": Mito(k, Vector3.zero, 0.5f, 90f); break;
                case "ribo": k.Ball(0, 0, 0, 0.22f, c).Ball(0.08f, 0.16f, 0.06f, 0.15f, Hex("C8FFF6")); break;
                case "golgi":
                    for (int i = 0; i < 4; i++)
                        k.Loft(Kit.Plain(Color.Lerp(c, Hex("FFD0E4"), i / 3f)), 8, R(-0.4f + i * 0.05f, 0, -0.25f + i * 0.17f, 0.05f, 0.12f),
                            R(0, 0, -0.13f + i * 0.17f, 0.06f, 0.14f), R(0.4f - i * 0.05f, 0, -0.25f + i * 0.17f, 0.05f, 0.12f));
                    break;
                case "sister": CellBody(body, r, c, Hex("A06BFF"), false); break;
                case "nerve":
                    k.Ball(Vector3.zero, 0.28f, c);
                    for (int i = 0; i < 6; i++)
                    {
                        Vector3 d = Quaternion.Euler(0, i * 60f + (i % 2) * 14f, 0) * Vector3.forward;
                        k.Loft(Kit.Plain(c), 8, new Ring(d * 0.1f, 0.13f), new Ring(d * 0.36f + Vector3.up * 0.05f, 0.06f), new Ring(d * 0.66f, 0.03f));
                    }
                    break;
                case "muscle":
                    k.Loft((f, a) => Mathf.Repeat(f * 8f, 1f) < 0.35f ? Hex("FFB3A8") : c, 12, R(0, -0.62f, 0.03f), R(0, -0.3f, 0.2f), R(0, 0, 0.27f), R(0, 0.3f, 0.2f), R(0, 0.62f, 0.03f)); break;
                case "bone":
                    k.Loft(Kit.Plain(c), 10, R(0, -0.4f, 0.13f), R(0, 0, 0.1f), R(0, 0.4f, 0.13f));
                    k.Both(s => k.Ball(0.12f, 0, 0.45f * s, 0.17f, c).Ball(-0.12f, 0, 0.45f * s, 0.17f, c));
                    break;
                case "plankton":
                    k.Ball(Vector3.zero, 0.2f, c);
                    for (int i = 0; i < 7; i++)
                    {
                        Vector3 d = Quaternion.Euler(i * 40f, i * 51f, 0) * Vector3.forward;
                        k.Spike(d * 0.15f, d * 0.4f, 0.04f, Hex("E8FFF5"));
                    }
                    break;
                case "algae":
                    for (int i = 0; i < 5; i++)
                    {
                        Vector3 d = Quaternion.Euler(-25f, i * 72f, 0) * Vector3.forward;
                        k.Loft(Kit.Plain(Color.Lerp(c, Hex("B8F26B"), i * 0.15f)), 8, new Ring(Vector3.zero, 0.06f), new Ring(d * 0.25f, 0.11f), new Ring(d * 0.48f, 0.02f));
                    }
                    break;
                case "minnow":
                    k.Loft(Kit.Two(c, Color.white), 10, R(0, 0.36f, 0.02f), R(0, 0.2f, 0.09f), R(0, 0, 0.11f), R(0, -0.25f, 0.03f));
                    k.Fin(Hex("FFC24A"), 0.02f, V(0, 0, -0.2f), V(0, 0.16f, -0.42f), V(0, -0.16f, -0.42f)).Eyes(0.07f, 0.03f, 0.22f, 0.03f);
                    break;
                case "berry":
                    k.Ball(0, 0.16f, 0, 0.16f, c).Ball(0.2f, 0.13f, 0.08f, 0.13f, c).Ball(-0.1f, 0.13f, 0.2f, 0.13f, c);
                    k.Fin(Hex("58B947"), 0.02f, V(0, 0.3f, 0), V(0.2f, 0.36f, -0.12f), V(0.05f, 0.34f, -0.3f)); break;
                case "leaf":
                    for (int i = 0; i < 3; i++)
                    {
                        Quaternion q = Quaternion.Euler(0, i * 120f, 0);
                        k.Fin(c, Color.Lerp(c, Color.black, 0.15f), 0.02f, q * V(0, 0.06f, 0), q * V(0.14f, 0.2f, 0.2f), q * V(0, 0.16f, 0.46f), q * V(-0.14f, 0.2f, 0.2f));
                    }
                    break;
                case "bug":
                    k.Blob(V(0, 0.13f, -0.05f), V(0.15f, 0.12f, 0.2f), Kit.Bands(c, c, Hex("5A3412"), 5f)).Ball(0, 0.12f, 0.18f, 0.09f, Hex("5A3412"));
                    k.Both(s => { for (int i = -1; i <= 1; i++) k.Spike(V(0.1f * s, 0.12f, i * 0.1f), V(0.28f * s, 0, i * 0.16f), 0.02f, Hex("5A3412")); });
                    break;
                case "meat":
                    k.Blob(V(0, 0.14f, 0), V(0.22f, 0.15f, 0.27f), Kit.Two(c, Hex("FFB8A8")));
                    k.Loft(Kit.Plain(Hex("FFF6E8")), 8, R(0.14f, 0.2f, 0.05f), R(0.15f, 0.4f, 0.05f)).Ball(0.05f, 0.15f, 0.42f, 0.07f, Hex("FFF6E8")).Ball(-0.05f, 0.15f, 0.42f, 0.07f, Hex("FFF6E8"));
                    break;
                default: k.Ball(Vector3.zero, r, c); break;
            }
            if (item.id != "sister") k.Make(body, "Mesh", mat);
            if (item.symbol.Length > 0) Label(root.transform, item);
            return root;
        }

        static void Label(Transform parent, Item item)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;     // drawn on top of everything
            go.transform.rotation = Quaternion.Euler(CameraRig.Pitch, 0, 0);
            var tm = go.AddComponent<TextMesh>();
            tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.text = item.symbol;
            tm.fontStyle = FontStyle.Bold;
            tm.fontSize = 48;
            tm.characterSize = item.symbol.Length > 3 ? 0.055f : 0.075f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = item.id == "H" || item.id == "bone" || item.id == "lipid" || item.id == "nerve" ? Hex("22304A") : Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
        }

        // ------------------------------------------------------------ scenery

        static GameObject BuildProp(string kind, Transform shelf)
        {
            var root = Root(shelf);
            var k = new Kit();
            var rng = new System.Random(kind.GetHashCode() & 0xffff);
            float Rnd(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            string type = kind.TrimEnd('0', '1', '2', '3');
            Material mat = Mats.Scenery();
            switch (type)
            {
                case "bubble":
                    MembraneBall(root.transform, 1f, Hex("8FD8FF"), 0.03f, 0.03f);
                    return root;
                case "rock":
                    for (int i = 0; i < 3; i++)
                    {
                        float s = Rnd(0.35f, 0.9f);
                        Color g = Color.Lerp(Hex("6E7480"), Hex("9A9488"), Rnd(0, 1));
                        k.Blob(V(Rnd(-0.6f, 0.6f), s * 0.3f, Rnd(-0.6f, 0.6f)), V(s, s * Rnd(0.5f, 0.8f), s * 0.8f), Kit.Two(g, g * 0.7f), Quaternion.Euler(Rnd(-15, 15), Rnd(0, 90), 0), 7, 5);
                    }
                    break;
                case "kelp":
                    for (int i = 0; i < 4; i++)
                    {
                        float x = Rnd(-0.6f, 0.6f), z = Rnd(-0.6f, 0.6f), h = Rnd(1.4f, 3f);
                        Color g = Color.Lerp(Hex("2E8B57"), Hex("8FBF3F"), Rnd(0, 1));
                        k.Loft((f, d) => Color.Lerp(g * 0.6f, g, f), 6, R(x, 0, z, 0.05f, 0.09f), R(x + 0.15f, h * 0.35f, z, 0.05f, 0.2f), R(x - 0.12f, h * 0.7f, z + 0.1f, 0.04f, 0.17f), R(x + 0.1f, h, z + 0.2f, 0.01f, 0.02f));
                    }
                    break;
                case "coral":
                    Color col = Hex(new[] { "FF6F91", "FFA94D", "B57BFF", "4DD0C0" }[kind[kind.Length - 1] % 4]);
                    for (int i = 0; i < 8; i++)
                    {
                        Vector3 d = Quaternion.Euler(Rnd(-55f, -20f), i * 45f + Rnd(-15, 15), 0) * Vector3.forward * Rnd(0.8f, 1.4f);
                        k.Loft((f, a) => Color.Lerp(col * 0.7f, Color.Lerp(col, Color.white, 0.35f), f), 7, new Ring(d * 0.05f, 0.16f), new Ring(d * 0.55f, 0.12f), new Ring(d, 0.09f));
                        k.Ball(d, 0.11f, Color.Lerp(col, Color.white, 0.4f));
                    }
                    break;
                case "sponge":
                    for (int i = 0; i < 3; i++)
                    {
                        float x = Rnd(-0.5f, 0.5f), z = Rnd(-0.5f, 0.5f), h = Rnd(0.6f, 1.3f);
                        k.Loft((f, a) => f > 0.93f ? Hex("6B3A1E") : Color.Lerp(Hex("D98A3D"), Hex("FFD27A"), f), 10, R(x, 0, z, 0.16f, 0.16f), R(x, h * 0.6f, z, 0.24f, 0.24f), R(x, h, z, 0.27f, 0.27f));
                    }
                    break;
                case "tree":
                    k.Loft(Kit.Plain(Hex("7A5638")), 8, R(0, 0, 0, 0.3f, 0.3f), R(0.05f, 1.2f, 0, 0.2f, 0.2f), R(0, 2.6f, 0, 0.14f, 0.14f));
                    for (int i = 0; i < 6; i++)
                    {
                        Color g = Color.Lerp(Hex("3E8E41"), Hex("8CC152"), Rnd(0, 1));
                        Vector3 p = i == 0 ? V(0, 3.4f, 0) : V(Mathf.Cos(i * 1.257f) * 0.85f, 2.75f + Rnd(-0.2f, 0.3f), Mathf.Sin(i * 1.257f) * 0.85f);
                        k.Blob(p, V(1f, 0.8f, 1f) * Rnd(0.75f, 1.05f), Kit.Two(g, g * 0.6f), null, 9, 6);
                    }
                    break;
                case "palm":
                    k.Loft((f, d) => Mathf.Repeat(f * 9f, 1f) < 0.3f ? Hex("6E4E30") : Hex("937048"), 8, R(0, 0, 0, 0.24f, 0.24f), R(0.15f, 1.6f, 0, 0.17f, 0.17f), R(0.45f, 3.1f, 0, 0.13f, 0.13f));
                    for (int i = 0; i < 9; i++)
                    {
                        Quaternion q = Quaternion.Euler(0, i * 40f, 0);
                        Vector3 b = V(0.45f, 3.1f, 0);
                        k.Fin(Hex("5FAE45"), Hex("3F8A3A"), 0.05f, b, b + q * V(0.28f, 0.42f, 0.8f), b + q * V(0, -0.1f, 1.9f), b + q * V(-0.28f, 0.42f, 0.8f));
                    }
                    break;
                case "pine":
                    k.Loft(Kit.Plain(Hex("6B4A30")), 8, R(0, 0, 0, 0.22f, 0.22f), R(0, 1f, 0, 0.16f, 0.16f));
                    for (int i = 0; i < 4; i++)
                        k.Loft((f, d) => Color.Lerp(Hex("1F6B45"), Hex("3F9A58"), f), 9, R(0, 0.7f + i * 0.75f, 0, 1.15f - i * 0.24f, 1.15f - i * 0.24f), R(0, 1.2f + i * 0.75f, 0, 0.62f - i * 0.13f, 0.62f - i * 0.13f), R(0, 1.9f + i * 0.75f, 0, 0.03f, 0.03f));
                    break;
                case "fern":
                    for (int i = 0; i < 8; i++)
                    {
                        Quaternion q = Quaternion.Euler(0, i * 45f + Rnd(-10, 10), 0);
                        float l = Rnd(0.6f, 0.95f);
                        k.Fin(Hex("6BBF4B"), Hex("3F8F3A"), 0.02f, V(0, 0.05f, 0), q * V(0.13f, 0.42f, l * 0.5f), q * V(0, 0.28f, l), q * V(-0.13f, 0.42f, l * 0.5f));
                    }
                    break;
                case "grass":
                    for (int i = 0; i < 12; i++)
                    {
                        float x = Rnd(-0.6f, 0.6f), z = Rnd(-0.6f, 0.6f);
                        k.Spike(V(x, 0, z), V(x + Rnd(-0.2f, 0.2f), Rnd(0.25f, 0.5f), z + Rnd(-0.2f, 0.2f)), 0.05f, Color.Lerp(Hex("6BAF3F"), Hex("B6D957"), Rnd(0, 1)));
                    }
                    break;
                case "flower":
                    for (int i = 0; i < 4; i++)
                    {
                        float x = Rnd(-0.5f, 0.5f), z = Rnd(-0.5f, 0.5f), h = Rnd(0.25f, 0.45f);
                        k.Spike(V(x, 0, z), V(x, h, z), 0.03f, Hex("5FAE45"));
                        Color p = Hex(new[] { "FF7FB2", "FFFFFF", "FFD84D", "B98BFF" }[(kind[kind.Length - 1] + i) % 4]);
                        for (int j = 0; j < 5; j++) k.Ball(V(x + Mathf.Cos(j * 1.257f) * 0.08f, h, z + Mathf.Sin(j * 1.257f) * 0.08f), 0.055f, p);
                        k.Ball(V(x, h + 0.03f, z), 0.045f, Hex("FFC24A"));
                    }
                    break;
            }
            k.Make(root.transform, "Mesh", mat);
            return root;
        }
    }
}
