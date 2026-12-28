using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>
    /// A microscopic form: a core plus every piece it has pulled in. Bigger clusters tear pieces off smaller ones.
    /// </summary>
    public class Cluster : Organism
    {
        class Piece
        {
            public Item item;
            public Transform t, bond;
            public Vector3 target;
            public int parent;          // -1 = the core
            public float r;
            public bool settled;
        }

        const int MaxPieces = 44;
        readonly List<Piece> pieces = new List<Piece>();
        readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        Transform spin, core;
        float radius, ripTimer, coilAngle, turn;

        public bool Ascended { get; private set; }
        public int Pieces => pieces.Count;

        public override float Radius => radius;
        public override float Power => (3f + pieces.Count) * (Ascended ? 1.35f : 1f);
        public override float Sense => 9f + radius * 2f;
        public override float PullRadius => (radius + 2.3f + (isPlayer ? World.Traits.nerves * 0.1f : 0f)) * (surging ? 1.75f : 1f) * (isPlayer ? 1f : 0.8f);

        /// <summary>Rivals stop just above the size of a finished recipe, so the player can always outgrow them.</summary>
        int RivalLimit
        {
            get
            {
                int total = 0;
                foreach (var n in form.needs) total += n.count;
                return Mathf.CeilToInt(total * 1.1f);
            }
        }

        public static Cluster Spawn(Form f, Vector3 pos, bool isPlayer)
        {
            var go = new GameObject(isPlayer ? "Player " + f.name : f.name);
            go.transform.position = pos;
            var c = go.AddComponent<Cluster>();
            c.form = f;
            c.isPlayer = isPlayer;
            c.spin = new GameObject("Spin").transform;
            c.spin.SetParent(go.transform, false);
            c.core = Models.Body(f, c.spin).transform;
            c.turn = Random.Range(-14f, 14f);
            c.radius = f.size;
            c.MakeHalo();
            foreach (var n in f.needs) c.counts[n.item] = 0;
            return c;
        }

        public int Count(string item) => counts.TryGetValue(item, out int n) ? n : 0;

        public bool Complete
        {
            get
            {
                foreach (var n in form.needs) if (Count(n.item) < n.count) return false;
                return true;
            }
        }

        /// <summary>0..1 over the whole recipe.</summary>
        public float Progress
        {
            get
            {
                float have = 0, want = 0;
                foreach (var n in form.needs) { have += Mathf.Min(n.count, Count(n.item)); want += n.count; }
                return have / want;
            }
        }

        public override bool Wants(Item item)
        {
            if (!counts.TryGetValue(item.id, out int have) || pieces.Count >= (isPlayer ? MaxPieces : RivalLimit)) return false;
            foreach (var n in form.needs) if (n.item == item.id) return have < n.count * 2 + 1;
            return false;
        }

        public override bool Touches(Morsel m)
        {
            Vector3 d = m.Pos - Pos;
            if (d.magnitude > radius + m.item.radius) return false;
            if (form.layout != Layout.Grow) return true;
            if (d.magnitude < form.size + m.item.radius) return true;
            foreach (var p in pieces)
                if ((p.t.position - m.Pos).sqrMagnitude < Sq(p.r + m.item.radius)) return true;
            return false;
        }

        static float Sq(float x) => x * x;

        public override void Take(Morsel m)
        {
            Add(m.item, m.Pos);
            World.Release(m);
            if (!isPlayer) return;
            Sfx.Pickup(Progress);
            FX.Burst(m.Pos, m.item.color, 5, 0.6f);
            GameManager.I.OnPicked(m.item);
        }

        public void Add(Item item, Vector3 from)
        {
            counts[item.id] = Count(item.id) + 1;
            var p = new Piece { item = item, r = item.radius, parent = -1 };
            p.t = Models.Of(item, spin).transform;
            var label = p.t.Find("Label");
            if (label != null) Destroy(label.gameObject);
            p.t.position = from;
            pieces.Add(p);
            Place(pieces.Count - 1);
            Measure();
        }

        void Place(int i)
        {
            var p = pieces[i];
            Vector3 local = p.t.localPosition;
            local.y = 0f;
            switch (form.layout)
            {
                case Layout.Grow:
                {
                    // Stick to whatever it touched, then slide outwards until nothing overlaps.
                    float best = local.magnitude - form.size;
                    for (int j = 0; j < i; j++)
                    {
                        float d = (pieces[j].target - local).magnitude - pieces[j].r;
                        if (d < best) { best = d; p.parent = j; }
                    }
                    Vector3 at = p.parent < 0 ? Vector3.zero : pieces[p.parent].target;
                    float pr = p.parent < 0 ? form.size : pieces[p.parent].r;
                    Vector3 dir = local - at;
                    if (dir.sqrMagnitude < 0.01f) dir = Random.insideUnitSphere;
                    dir.y = 0f;
                    dir.Normalize();
                    float reach = (pr + p.r) * 0.98f;
                    for (int step = 0; step < 24; step++)
                    {
                        // Try both sides, wider and wider.
                        float ang = (step + 1) / 2 * 15f * (step % 2 == 0 ? 1f : -1f);
                        p.target = at + Quaternion.Euler(0, ang, 0) * dir * reach;
                        if (Free(i)) break;
                    }
                    p.target.y = Random.Range(-0.12f, 0.12f);
                    if (form.realm == Realm.Soup) p.bond = MakeBond();     // cells simply touch
                    break;
                }
                case Layout.Coil:
                {
                    float r = form.size + 0.35f + coilAngle * 0.13f;
                    coilAngle += 0.82f / r;
                    r = form.size + 0.35f + coilAngle * 0.13f;
                    p.target = new Vector3(Mathf.Cos(coilAngle) * r, Mathf.Sin(i * 0.9f) * 0.18f, Mathf.Sin(coilAngle) * r);
                    p.parent = i - 1;
                    p.bond = MakeBond();
                    break;
                }
                case Layout.Ring:
                {
                    int n = Count(p.item.id) - 1;
                    if (p.item.id == "lipid")
                    {
                        int slots = form.needs[0].count;
                        bool outer = n >= slots;
                        float a = (n % slots + (outer ? 0.5f : 0f)) * Mathf.PI * 2f / slots, r = outer ? 2.7f : 2.1f;
                        p.target = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                        p.t.localRotation = Quaternion.LookRotation(p.target.normalized);
                    }
                    else p.target = Sunflower(i, 0.95f, 1.45f);
                    break;
                }
                default:
                    p.target = p.item.id == "nucleus" && Count("nucleus") == 1 ? new Vector3(0, -0.15f, 0) : Sunflower(i, 0.85f, 1.5f);
                    break;
            }
        }

        static Vector3 Sunflower(int i, float min, float max)
        {
            float a = i * 2.39996f, r = Mathf.Lerp(min, max, Mathf.Repeat(i * 0.618f, 1f));
            return new Vector3(Mathf.Cos(a) * r, -0.1f, Mathf.Sin(a) * r);
        }

        bool Free(int i)
        {
            var p = pieces[i];
            if (p.target.magnitude < (form.size + p.r) * 0.88f) return false;
            for (int j = 0; j < i; j++)
                if ((pieces[j].target - p.target).sqrMagnitude < Sq((pieces[j].r + p.r) * 0.85f)) return false;
            return true;
        }

        static Mesh stick;

        Transform MakeBond()
        {
            if (stick == null) stick = new Kit().Loft(Kit.Plain(new Color(0.78f, 0.85f, 0.95f)), 8, new Ring(0, 0, 0, 0.09f, 0.09f), new Ring(0, 0, 0.5f, 0.07f, 0.07f), new Ring(0, 0, 1f, 0.09f, 0.09f)).Mesh("Bond");
            return Kit.Part(spin, "Bond", stick, Mats.Solid(0.6f, 0.8f), Vector3.zero, Vector3.zero).transform;
        }

        void Measure()
        {
            radius = form.size;
            if (form.layout == Layout.Inside)
            {
                // The membrane stretches around what it holds.
                float k = 1f + pieces.Count * 0.012f;
                core.localScale = Vector3.one * k;
                radius = form.size * k;
                return;
            }
            foreach (var p in pieces) radius = Mathf.Max(radius, p.target.magnitude + p.r * 0.8f);
        }

        /// <summary>Loses its newest piece. Returns null when only the core is left.</summary>
        public Item Lose(out Vector3 at)
        {
            at = Pos;
            if (pieces.Count == 0) return null;
            var p = pieces[pieces.Count - 1];
            pieces.RemoveAt(pieces.Count - 1);
            counts[p.item.id]--;
            if (form.layout == Layout.Coil)
                coilAngle -= 0.82f / (form.size + 0.35f + coilAngle * 0.13f);
            at = p.t.position;
            Destroy(p.t.gameObject);
            if (p.bond != null) Destroy(p.bond.gameObject);
            Measure();
            return p.item;
        }

        /// <summary>This rival finished its recipe before you did: it is now larger and stronger.</summary>
        public void Ascend()
        {
            Ascended = true;
            transform.localScale = Vector3.one * 1.18f;
            Kit.Part(spin, "Glow", Kit.Sphere, Mats.Membrane(new Color(1f, 0.55f, 0.2f), 0.1f), Vector3.zero, Vector3.one * (radius * 1.05f));
            FX.Burst(Pos, new Color(1f, 0.6f, 0.2f), 24, 1.5f);
        }

        public override void Tick(float dt)
        {
            TickCommon(dt);
            // Floating in fluid: slow to start, slow to stop. Big clusters are a little heavier.
            float speed = form.speed / (1f + pieces.Count * 0.008f) * (surging ? 1.25f : 1f) * (isPlayer ? 1f : 0.78f);
            vel = Vector3.Lerp(vel, new Vector3(move.x, 0, move.y) * speed, 1f - Mathf.Exp(-2.8f * dt));
            Pos += vel * dt;
            spin.Rotate(0, turn * dt, 0);

            float ease = 1f - Mathf.Exp(-9f * dt);
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                if (p.settled) continue;
                p.t.localPosition = Vector3.Lerp(p.t.localPosition, p.target, ease);
                p.settled = (p.t.localPosition - p.target).sqrMagnitude < 0.0001f && (p.parent < 0 || pieces[p.parent].settled);
                if (p.bond == null) continue;
                Vector3 a = p.parent < 0 ? Vector3.zero : pieces[p.parent].t.localPosition, d = p.t.localPosition - a;
                p.bond.localPosition = a;
                if (d.sqrMagnitude > 0.001f) p.bond.localRotation = Quaternion.LookRotation(d);
                p.bond.localScale = new Vector3(1, 1, d.magnitude);
            }
            TickHalo(-0.6f);
            ripTimer -= dt;
        }

        /// <summary>Pulls a weaker cluster closer and, on contact, tears pieces off it.</summary>
        public void Contest(Cluster prey, float dt)
        {
            if (prey.safeFor > 0f || safeFor > 0f) return;
            Vector3 d = Pos - prey.Pos;
            d.y = 0;
            float dist = d.magnitude;
            float grip = Mathf.Clamp01(Power / prey.Power - 1f);
            if (dist < PullRadius + prey.Radius)
                prey.vel += d / Mathf.Max(0.1f, dist) * ((1.5f + 4f * grip) * (surging ? 1.8f : 1f) * (prey.isPlayer ? 0.5f : 1f) * dt);
            if (dist > (Radius + prey.Radius) * 0.92f || ripTimer > 0f) return;

            // The player gets a little more time to break free, and a small push to do it.
            ripTimer = Mathf.Lerp(0.55f, 0.22f, grip) * (prey.isPlayer ? 1.9f : 1f);
            if (prey.isPlayer) prey.vel -= d / Mathf.Max(0.1f, dist) * 2.5f;
            var item = prey.Lose(out Vector3 at);
            if (item == null)
            {
                World.Kill(prey, this);
                return;
            }
            if (Wants(item)) Add(item, at);
            FX.Burst(at, item.color, 6, 0.8f);
            if (prey.isPlayer)
            {
                Sfx.Hit();
                CameraRig.Shake(0.25f);
                GameManager.I.OnHurt();
            }
            else if (isPlayer) Sfx.Pickup(Progress);
        }

        /// <summary>For saving and for starting again after being absorbed.</summary>
        public List<string> Contents()
        {
            var l = new List<string>();
            foreach (var p in pieces) l.Add(p.item.id);
            return l;
        }
    }
}
