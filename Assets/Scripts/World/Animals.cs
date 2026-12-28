using UnityEngine;

namespace Evo
{
    /// <summary>The animal half of Models: a few adjustable body plans that cover every species.</summary>
    public static partial class Models
    {
        static readonly Color Bone = Hex("FFF6E0"), Dark = Hex("22252E");

        class FishPlan
        {
            public string top = "5B8FC9", belly = "EAF4FF", fin = "3F6FA8", band;
            public float w = 0.09f, h = 0.12f;          // half width and height, for a length of 1
            public float tail = 0.17f, lower = 0.75f, dorsal = 0.12f, pectoral = 0.17f;
            public float blunt, beak;                   // round forehead; dolphin snout
            public bool whale, lobes, teeth, patches, noFins;
            public float eye = 0.018f;
        }

        class WalkPlan
        {
            public string top = "8C6B4A", belly = "E8D3B0", band;
            public float w = 0.17f, h = 0.19f;          // half size of the trunk, which is about 0.8 long
            public float leg = 0.32f, legR = 0.055f, front = 1f, sprawl;
            public float neck = 0.2f, neckUp = 35f, neckR = 0.09f;
            public float head = 0.13f, snout = 1f;
            public float tail = 0.45f, tailR = 0.05f, tailUp;
            public bool ears, bigEars, tusks, trunk, frill, sabers, shaggy, face;
            public int horns;
            public float bands = 14f;
        }

        static GameObject Animal(Form f, Transform shelf)
        {
            var root = Root(shelf);
            var pivot = new GameObject("Pivot").transform;
            pivot.SetParent(root.transform, false);
            var rig = root.AddComponent<Rig>();
            rig.bodyPivot = pivot;
            switch (f.id)
            {
                case "worm": Worm(rig, pivot); break;
                case "jelly": Jelly(rig, pivot, Hex("FF9AD5"), Hex("FFD6F0"), 10, 1.1f); break;
                case "lionmane": Jelly(rig, pivot, Hex("FF7A3D"), Hex("FFC98A"), 26, 1.7f); break;
                case "nautiloid": Squid(rig, pivot, Hex("F2E3C6"), Hex("C4552D"), true); break;
                case "squid": Squid(rig, pivot, Hex("F28A7A"), Hex("FFD0C4"), false); break;
                case "kraken": Squid(rig, pivot, Hex("A8283C"), Hex("E8788A"), false); break;

                case "jawless": Fish(rig, pivot, new FishPlan { top = "8A9A6B", belly = "D9DFB8", fin = "6F7F52", w = 0.085f, h = 0.09f, tail = 0.13f, dorsal = 0.05f, noFins = true, blunt = 0.5f }); break;
                case "rayfin": Fish(rig, pivot, new FishPlan { top = "FF9A3D", belly = "FFF0C9", fin = "FFD04D", band = "E0642B", h = 0.16f, w = 0.085f, tail = 0.19f, lower = 1f, dorsal = 0.13f, eye = 0.028f }); break;
                case "lobefin": Fish(rig, pivot, new FishPlan { top = "5F7F6B", belly = "CFE0C0", fin = "4A6656", h = 0.12f, w = 0.1f, tail = 0.13f, lower = 1f, dorsal = 0.07f, lobes = true, eye = 0.022f }); break;
                case "shark": Fish(rig, pivot, new FishPlan { top = "7F93A6", belly = "F2F6FA", fin = "66798C", dorsal = 0.13f, tail = 0.2f, lower = 0.5f, pectoral = 0.21f, teeth = true }); break;
                case "greatwhite": Fish(rig, pivot, new FishPlan { top = "56687A", belly = "FFFFFF", fin = "46566A", w = 0.115f, h = 0.13f, dorsal = 0.14f, tail = 0.2f, lower = 0.8f, pectoral = 0.22f, teeth = true }); break;
                case "megalodon": Fish(rig, pivot, new FishPlan { top = "3E4A5C", belly = "D8DEE6", fin = "303B4C", w = 0.14f, h = 0.15f, dorsal = 0.15f, tail = 0.21f, lower = 0.85f, pectoral = 0.24f, teeth = true, blunt = 0.35f, eye = 0.012f }); break;
                case "leeds": Fish(rig, pivot, new FishPlan { top = "3F7F9C", belly = "D6F0E8", fin = "2F6680", band = "68B4C4", w = 0.12f, h = 0.15f, blunt = 0.7f, tail = 0.22f, lower = 1f, pectoral = 0.25f, eye = 0.014f }); break;
                case "dolphin": Fish(rig, pivot, new FishPlan { top = "6E8FB5", belly = "F4F8FC", fin = "587AA0", h = 0.105f, whale = true, beak = 0.09f, blunt = 0.4f, dorsal = 0.1f, tail = 0.14f, pectoral = 0.15f }); break;
                case "orca": Fish(rig, pivot, new FishPlan { top = "1B1F28", belly = "FFFFFF", fin = "14171E", w = 0.115f, h = 0.125f, whale = true, blunt = 0.6f, dorsal = 0.2f, tail = 0.15f, pectoral = 0.17f, patches = true, eye = 0.012f }); break;
                case "whale": Fish(rig, pivot, new FishPlan { top = "4F77A0", belly = "C9DCE8", fin = "3F6388", w = 0.1f, h = 0.095f, whale = true, blunt = 0.85f, dorsal = 0.03f, tail = 0.15f, pectoral = 0.16f, eye = 0.008f }); break;

                case "amphibian": Walker(rig, pivot, new WalkPlan { top = "5E9A5A", belly = "E6E08A", w = 0.15f, h = 0.1f, leg = 0.15f, sprawl = 0.16f, neck = 0.05f, neckUp = 5f, neckR = 0.12f, head = 0.17f, snout = 0.75f, tail = 0.75f, tailR = 0.07f, legR = 0.04f }); break;
                case "reptile": Walker(rig, pivot, new WalkPlan { top = "A87F3F", belly = "F0DDA8", band = "6E4F24", w = 0.13f, h = 0.1f, leg = 0.17f, sprawl = 0.15f, neck = 0.12f, neckUp = 15f, neckR = 0.08f, head = 0.12f, snout = 1.2f, tail = 1f, tailR = 0.065f, legR = 0.035f }); break;
                case "plateo": Walker(rig, pivot, new WalkPlan { top = "7FA35B", belly = "E4E8B8", band = "5F8244", leg = 0.36f, front = 0.85f, neck = 0.55f, neckUp = 48f, neckR = 0.07f, head = 0.09f, tail = 0.95f, tailR = 0.08f, legR = 0.065f }); break;
                case "brachio": Walker(rig, pivot, new WalkPlan { top = "6F8FA8", belly = "DCE4DC", band = "5B7890", w = 0.24f, h = 0.26f, leg = 0.55f, front = 1.12f, neck = 1.15f, neckUp = 60f, neckR = 0.1f, head = 0.115f, tail = 1.1f, tailR = 0.11f, tailUp = -12f, legR = 0.09f, bands = 20f }); break;
                case "protocera": Walker(rig, pivot, new WalkPlan { top = "C98F55", belly = "F2DDB4", leg = 0.24f, neck = 0.08f, neckUp = 15f, neckR = 0.12f, head = 0.17f, frill = true, tail = 0.55f, tailR = 0.07f, legR = 0.06f }); break;
                case "trike": Walker(rig, pivot, new WalkPlan { top = "7C8F5A", belly = "E0DDB0", band = "62744A", w = 0.23f, h = 0.24f, leg = 0.3f, neck = 0.1f, neckUp = 5f, neckR = 0.16f, head = 0.21f, frill = true, horns = 3, tail = 0.55f, tailR = 0.09f, legR = 0.085f }); break;
                case "mammal": Walker(rig, pivot, new WalkPlan { top = "8E7560", belly = "E9D8C4", w = 0.16f, h = 0.17f, leg = 0.14f, neck = 0.08f, neckUp = 10f, neckR = 0.12f, head = 0.14f, snout = 1.35f, ears = true, tail = 0.7f, tailR = 0.025f, tailUp = 10f, legR = 0.035f }); break;
                case "wolf": Walker(rig, pivot, new WalkPlan { top = "6C7480", belly = "E2E4E6", w = 0.13f, h = 0.17f, leg = 0.34f, neck = 0.2f, neckUp = 38f, neckR = 0.105f, head = 0.125f, snout = 1.45f, ears = true, tail = 0.4f, tailR = 0.06f, tailUp = -18f, legR = 0.042f }); break;
                case "sabertooth": Walker(rig, pivot, new WalkPlan { top = "D39A52", belly = "F8E6C4", band = "9C6A30", w = 0.16f, h = 0.19f, leg = 0.3f, neck = 0.16f, neckUp = 30f, neckR = 0.13f, head = 0.16f, snout = 0.95f, ears = true, sabers = true, tail = 0.24f, tailR = 0.04f, legR = 0.06f }); break;
                case "hoofed": Walker(rig, pivot, new WalkPlan { top = "8C7F78", belly = "C4B8AE", w = 0.19f, h = 0.2f, leg = 0.24f, neck = 0.1f, neckUp = 15f, neckR = 0.13f, head = 0.16f, trunk = true, ears = true, tail = 0.22f, tailR = 0.02f, tailUp = -50f, legR = 0.065f }); break;
                case "mammoth": Walker(rig, pivot, new WalkPlan { top = "7A4E2F", belly = "5C3820", w = 0.23f, h = 0.28f, leg = 0.38f, front = 1.1f, neck = 0.14f, neckUp = 40f, neckR = 0.17f, head = 0.21f, trunk = true, tusks = true, bigEars = true, shaggy = true, tail = 0.25f, tailR = 0.025f, tailUp = -60f, legR = 0.095f }); break;
                case "monkey": Walker(rig, pivot, new WalkPlan { top = "9A6A3C", belly = "F0D2A4", w = 0.13f, h = 0.14f, leg = 0.32f, front = 1.1f, neck = 0.1f, neckUp = 55f, neckR = 0.08f, head = 0.15f, face = true, tail = 0.95f, tailR = 0.028f, tailUp = 45f, legR = 0.038f }); break;
                case "ape": Walker(rig, pivot, new WalkPlan { top = "3A3A44", belly = "6A6470", w = 0.21f, h = 0.2f, leg = 0.32f, front = 1.55f, neck = 0.1f, neckUp = 45f, neckR = 0.14f, head = 0.18f, face = true, tail = 0f, legR = 0.07f }); break;

                case "raptor": Biped(rig, pivot, Hex("B5643C"), Hex("F2DDB8"), Hex("4E8FA8"), 0.85f, true); break;
                case "trex": Biped(rig, pivot, Hex("6B5A3E"), Hex("DCCB9C"), Hex("463A28"), 1.35f, false); break;
                case "bird": Bird(rig, pivot, Hex("4E7FA8"), Hex("E8E2D0"), Hex("2F4F78"), 0.62f, false); break;
                case "eagle": Bird(rig, pivot, Hex("5A3E28"), Hex("FFFFFF"), Hex("3E2A1A"), 1.05f, true); break;
                case "human": Human(rig, pivot); break;
            }
            Fit(pivot, f.realm == Realm.Land);
            return root;
        }

        /// <summary>Scales the body so that its longest side is 1, and centres it.</summary>
        static void Fit(Transform pivot, bool walks)
        {
            Bounds b = default;
            bool any = false;
            foreach (var mf in pivot.GetComponentsInChildren<MeshFilter>(true))
            {
                var m = mf.sharedMesh.bounds;
                // Prototypes are only moved and scaled, never rotated, so corners are enough.
                Vector3 off = Vector3.zero;
                for (var t = mf.transform; t != pivot; t = t.parent) off = t.localPosition + Vector3.Scale(t.localScale, off);
                var w = new Bounds(off + Vector3.Scale(m.center, mf.transform.localScale), Vector3.Scale(m.size, mf.transform.localScale));
                if (any) b.Encapsulate(w); else b = w;
                any = true;
            }
            float k = 1f / Mathf.Max(b.size.z, b.size.y);
            pivot.localScale = Vector3.one * k;
            pivot.localPosition = V(0, walks ? 0 : -b.center.y * k, -b.center.z * k);
        }

        static Transform Joint(Transform parent, Vector3 at, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = at;
            return t;
        }

        static Material Skin => Mats.Solid(0.3f, 0.55f);

        // ------------------------------------------------------------ swimmers

        static void Worm(Rig rig, Transform p)
        {
            var k = new Kit();
            Color a = Hex("FF9C8A"), b = Hex("FFE0C8");
            k.Loft((f, d) => Color.Lerp(Mathf.Repeat(f * 14f, 1f) < 0.3f ? Hex("D96A5E") : a, b, Mathf.Clamp01(-d.y)), 14,
                R(0, 0.5f, 0.03f), R(0, 0.44f, 0.075f), R(0, 0.3f, 0.085f), R(0, 0.05f, 0.08f), R(0, -0.25f, 0.06f), R(0, -0.5f, 0.012f));
            k.Eyes(0.055f, 0.05f, 0.42f, 0.024f);
            k.Both(s => k.Spike(V(0.03f * s, 0.05f, 0.47f), V(0.09f * s, 0.1f, 0.6f), 0.012f, a));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0.13f;
            rig.waves = 9f;
        }

        static void Jelly(Rig rig, Transform p, Color skin, Color light, int arms, float reach)
        {
            // The bell opens backwards; it leads the way and the arms trail behind.
            var bell = Joint(p, V(0, 0, 0.1f), "Bell");
            rig.bell = bell;
            var dome = new Kit().Loft(Kit.Plain(Color.white), 24, R(0, 0.3f, 0.02f), R(0, 0.27f, 0.15f), R(0, 0.17f, 0.27f), R(0, 0.02f, 0.33f), R(0, -0.1f, 0.32f), R(0, -0.04f, 0.26f));
            dome.Make(bell, "Dome", Mats.Membrane(skin, 0.42f, 0.02f));
            var inside = new Kit();
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2f + 0.78f;
                inside.Ball(Mathf.Cos(a) * 0.12f, Mathf.Sin(a) * 0.12f, 0.1f, 0.075f, light);
            }
            inside.Make(bell, "Inside", Mats.Solid(0.4f, 0.8f, 0.08f));

            var k = new Kit();
            var rng = new System.Random(arms);
            for (int i = 0; i < arms; i++)
            {
                bool frill = i % 4 == 0;
                float a = i * Mathf.PI * 2f / arms, r = frill ? 0.09f : 0.27f, l = reach * (0.55f + (float)rng.NextDouble() * 0.45f) * (frill ? 0.7f : 1f);
                float x = Mathf.Cos(a) * r, y = Mathf.Sin(a) * r, wob = (float)rng.NextDouble() * 0.12f - 0.06f, th = frill ? 0.035f : 0.012f;
                k.Loft((f, d) => Color.Lerp(light, skin, f), 6, R(x, y, 0.02f, th, th), R(x + wob, y, -l * 0.35f, th * 1.2f, th), R(x - wob, y * 0.9f, -l * 0.7f, th * 0.8f, th * 0.8f), R(x + wob, y * 0.8f, -l, 0.003f, 0.003f));
            }
            rig.body = k.Make(p, "Arms", Mats.Solid(0.4f, 0.8f, 0.05f)).GetComponent<Renderer>();
            rig.bend = 0.1f;
            rig.waves = 5f;
            rig.headZ = 0f;
            rig.invLength = 1f / reach;
        }

        /// <summary>Arms point forward, towards the prey; the mantle or shell is behind.</summary>
        static void Squid(Rig rig, Transform p, Color skin, Color light, bool shell)
        {
            var k = new Kit();
            if (shell)
                k.Loft((f, d) => Mathf.Repeat(f * 9f + d.y * 0.25f, 1f) < 0.4f ? light : skin, 16, R(0, 0.04f, 0.13f), R(0, -0.1f, 0.115f), R(0, -0.4f, 0.06f), R(0, -0.7f, 0.004f));
            else
            {
                k.Loft(Kit.Two(skin, light), 16, R(0, 0.06f, 0.09f), R(0, 0f, 0.115f), R(0, -0.2f, 0.12f), R(0, -0.42f, 0.075f), R(0, -0.62f, 0.006f));
                k.Both(s => k.Fin(skin, light, 0.02f, V(0, 0, -0.62f), V(0.27f * s, 0, -0.42f), V(0.05f * s, 0, -0.26f)));
            }
            Color head = shell ? Hex("E8A080") : skin, tip = shell ? Hex("FFD8C0") : light;
            k.Blob(V(0, 0, 0.1f), V(0.09f, 0.085f, 0.1f), Kit.Two(head, tip)).Eyes(0.085f, 0.03f, 0.12f, 0.032f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f + 0.4f, x = Mathf.Cos(a), y = Mathf.Sin(a);
                k.Loft((f, d) => Color.Lerp(head, tip, f), 7, R(x * 0.05f, y * 0.05f, 0.16f, 0.028f, 0.028f), R(x * 0.09f, y * 0.08f, 0.32f, 0.022f, 0.022f), R(x * 0.06f, y * 0.06f, 0.52f, 0.004f, 0.004f));
            }
            if (!shell)
                k.Both(s => k.Loft(Kit.Plain(tip), 7, R(0.03f * s, 0, 0.16f, 0.014f, 0.014f), R(0.12f * s, 0, 0.5f, 0.012f, 0.012f), R(0.07f * s, 0, 0.72f, 0.03f, 0.016f), R(0.05f * s, 0, 0.82f, 0.004f, 0.004f)));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0.07f;
            rig.waves = 8f;
            rig.headZ = 0.12f;
            rig.invLength = -1.6f;      // the wave runs through the arms in front
        }

        static void Fish(Rig rig, Transform p, FishPlan s)
        {
            var k = new Kit();
            Color top = Hex(s.top), belly = Hex(s.belly), fin = Hex(s.fin);
            var paint = s.band != null ? Kit.Bands(top, belly, Hex(s.band), 7f) : Kit.Two(top, belly);
            float w = s.w, h = s.h, b = s.blunt;
            Ring Body(float z, float k0) => R(0, (1f - k0) * -h * 0.08f, z, w * k0, h * k0);
            k.Loft(paint, 18, Body(0.5f, 0.06f + 0.22f * b), Body(0.46f, 0.32f + 0.35f * b), Body(0.37f, 0.66f + 0.25f * b), Body(0.22f, 0.93f + 0.07f * b),
                Body(0.06f, 1f), Body(-0.12f, 0.84f), Body(-0.27f, 0.5f), Body(-0.37f, 0.26f), Body(-0.44f, 0.12f));
            if (s.beak > 0f)
                k.Loft(Kit.Two(top, belly), 12, R(0, -0.025f, 0.42f, 0.045f, 0.035f), R(0, -0.028f, 0.5f, 0.03f, 0.022f), R(0, -0.028f, 0.5f + s.beak, 0.016f, 0.012f));
            k.Eyes(w * (0.72f + 0.2f * b), h * 0.12f, 0.37f, s.eye);

            // Tail: upright on fish, flat on whales.
            float z0 = -0.41f, z1 = -0.41f - s.tail * 0.95f;
            if (s.whale)
                k.Both(d => k.Fin(fin, 0.012f, V(0, 0, z0), V(s.tail * 0.55f * d, 0, z0 - s.tail * 0.4f), V(s.tail * 1.05f * d, 0, z1), V(0, 0, z0 - s.tail * 0.5f)));
            else
            {
                k.Fin(fin, 0.012f, V(0, 0, z0), V(0, s.tail * 0.6f, z0 - s.tail * 0.5f), V(0, s.tail, z1), V(0, 0, z0 - s.tail * 0.45f));
                k.Fin(fin, 0.012f, V(0, 0, z0), V(0, -s.tail * 0.6f * s.lower, z0 - s.tail * 0.5f), V(0, -s.tail * s.lower, z1), V(0, 0, z0 - s.tail * 0.45f));
            }
            k.Fin(fin, 0.014f, V(0, h * 0.85f, 0.14f), V(0, h * 0.9f + s.dorsal, -0.03f), V(0, h * 0.95f + s.dorsal * 0.35f, -0.05f), V(0, h * 0.7f, -0.1f));
            if (s.lobes)
                for (int i = 0; i < 2; i++)
                {
                    float z = i == 0 ? 0.2f : -0.2f;
                    k.Both(d =>
                    {
                        k.Loft(Kit.Two(top, belly), 9, R(w * 0.6f * d, -h * 0.4f, z, 0.03f, 0.04f), R((w + 0.05f) * d, -h * 0.7f, z - 0.03f, 0.03f, 0.03f), R((w + 0.1f) * d, -h * 0.8f, z - 0.07f, 0.01f, 0.01f));
                        k.Fin(fin, 0.01f, V((w + 0.04f) * d, -h * 0.7f, z), V((w + 0.17f) * d, -h * 0.8f, z - 0.05f), V((w + 0.13f) * d, -h * 0.8f, z - 0.16f), V((w + 0.04f) * d, -h * 0.7f, z - 0.1f));
                    });
                }
            else if (!s.noFins)
            {
                k.Both(d => k.Fin(fin, 0.012f, V(w * 0.7f * d, -h * 0.35f, 0.2f), V((w + s.pectoral * 0.9f) * d, -h * 0.6f, 0.05f), V((w + s.pectoral) * d, -h * 0.6f, -0.02f), V(w * 0.7f * d, -h * 0.4f, 0.08f)));
                if (!s.whale) k.Both(d => k.Fin(fin, 0.01f, V(w * 0.4f * d, -h * 0.55f, -0.16f), V((w + 0.03f) * d, -h * 0.8f, -0.24f), V(w * 0.3f * d, -h * 0.5f, -0.25f)));
            }
            if (s.teeth)
                for (int i = 0; i < 7; i++)
                {
                    float a = (i - 3) / 3f;
                    k.Spike(V(a * w * 0.42f, -h * 0.3f, 0.465f - Mathf.Abs(a) * 0.05f), V(a * w * 0.42f, -h * 0.3f - 0.026f, 0.47f - Mathf.Abs(a) * 0.05f), 0.007f, Color.white);
                }
            if (s.patches) k.Both(d => k.Blob(V(w * 0.8f * d, h * 0.38f, 0.29f), V(0.018f, 0.022f, 0.045f), Kit.Plain(Color.white)));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.vertical = s.whale;
            rig.bend = s.whale ? 0.07f : 0.09f;
            rig.waves = s.whale ? 4.5f : 6.5f;
        }

        // ------------------------------------------------------------ walkers

        static void Leg(Rig rig, Transform p, Vector3 hip, float length, float r, float sprawl, float bendZ, float phase, Kit.Paint paint, float foot = 1.5f)
        {
            var j = Joint(p, hip, "Leg");
            float s = Mathf.Sign(hip.x);
            var k = new Kit();
            k.Loft(paint, 10, R(0, 0.04f, 0, r * 0.9f, r * 1.2f), R(sprawl * 0.8f * s, -length * 0.42f, bendZ, r * 0.95f, r), R(sprawl * s, -length * 0.8f, -bendZ * 0.4f, r * 0.62f, r * 0.62f), R(sprawl * s, -length + r * 0.3f, 0, r * 0.7f, r * 0.7f));
            k.Blob(V(sprawl * s, -length + r * 0.45f, r * 0.45f), V(r * 0.95f, r * 0.45f, r * foot), paint, null, 10, 6);
            k.Make(j, "Mesh", Skin);
            rig.legs.Add(j);
            rig.legPhase.Add(phase);
        }

        static void Walker(Rig rig, Transform p, WalkPlan s)
        {
            Color top = Hex(s.top), belly = Hex(s.belly);
            var paint = s.band != null ? Kit.Bands(top, belly, Hex(s.band), s.bands) : Kit.Two(top, belly);
            float frontLeg = s.leg * s.front, yb = s.leg + s.h * 0.55f, yf = frontLeg + s.h * 0.55f;
            Vector3 dir = Quaternion.Euler(-s.neckUp, 0, 0) * Vector3.forward;
            Vector3 neckBase = V(0, yf + s.h * 0.25f, 0.4f), neckTop = neckBase + dir * s.neck;
            Vector3 tdir = Quaternion.Euler(s.tailUp, 0, 0) * Vector3.back;
            Vector3 tailBase = V(0, yb + s.h * 0.25f, -0.46f);

            var k = new Kit();
            k.Loft(paint, 18,
                new Ring(neckTop, s.neckR * 0.85f), new Ring(Vector3.Lerp(neckBase, neckTop, 0.5f), s.neckR),
                R(0, yf + s.h * 0.08f, 0.33f, s.w * 0.82f, s.h * 0.88f), R(0, (yf + yb) * 0.5f, 0.02f, s.w, s.h), R(0, yb, -0.3f, s.w * 0.9f, s.h * 0.92f),
                new Ring(tailBase, Mathf.Max(s.tailR * 1.3f, 0.03f)), new Ring(tailBase + tdir * (s.tail * 0.5f + 0.02f), s.tailR * 0.75f + 0.002f), new Ring(tailBase + tdir * (s.tail + 0.04f), 0.006f));
            if (s.shaggy)       // hanging coat and a high shoulder hump
            {
                k.Blob(V(0, yf + s.h * 0.75f, 0.24f), V(s.w * 0.75f, s.h * 0.6f, 0.22f), Kit.Plain(top));
                for (int i = 0; i < 9; i++) k.Both(d => k.Spike(V(s.w * 0.86f * d, yb - s.h * 0.1f, 0.36f - i * 0.09f), V(s.w * 0.9f * d, s.leg * 0.42f, 0.34f - i * 0.09f), 0.06f, belly));
            }
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0.06f + s.sprawl * 0.5f;
            rig.waves = 5f;
            rig.headZ = s.sprawl > 0f ? 0.35f : -0.35f;     // sprawlers bend the whole body, others only wag the tail
            rig.invLength = 1f / (0.2f + s.tail);
            rig.swing = s.sprawl > 0f ? 34f : 27f;

            var legPaint = Kit.Plain(Color.Lerp(top, belly, 0.12f));
            float x = s.w * 0.68f;
            Leg(rig, p, V(-x, frontLeg, 0.3f), frontLeg, s.legR, s.sprawl, -s.legR * 0.3f, 0f, legPaint);
            Leg(rig, p, V(x, frontLeg, 0.3f), frontLeg, s.legR, s.sprawl, -s.legR * 0.3f, 0.5f, legPaint);
            Leg(rig, p, V(-x, s.leg, -0.3f), s.leg, s.legR * 1.1f, s.sprawl, s.legR * 0.6f, 0.5f, legPaint);
            Leg(rig, p, V(x, s.leg, -0.3f), s.leg, s.legR * 1.1f, s.sprawl, s.legR * 0.6f, 0f, legPaint);
            rig.head = Head(p, neckTop, s, top, belly);
        }

        static Transform Head(Transform p, Vector3 at, WalkPlan s, Color top, Color belly)
        {
            var j = Joint(p, at, "Head");
            var k = new Kit();
            float h = s.head, l = h * 0.95f * s.snout;
            if (s.face)     // apes and monkeys: round skull, flat face
            {
                k.Blob(V(0, h * 0.25f, h * 0.15f), V(h * 0.62f, h * 0.66f, h * 0.62f), Kit.Plain(top));
                k.Blob(V(0, h * 0.05f, h * 0.55f), V(h * 0.44f, h * 0.36f, h * 0.32f), Kit.Plain(belly));
                k.Eyes(h * 0.22f, h * 0.36f, h * 0.66f, h * 0.11f);
                k.Both(d => k.Ball(h * 0.64f * d, h * 0.25f, h * 0.1f, h * 0.19f, belly));
            }
            else
            {
                k.Loft(Kit.Two(top, belly), 16, R(0, h * 0.02f, -h * 0.45f, h * 0.32f, h * 0.34f), R(0, h * 0.12f, 0, h * 0.5f, h * 0.52f), R(0, h * 0.02f, h * 0.4f, h * 0.42f, h * 0.4f),
                    R(0, -h * 0.08f, h * 0.3f + l * 0.6f, h * 0.29f, h * 0.25f), R(0, -h * 0.1f, h * 0.3f + l, h * 0.1f, h * 0.1f));
                k.Eyes(h * 0.4f, h * 0.27f, h * 0.3f, h * 0.1f);
                if (!s.trunk) k.Both(d => k.Ball(h * 0.08f * d, -h * 0.02f, h * 0.28f + l, h * 0.04f, Dark));
            }
            if (s.ears) k.Both(d => k.Fin(top, Hex("E8A898"), h * 0.05f, V(h * 0.2f * d, h * 0.5f, 0), V(h * 0.42f * d, h * 1.08f, -h * 0.05f), V(h * 0.5f * d, h * 0.36f, -h * 0.05f)));
            if (s.bigEars) k.Both(d => k.Fin(top, h * 0.05f, V(h * 0.42f * d, h * 0.5f, -h * 0.1f), V(h * 1.02f * d, h * 0.5f, -h * 0.35f), V(h * 0.98f * d, -h * 0.25f, -h * 0.3f), V(h * 0.45f * d, -h * 0.1f, -h * 0.1f)));
            if (s.trunk)
            {
                float len = s.tusks ? 1.75f : 0.8f;
                k.Loft((f, d) => Mathf.Repeat(f * 11f, 1f) < 0.25f ? top * 0.82f : top, 10, R(0, -h * 0.1f, h * 0.75f, h * 0.24f, h * 0.24f), R(0, -h * 0.45f * len, h * 1.15f, h * 0.17f, h * 0.17f),
                    R(0, -h * 0.95f * len, h * 1.15f, h * 0.13f, h * 0.13f), R(0, -h * 1.1f * len, h * 1.4f, h * 0.1f, h * 0.1f));
            }
            if (s.tusks) k.Both(d => k.Loft(Kit.Plain(Bone), 9, R(h * 0.25f * d, -h * 0.2f, h * 0.6f, h * 0.09f, h * 0.09f), R(h * 0.5f * d, -h * 0.75f, h * 1.1f, h * 0.085f, h * 0.085f), R(h * 0.5f * d, -h * 0.75f, h * 1.75f, h * 0.065f, h * 0.065f), R(h * 0.22f * d, -h * 0.3f, h * 2.1f, 0.003f, 0.003f)));
            if (s.sabers) k.Both(d => k.Spike(V(h * 0.17f * d, -h * 0.15f, h * 0.9f), V(h * 0.17f * d, -h * 0.78f, h * 0.82f), h * 0.07f, Color.white, V(0, 0, h * 0.06f)));
            if (s.frill)
            {
                var fan = new Vector3[11];
                fan[0] = V(0, h * 0.1f, -h * 0.05f);
                for (int i = 0; i < 10; i++)
                {
                    float a = Mathf.Lerp(-20f, 200f, i / 9f) * Mathf.Deg2Rad;
                    fan[i + 1] = V(Mathf.Cos(a) * h * 0.95f, h * 0.15f + Mathf.Sin(a) * h * 0.95f, -h * 0.42f);
                    if (s.horns > 0) k.Spike(fan[i + 1] * 0.96f, fan[i + 1] * 1.08f, h * 0.06f, Bone);
                }
                k.Fin(top, Hex("E0784A"), h * 0.07f, fan);
                k.Spike(V(0, -h * 0.05f, h * 1.1f), V(0, -h * 0.32f, h * 1.32f), h * 0.13f, Hex("5C4A34"));     // beak
            }
            if (s.horns > 0)
            {
                k.Both(d => k.Spike(V(h * 0.24f * d, h * 0.45f, h * 0.22f), V(h * 0.36f * d, h * 0.95f, h * 1.25f), h * 0.1f, Bone, V(0, -h * 0.05f, 0)));
                k.Spike(V(0, h * 0.15f, h * 0.88f), V(0, h * 0.5f, h * 1.12f), h * 0.09f, Bone);
            }
            k.Make(j, "Mesh", Skin);
            return j;
        }

        static void Biped(Rig rig, Transform p, Color top, Color belly, Color mark, float bulk, bool feathers)
        {
            float leg = 0.42f, y = leg + 0.06f;
            var k = new Kit();
            k.Loft(Kit.Bands(top, belly, mark, 13f), 18, R(0, y + 0.24f, 0.43f, 0.055f * bulk, 0.065f * bulk), R(0, y + 0.13f, 0.34f, 0.065f * bulk, 0.085f * bulk), R(0, y + 0.03f, 0.18f, 0.1f * bulk, 0.125f * bulk),
                R(0, y + 0.02f, 0f, 0.105f * bulk, 0.13f * bulk), R(0, y + 0.05f, -0.2f, 0.06f * bulk, 0.07f * bulk), R(0, y + 0.08f, -0.5f, 0.03f * bulk, 0.034f * bulk), R(0, y + 0.1f, -0.85f, 0.004f, 0.004f));
            float arm = feathers ? 1.5f : 0.7f;
            k.Both(d =>
            {
                k.Loft(Kit.Plain(top), 8, R(0.08f * bulk * d, y, 0.26f, 0.025f, 0.025f), R(0.11f * bulk * d, y - 0.07f * arm, 0.29f, 0.02f, 0.02f), R(0.1f * bulk * d, y - 0.09f * arm, 0.29f + 0.07f * arm, 0.012f, 0.012f));
                if (feathers) k.Fin(mark, 0.008f, V(0.09f * d, y, 0.27f), V(0.12f * d, y - 0.1f, 0.38f), V(0.2f * d, y - 0.1f, 0.16f), V(0.12f * d, y - 0.03f, 0.18f));
            });
            if (feathers) k.Fin(mark, 0.01f, V(0, y + 0.09f, -0.6f), V(0.13f, y + 0.1f, -0.82f), V(0, y + 0.1f, -0.98f), V(-0.13f, y + 0.1f, -0.82f));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0.08f;
            rig.waves = 4f;
            rig.headZ = -0.05f;
            rig.invLength = 1.2f;
            rig.swing = 34f;
            var paint = Kit.Two(top, top * 0.8f);
            Leg(rig, p, V(-0.08f * bulk, leg, 0.02f), leg, 0.052f * bulk, 0f, 0.05f, 0f, paint, 1.9f);
            Leg(rig, p, V(0.08f * bulk, leg, 0.02f), leg, 0.052f * bulk, 0f, 0.05f, 0.5f, paint, 1.9f);

            // Upper and lower jaw with teeth.
            var j = Joint(p, V(0, y + 0.27f, 0.45f), "Head");
            float h = 0.13f * bulk;
            var g = new Kit();
            g.Loft(Kit.Two(top, top * 0.85f), 14, R(0, 0.01f, -h * 0.4f, h * 0.36f, h * 0.36f), R(0, h * 0.12f, 0.02f, h * 0.45f, h * 0.45f), R(0, h * 0.08f, h * 0.7f, h * 0.36f, h * 0.32f), R(0, h * 0.02f, h * 1.3f, h * 0.24f, h * 0.2f), R(0, 0, h * 1.5f, h * 0.08f, h * 0.08f));
            g.Loft(Kit.Two(Hex("B8443C"), belly), 12, R(0, -h * 0.28f, 0f, h * 0.32f, h * 0.14f), R(0, -h * 0.42f, h * 0.7f, h * 0.27f, h * 0.1f), R(0, -h * 0.46f, h * 1.25f, h * 0.12f, h * 0.06f));
            for (int i = 0; i < 6; i++) g.Both(d => g.Spike(V(h * (0.3f - i * 0.03f) * d, -h * 0.12f, h * (0.45f + i * 0.17f)), V(h * (0.3f - i * 0.03f) * d, -h * 0.34f, h * (0.47f + i * 0.17f)), h * 0.05f, Color.white));
            g.Eyes(h * 0.36f, h * 0.32f, h * 0.35f, h * 0.1f);
            if (feathers) g.Both(d => g.Fin(mark, 0.006f, V(0.02f * d, h * 0.45f, 0.03f), V(0.03f * d, h * 1f, -h * 0.5f), V(0, h * 0.4f, -h * 0.3f)));
            g.Make(j, "Mesh", Skin);
            rig.head = j;
        }

        static void Bird(Rig rig, Transform p, Color top, Color belly, Color wing, float span, bool flies)
        {
            float leg = 0.24f, y = leg + 0.1f;
            var k = new Kit();
            k.Loft(Kit.Two(top, flies ? top * 1.2f : belly), 16, R(0, y + 0.13f, 0.3f, 0.055f, 0.06f), R(0, y + 0.06f, 0.2f, 0.09f, 0.1f), R(0, y, 0.02f, 0.115f, 0.12f), R(0, y + 0.01f, -0.18f, 0.07f, 0.07f), R(0, y + 0.03f, -0.32f, 0.02f, 0.02f));
            Color tail = flies ? belly : wing;
            for (int i = -2; i <= 2; i++) k.Fin(tail, tail * 0.8f, 0.008f, V(0, y + 0.03f, -0.22f), V(i * 0.05f - 0.03f, y + 0.03f, -0.55f), V(i * 0.06f, y + 0.03f, -0.62f), V(i * 0.05f + 0.03f, y + 0.03f, -0.55f));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0.01f;
            var paint = Kit.Plain(Hex("F2B441"));
            Leg(rig, p, V(-0.05f, leg, 0), leg, 0.018f, 0f, 0.02f, 0f, paint, 3f);
            Leg(rig, p, V(0.05f, leg, 0), leg, 0.018f, 0f, 0.02f, 0.5f, paint, 3f);
            for (int i = 0; i < 2; i++)
            {
                float d = i == 0 ? -1f : 1f;
                var j = Joint(p, V(0.08f * d, y + 0.07f, 0.06f), "Wing");
                var w = new Kit();
                w.Loft(Kit.Plain(top), 8, R(0, 0, 0.05f, 0.03f, 0.05f), R(span * 0.4f * d, 0.02f, 0.09f, 0.025f, 0.03f), R(span * 0.75f * d, 0, 0.03f, 0.008f, 0.01f));
                for (int f = 0; f < 9; f++)
                {
                    float a = f / 8f, x = Mathf.Lerp(0.03f, span * 0.74f, a) * d, reach = Mathf.Lerp(0.24f, 0.3f, a) * (0.7f + span * 0.35f), fan = a * a * span * 0.38f * d;
                    float z = 0.08f - a * a * 0.05f, half = span * 0.055f;
                    w.Fin(wing, Color.Lerp(wing, top, 0.6f), 0.007f, V(x, 0, z), V(x + half + fan * 0.6f, 0, z - reach * 0.6f), V(x + fan, 0, z - reach), V(x - half + fan * 0.6f, 0, z - reach * 0.6f));
                }
                w.Make(j, "Mesh", Skin);
                rig.wings.Add(j);
            }
            var hj = Joint(p, V(0, y + 0.19f, 0.32f), "Head");
            var g = new Kit().Blob(Vector3.zero, V(0.066f, 0.068f, 0.08f), Kit.Plain(flies ? belly : top)).Eyes(0.052f, 0.018f, 0.035f, 0.015f);
            g.Loft(Kit.Plain(Hex("F2B441")), 9, R(0, -0.005f, 0.06f, 0.028f, 0.03f), R(0, -0.008f, 0.12f, 0.018f, 0.02f), R(0, -0.04f, 0.155f, 0.003f, 0.003f));
            g.Make(hj, "Mesh", Skin);
            rig.head = hj;
            if (flies) { rig.fly = 0.35f; rig.alwaysFlap = true; }
        }

        static void Human(Rig rig, Transform p)
        {
            Color skin = Hex("C98F66"), fur = Hex("8A5A34"), hair = Hex("2E1E16");
            const float leg = 0.47f;
            var k = new Kit();
            k.Loft((f, d) => f < 0.3f ? skin : fur, 14, R(0, 0.88f, 0, 0.035f, 0.035f), R(0, 0.84f, 0, 0.05f, 0.045f), R(0, 0.78f, 0, 0.12f, 0.062f), R(0, 0.64f, 0, 0.095f, 0.058f), R(0, 0.5f, 0, 0.1f, 0.066f), R(0, 0.38f, 0, 0.115f, 0.08f));
            rig.body = k.Make(p, "Body", Skin).GetComponent<Renderer>();
            rig.bend = 0f;
            rig.swing = 32f;
            var paint = Kit.Plain(skin);
            Leg(rig, p, V(-0.05f, leg, 0), leg, 0.04f, 0f, 0.012f, 0f, paint, 1.9f);
            Leg(rig, p, V(0.05f, leg, 0), leg, 0.04f, 0f, 0.012f, 0.5f, paint, 1.9f);
            for (int i = 0; i < 2; i++)
            {
                float d = i == 0 ? -1f : 1f;
                var j = Joint(p, V(0.13f * d, 0.78f, 0), "Arm");
                var a = new Kit().Loft(paint, 9, R(0, 0.01f, 0, 0.032f, 0.032f), R(0.03f * d, -0.17f, -0.01f, 0.027f, 0.027f), R(0.03f * d, -0.31f, 0.06f, 0.02f, 0.02f)).Ball(0.03f * d, -0.335f, 0.075f, 0.028f, skin);
                if (d > 0) a.Loft(Kit.Plain(Hex("8C6A42")), 7, R(0.035f, -0.33f, -0.42f, 0.01f, 0.01f), R(0.035f, -0.33f, 0.5f, 0.01f, 0.01f)).Spike(V(0.035f, -0.33f, 0.49f), V(0.035f, -0.33f, 0.62f), 0.024f, Hex("9AA0A8"));
                a.Make(j, "Mesh", Skin);
                rig.legs.Add(j);
                rig.legPhase.Add(i == 0 ? 0.5f : 0f);
            }
            var hj = Joint(p, V(0, 0.93f, 0), "Head");
            new Kit().Blob(V(0, 0.03f, 0.005f), V(0.062f, 0.078f, 0.07f), paint).Blob(V(0, 0.06f, -0.014f), V(0.07f, 0.068f, 0.072f), Kit.Plain(hair)).Ball(0, 0.02f, 0.076f, 0.014f, skin)
                .Eyes(0.024f, 0.035f, 0.062f, 0.011f).Make(hj, "Mesh", Skin);
            rig.head = hj;
        }
    }
}
