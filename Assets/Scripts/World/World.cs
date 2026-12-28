using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>
    /// Everything around the player. Items, rivals and scenery appear just outside the picture and are
    /// removed far away, so the world has no edges.
    /// </summary>
    public class World : MonoBehaviour
    {
        /// <summary>How much stronger one must be to beat the other.</summary>
        public const float Edge = 1.12f;

        public static readonly List<Organism> Organisms = new List<Organism>();
        public static readonly List<Morsel> Morsels = new List<Morsel>();
        public static Organism Player { get; private set; }
        public static Realm Realm { get; private set; }
        public static Traits Traits => GameManager.I.Save.traits;

        [Header("How full the world is")]
        public int items = 95;
        public int rivals = 15;

        static World I;
        readonly Dictionary<string, Stack<Morsel>> pool = new Dictionary<string, Stack<Morsel>>();
        Transform loose, ground;
        Material groundMat;
        Light sun;

        public static World Create()
        {
            I = new GameObject("World").AddComponent<World>();
            I.loose = new GameObject("Loose items").transform;
            I.loose.SetParent(I.transform, false);
            I.groundMat = new Material(Resources.Load<Material>("Evo_Ground"));
            I.ground = Kit.Part(I.transform, "Ground", Quad(), I.groundMat, Vector3.zero, Vector3.one * 260f).transform;
            I.sun = new GameObject("Sun").AddComponent<Light>();
            I.sun.type = LightType.Directional;
            I.sun.shadows = LightShadows.Soft;
            I.sun.shadowStrength = 0.85f;
            I.sun.transform.rotation = Quaternion.Euler(56f, -34f, 0f);
            return I;
        }

        static Mesh Quad()
        {
            var m = new Mesh
            {
                name = "Ground",
                vertices = new[] { new Vector3(-0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f), new Vector3(0.5f, 0, -0.5f) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Half the height of the visible area, in world units.</summary>
        public static float View => Player == null ? 8f :
            Player is Animal a ? 2.9f + a.form.size * 1.25f + Traits.nerves * 0.12f : 6.2f + Player.Radius * 1.1f + Traits.nerves * 0.1f;

        // ------------------------------------------------------------ starting a form

        /// <summary>Clears the world and starts over around a new body for the player.</summary>
        public Organism Begin(Form f, List<string> contents, float growth)
        {
            foreach (var o in Organisms) if (o != null) { o.gameObject.SetActive(false); Destroy(o.gameObject); }
            Organisms.Clear();
            if (Player != null) Destroy(Player.gameObject);     // a dead player is kept until now for the camera
            for (int i = Morsels.Count - 1; i >= 0; i--) Release(Morsels[i]);
            ClearScenery();
            Dress(f.realm);

            Vector3 at = Vector3.zero;
            if (f.Micro)
            {
                var c = Cluster.Spawn(f, at, true);
                Player = c;
                if (contents != null)
                    foreach (var id in contents)
                    {
                        var item = Items.Get(id);
                        if (item != null && c.Wants(item)) c.Add(item, at + Random.onUnitSphere * 1.5f);
                    }
            }
            else
            {
                var a = Animal.Spawn(f, at, true);
                a.growth = Mathf.Clamp(growth, 0f, f.goal);
                a.hp = a.MaxHp;
                Player = a;
            }
            Organisms.Add(Player);
            float v = View;
            for (int i = 0; i < items; i++) SpawnMorsel(v, 0.35f, 3f);
            for (int i = 0; i < rivals; i++) SpawnRival(v, 1.1f, 2.9f);
            Scenery(true);
            return Player;
        }

        void Dress(Realm r)
        {
            Realm = r;
            Color a, b, c, sky, low, light;
            float mode = 0f, caustics = 0f, power = 1.1f;
            switch (r)
            {
                case Realm.Soup:
                    a = Mats.Hex("0A1238"); b = Mats.Hex("1C2F78"); c = Mats.Hex("5AA8FF"); sky = Mats.Hex("7C92C8"); low = Mats.Hex("3A3568"); light = Mats.Hex("FFF1DC"); break;
                case Realm.Cell:
                    a = Mats.Hex("062B33"); b = Mats.Hex("0F5C5C"); c = Mats.Hex("6BFFC8"); sky = Mats.Hex("7CC0B4"); low = Mats.Hex("1F5560"); light = Mats.Hex("FFF6DC"); break;
                case Realm.Sea:
                    a = Mats.Hex("2C6E8E"); b = Mats.Hex("5E9E9C"); c = Mats.Hex("BFF6FF"); sky = Mats.Hex("4F8FB0"); low = Mats.Hex("1F4A66"); light = Mats.Hex("D8F4FF");
                    mode = 1f; caustics = 0.55f; power = 0.95f; break;
                default:
                    a = Mats.Hex("5C8A48"); b = Mats.Hex("8AA85A"); c = Mats.Hex("A08A64"); sky = Mats.Hex("7F97A8"); low = Mats.Hex("5A5A40"); light = Mats.Hex("FFF0D0");
                    mode = 2f; power = 1.25f; break;
            }
            groundMat.SetColor("_A", a);
            groundMat.SetColor("_B", b);
            groundMat.SetColor("_C", c);
            groundMat.SetFloat("_Mode", mode);
            Shader.SetGlobalColor("_EvoSky", sky * 0.75f);
            Shader.SetGlobalColor("_EvoGround", low * 0.75f);
            Shader.SetGlobalFloat("_EvoCaustics", caustics);
            sun.color = light;
            sun.intensity = power;
            sun.shadows = r == Realm.Soup || r == Realm.Cell ? LightShadows.None : LightShadows.Soft;
            if (Camera.main != null) Camera.main.backgroundColor = a;
            Sfx.Ambience(r);
        }

        float Floor => Realm == Realm.Land ? 0f : Realm == Realm.Sea ? -2.6f - (Player != null ? Player.form.size * 0.45f : 0f) : -9f;

        // ------------------------------------------------------------ every frame

        public void Tick(float dt)
        {
            if (Player == null) return;
            // Copied by index: organisms may be added or removed on the way.
            for (int i = 0; i < Organisms.Count; i++)
            {
                var o = Organisms[i];
                if (o.dead) continue;
                o.brain?.Tick(dt);
                o.Tick(dt);
            }
            Pull(dt);
            Fight(dt);
            for (int i = 0; i < Morsels.Count; i++) Morsels[i].Tick(dt);
            Organisms.RemoveAll(o => o.dead);
            Ascend();
            Refill();
            Scenery(false);
            Vector3 p = Player.Pos;
            ground.position = new Vector3(p.x, Floor, p.z);
            Shader.SetGlobalVector("_EvoPlayer", new Vector4(p.x, p.y + 0.3f, p.z, 0.9f + Player.Radius));
        }

        /// <summary>The heart of the game: everybody pulls what they want, strongest pull wins.</summary>
        void Pull(float dt)
        {
            for (int i = Morsels.Count - 1; i >= 0; i--)
            {
                var m = Morsels[i];
                Organism winner = null;
                float best = 0f;
                Vector3 at = m.Pos;
                foreach (var o in Organisms)
                {
                    if (o.dead) continue;
                    float r = o.PullRadius;
                    Vector3 d = o.Pos - at;
                    if (d.sqrMagnitude > r * r || !o.Wants(m)) continue;
                    float f = (1f - d.magnitude / r) * Mathf.Sqrt(o.Power);
                    if (f > best) { best = f; winner = o; }
                }
                if (winner == null) continue;
                Vector3 to = (winner is Animal a ? a.Mouth : winner.Pos) - at;
                to.y = 0f;
                float strength = winner is Cluster ? 13f : 7f + winner.form.size;
                m.vel += to.normalized * (strength * (winner.Surging ? 2.2f : 1f) * dt);
                m.vel = Vector3.ClampMagnitude(m.vel, winner.form.speed * 1.6f);
                if (winner.Touches(m)) winner.Take(m);
            }
        }

        void Fight(float dt)
        {
            int n = Organisms.Count;
            for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
            {
                Organism a = Organisms[i], b = Organisms[j];
                if (a.dead || b.dead) continue;
                float reach = Mathf.Max(a.PullRadius + b.Radius, b.PullRadius + a.Radius);
                Vector3 d = a.Pos - b.Pos;
                if (d.sqrMagnitude > reach * reach) continue;
                if (a is Cluster ca && b is Cluster cb)
                {
                    if (ca.Beats(cb)) ca.Contest(cb, dt);
                    else if (cb.Beats(ca)) cb.Contest(ca, dt);
                    else Separate(a, b, d, 0.95f);
                }
                else if (a is Animal x && b is Animal y)
                {
                    x.TryBite(y);
                    y.TryBite(x);
                    Separate(a, b, d, 0.62f);
                }
            }
        }

        static void Separate(Organism a, Organism b, Vector3 d, float share)
        {
            d.y = 0f;
            float want = (a.Radius + b.Radius) * share, dist = d.magnitude;
            if (dist >= want || dist < 0.001f) return;
            float wa = b.Radius / (a.Radius + b.Radius);
            Vector3 push = d / dist * ((want - dist) * 0.25f);
            a.Pos += push * wa;
            b.Pos -= push * (1f - wa);
        }

        public static void Kill(Organism o, Organism by)
        {
            if (o.dead) return;
            o.dead = true;
            FX.Burst(o.Pos, o is Cluster ? new Color(0.6f, 0.85f, 1f) : new Color(1f, 0.5f, 0.4f), 26, 1f + o.Radius * 0.5f);
            if (o is Animal a)
            {
                // Bigger animals leave more, in pieces sized for whoever is around.
                int n = Mathf.Clamp(Mathf.RoundToInt(2f + 5f * a.form.size / Mathf.Max(1f, Player.form.size)), 2, 9);
                for (int i = 0; i < n; i++)
                {
                    Vector2 c = Random.insideUnitCircle * a.Length * 0.35f;
                    I.Drop("meat", a.Pos + new Vector3(c.x, 0, c.y), new Vector3(c.x, 0, c.y) * 1.5f).from = a.form;
                }
            }
            if (o.isPlayer) GameManager.I.OnPlayerDied(by);
            else if (by != null && by.isPlayer) GameManager.I.OnKill(o);
            o.gameObject.SetActive(false);
            if (!o.isPlayer) Destroy(o.gameObject);
        }

        /// <summary>Rivals that finish the recipe first become stronger. At most two at a time.</summary>
        void Ascend()
        {
            int up = 0;
            foreach (var o in Organisms) if (o is Cluster c && c.Ascended) up++;
            if (up >= 2) return;
            foreach (var o in Organisms)
                if (!o.isPlayer && !o.dead && o is Cluster c && !c.Ascended && c.Complete)
                {
                    c.Ascend();
                    if ((c.Pos - Player.Pos).magnitude < View * 2.2f) GameManager.I.Hud.Toast("A rival finished first. It is stronger now, keep away!");
                    return;
                }
        }

        // ------------------------------------------------------------ spawning

        static Vector3 Around(float min, float max)
        {
            float a = Random.value * Mathf.PI * 2f, r = Mathf.Sqrt(Mathf.Lerp(min * min, max * max, Random.value));
            return Player.Pos + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
        }

        /// <summary>From here on, nobody sees something appear.</summary>
        static float Outside => View * Mathf.Max(1.35f, 1.25f * Mathf.Max(1f, Screen.width / (float)Mathf.Max(1, Screen.height)));

        void Refill()
        {
            float v = View, far = v * 3.4f + 4f;
            Vector3 p = Player.Pos;
            for (int i = Morsels.Count - 1; i >= 0; i--)
                if ((Morsels[i].Pos - p).sqrMagnitude > far * far) Release(Morsels[i]);
            for (int i = 0; i < 4 && Morsels.Count < items; i++) SpawnMorsel(v, Outside / v, 3.1f);
            foreach (var o in Organisms)
                if (!o.isPlayer && (o.Pos - p).sqrMagnitude > far * far * 1.2f)
                {
                    o.dead = true;
                    Destroy(o.gameObject);
                }
            if (Organisms.Count <= rivals) SpawnRival(v, Outside / v + 0.3f, 3.2f);
        }

        void SpawnMorsel(float v, float min, float max)
        {
            var item = PickItem();
            if (item != null) Drop(item.id, Around(v * min, v * max), Vector3.zero);
        }

        static Item PickItem()
        {
            float total = 0f;
            if (Player is Cluster c)
            {
                float W(Need n) => n.count * (c.Count(n.item) < n.count ? 2.2f : 0.8f);     // what is missing turns up more often
                foreach (var n in c.form.needs) total += W(n);
                float r = Random.value * total;
                foreach (var n in c.form.needs) if ((r -= W(n)) <= 0f) return Items.Get(n.item);
                return Items.Get(c.form.needs[0].item);
            }
            var diet = Player.form.diet;
            float F(Item i) => !i.Food || i.realm != Realm ? 0f : i.weight * (diet == Diet.Any ? 1f : diet == Diet.Plants == i.plant ? 1.6f : 0.4f);
            foreach (var i in Items.All) total += F(i);
            float q = Random.value * total;
            foreach (var i in Items.All)
            {
                float w = F(i);
                if (w > 0f && (q -= w) <= 0f) return i;
            }
            return null;
        }

        Morsel Drop(string id, Vector3 pos, Vector3 push)
        {
            Morsel m;
            if (pool.TryGetValue(id, out var s) && s.Count > 0) m = s.Pop();
            else m = Morsel.Create(Items.Get(id), loose);
            // Food is sized for the player, so that a giant does not hunt for specks.
            float scale = m.item.Food ? 0.55f + Player.form.size * 0.24f : 1f;
            pos.y = Realm == Realm.Land ? 0.02f : Random.Range(-0.15f, 0.15f);
            m.Place(pos, scale * (m.item.Food ? Random.Range(0.85f, 1.2f) : 1f), push);
            Morsels.Add(m);
            return m;
        }

        public static void Release(Morsel m)
        {
            if (!Morsels.Remove(m)) return;
            m.gameObject.SetActive(false);
            if (!I.pool.TryGetValue(m.item.id, out var s)) I.pool[m.item.id] = s = new Stack<Morsel>();
            s.Push(m);
        }

        void SpawnRival(float v, float min, float max)
        {
            Vector3 at = Around(v * min, v * max);
            Organism o;
            if (Player is Cluster me)
            {
                var c = Cluster.Spawn(me.form, at, false);
                // Some smaller, some a bit larger than the player.
                int n = Mathf.Clamp(Mathf.RoundToInt(me.Pieces * Random.Range(0.15f, 1.15f) + Random.Range(-1f, 1.6f)), 0, 24);
                for (int i = 0; i < n; i++)
                {
                    var item = PickItem();
                    // One piece always stays open, so nobody appears with a finished recipe.
                    if (c.Wants(item) && (c.Progress < 0.8f || c.Count(item.id) > 0 && !WouldFinish(c, item))) c.Add(item, at + Random.onUnitSphere);
                }
                o = c;
            }
            else o = Animal.Spawn(PickSpecies(), at, false);
            o.brain = new Brain(o, Random.Range(0.35f, 0.8f));
            o.safeFor = 1f;
            Organisms.Add(o);
        }

        static bool WouldFinish(Cluster c, Item item)
        {
            foreach (var n in c.form.needs)
                if (c.Count(n.item) + (n.item == item.id ? 1 : 0) < n.count) return false;
            return true;
        }

        static readonly List<Form> candidates = new List<Form>();

        static Form PickSpecies()
        {
            int t = Player.form.tier;
            // Mostly smaller species and equals, sometimes one from the next step.
            float r = Random.value;
            int lo = r < 0.55f ? t - 2 : t, hi = r < 0.55f ? t - 1 : r < 0.77f ? t : t + 1;
            for (int widen = 0; widen < 9; widen++)
            {
                candidates.Clear();
                foreach (var f in Forms.All)
                    if (!f.Micro && f.realm == Realm && f.tier >= lo - widen && f.tier <= hi) candidates.Add(f);
                if (candidates.Count > 0) return candidates[Random.Range(0, candidates.Count)];
                if (widen == 0) hi = Mathf.Max(hi, t);
            }
            return Player.form;
        }

        // ------------------------------------------------------------ scenery

        const float Tile = 9f;
        class Patch { public readonly List<GameObject> props = new List<GameObject>(); public readonly List<Vector4> solid = new List<Vector4>(); }
        readonly Dictionary<Vector2Int, Patch> patches = new Dictionary<Vector2Int, Patch>();
        readonly List<Vector2Int> gone = new List<Vector2Int>();
        Vector2Int centre;

        void ClearScenery()
        {
            foreach (var p in patches.Values) foreach (var g in p.props) if (g != null) Destroy(g);
            patches.Clear();
            centre = new Vector2Int(int.MinValue, 0);
        }

        void Scenery(bool all)
        {
            Vector3 p = Player.Pos;
            var now = new Vector2Int(Mathf.RoundToInt(p.x / Tile), Mathf.RoundToInt(p.z / Tile));
            if (!all && now == centre) return;
            centre = now;
            int r = Mathf.CeilToInt(View * 2.6f / Tile) + 1;
            gone.Clear();
            foreach (var k in patches.Keys) if (Mathf.Abs(k.x - now.x) > r + 1 || Mathf.Abs(k.y - now.y) > r + 1) gone.Add(k);
            foreach (var k in gone)
            {
                foreach (var g in patches[k].props) if (g != null) Destroy(g);
                patches.Remove(k);
            }
            for (int x = -r; x <= r; x++)
            for (int y = -r; y <= r; y++)
            {
                var k = new Vector2Int(now.x + x, now.y + y);
                if (!patches.ContainsKey(k)) patches[k] = Plant(k);
            }
        }

        Patch Plant(Vector2Int k)
        {
            var patch = new Patch();
            // The same place always looks the same.
            var rng = new System.Random(k.x * 73856093 ^ k.y * 19349663 ^ (int)Realm * 83492791);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            string[] kinds;
            int count;
            switch (Realm)
            {
                case Realm.Sea: kinds = new[] { "rock0", "rock1", "kelp0", "kelp1", "kelp2", "coral0", "coral1", "coral2", "coral3", "sponge0" }; count = rng.Next(1, 4); break;
                case Realm.Land: kinds = new[] { "tree0", "tree1", "palm", "pine", "rock0", "fern0", "fern1", "grass0", "grass1", "grass2", "flower0", "flower1", "fern2" }; count = rng.Next(2, 6); break;
                default: kinds = new[] { "bubble" }; count = rng.Next(0, 3); break;
            }
            for (int i = 0; i < count; i++)
            {
                string kind = kinds[rng.Next(kinds.Length)];
                var at = new Vector3((k.x + R(-0.5f, 0.5f)) * Tile, Floor, (k.y + R(-0.5f, 0.5f)) * Tile);
                float s = R(0.75f, 1.25f);
                bool soft = kind.StartsWith("grass") || kind.StartsWith("fern") || kind.StartsWith("flower");
                if (Realm == Realm.Soup || Realm == Realm.Cell) { at.y = R(-7f, -3f); s = R(0.5f, 2.2f); }
                else if (Realm == Realm.Land && !soft) s *= 0.8f;
                if (Realm == Realm.Land && !soft && at.sqrMagnitude < 20f) continue;       // not on top of the start
                var go = Models.Prop(kind, transform);
                go.transform.position = at;
                go.transform.rotation = Quaternion.Euler(0, R(0, 360), 0);
                go.transform.localScale = Vector3.one * s;
                if (Realm == Realm.Land && !soft) patch.solid.Add(new Vector4(at.x, at.z, (kind.StartsWith("rock") ? 0.95f : 0.45f) * s, patch.props.Count));
                patch.props.Add(go);
            }
            return patch;
        }

        /// <summary>Walkers go around trees and rocks. Giants flatten them.</summary>
        public static Vector3 PushOut(Animal a, Vector3 pos)
        {
            if (Realm != Realm.Land || a.form.id == "eagle") return pos;
            float body = a.Length * 0.17f;
            var k = new Vector2Int(Mathf.RoundToInt(pos.x / Tile), Mathf.RoundToInt(pos.z / Tile));
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                if (!I.patches.TryGetValue(new Vector2Int(k.x + x, k.y + y), out var patch)) continue;
                for (int i = patch.solid.Count - 1; i >= 0; i--)
                {
                    var s = patch.solid[i];
                    var d = new Vector3(pos.x - s.x, 0, pos.z - s.y);
                    float want = s.z + body;
                    if (d.sqrMagnitude >= want * want) continue;
                    if (a.form.size > 5.5f)
                    {
                        var prop = patch.props[(int)s.w];
                        patch.solid.RemoveAt(i);
                        if (prop == null) continue;
                        FX.Burst(prop.transform.position + Vector3.up * 1.5f, new Color(0.4f, 0.65f, 0.3f), 14, 1.6f);
                        if (a.isPlayer) { Sfx.Crash(); CameraRig.Shake(0.15f); }
                        Destroy(prop);
                        continue;
                    }
                    float dist = Mathf.Max(0.01f, d.magnitude);
                    pos += d / dist * (want - dist);
                }
            }
            return pos;
        }
    }
}
