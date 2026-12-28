using UnityEngine;

namespace Evo
{
    /// <summary>A living creature: it eats, bites, runs and grows until it can evolve.</summary>
    public class Animal : Organism
    {
        public float hp, growth;
        Rig rig;
        float heading, biteTimer, calm, build = 1f;
        public Organism attacker;       // whoever bit last; even peaceful animals fight back
        float angry;

        int Bones => isPlayer ? World.Traits.bones : 0;
        int Muscles => isPlayer ? World.Traits.muscles : 0;
        int Nerves => isPlayer ? World.Traits.nerves : 0;

        /// <summary>Rivals have adapted too, a bit less than the player.</summary>
        float Adapted => isPlayer ? 1f : 1f + 0.022f * World.Traits.Total;

        public float MaxHp => form.hp * build * Adapted * (1f + 0.12f * Bones);
        public float Bite => form.bite * build * Adapted * (1f + 0.1f * Muscles);
        /// <summary>Body length now. It grows with the growth bar.</summary>
        public float Length => form.size * build * (isPlayer ? Mathf.Lerp(0.82f, 1.1f, growth / form.goal) : 1f);

        public override float Radius => Length * 0.42f;
        public override float Power => Mathf.Sqrt(MaxHp * Bite) * (isPlayer ? 1f : 0.95f);
        public override float Sense => 5f + form.size * 1.9f;
        public override float PullRadius => (Length * 0.45f + 0.9f + Nerves * 0.12f) * (surging ? 1.2f : 1f);
        public override bool Hunts => form.diet != Diet.Plants || angry > 0f;

        Vector3 Forward => new Vector3(Mathf.Sin(heading * Mathf.Deg2Rad), 0, Mathf.Cos(heading * Mathf.Deg2Rad));
        public Vector3 Mouth => Pos + Forward * (Length * 0.44f);

        public static Animal Spawn(Form f, Vector3 pos, bool isPlayer)
        {
            var go = Models.Body(f, null);
            go.name = isPlayer ? "Player " + f.name : f.name;
            go.transform.position = pos;
            var a = go.AddComponent<Animal>();
            a.form = f;
            a.isPlayer = isPlayer;
            a.rig = go.GetComponent<Rig>();
            a.heading = Random.value * 360f;
            a.build = isPlayer ? 1f : Random.Range(0.88f, 1.08f);
            a.hp = a.MaxHp;
            a.MakeHalo();
            return a;
        }

        public override bool Wants(Item item) => item.Food;

        /// <summary>Everything is edible, but the wrong diet gives much less.</summary>
        public float ValueOf(Item item)
        {
            bool fits = form.diet == Diet.Any || form.diet == Diet.Plants == item.plant;
            return item.value * (fits ? 1f : 0.3f);
        }

        public override bool Touches(Morsel m)
        {
            float reach = Length * 0.16f + m.Size;
            return (m.Pos - Mouth).sqrMagnitude < reach * reach || (m.Pos - Pos).sqrMagnitude < reach * reach;
        }

        public override void Take(Morsel m)
        {
            float v = ValueOf(m.item);
            hp = Mathf.Min(MaxHp, hp + MaxHp * 0.015f * v);
            if (isPlayer)
            {
                rig.Bite();
                Sfx.Eat();
                FX.Burst(m.Pos, m.item.color, 5, 0.5f + Length * 0.1f);
                GameManager.I.Grow(v);
            }
            World.Release(m);
        }

        public override void Tick(float dt)
        {
            TickCommon(dt);
            biteTimer -= dt;
            calm += dt;
            angry -= dt;
            float top = form.speed * (1f + 0.045f * Muscles) * (isPlayer ? 1f : 0.87f);
            float speed = top * (surging ? 1.55f : 1f);
            Vector3 want = new Vector3(move.x, 0, move.y) * speed;
            bool sea = form.realm == Realm.Sea;
            vel = Vector3.MoveTowards(vel, want, speed * (sea ? 2.2f : 4f) * dt);
            Vector3 next = World.PushOut(this, Pos + vel * dt);
            Pos = next;

            if (vel.sqrMagnitude > 0.05f)
            {
                float to = Mathf.Atan2(vel.x, vel.z) * Mathf.Rad2Deg;
                heading = Mathf.LerpAngle(heading, to, 1f - Mathf.Exp(-(sea ? 5f : 8f) * dt));
            }
            transform.rotation = Quaternion.Euler(0, heading, 0);
            transform.localScale = Vector3.one * Length;
            rig.Pose(vel.magnitude / top, dt);

            if (calm > 5f) hp = Mathf.Min(MaxHp, hp + MaxHp * 0.05f * dt);
            TickHalo(sea ? -Length * 0.18f : 0.06f);
        }

        /// <summary>Distance from this animal's mouth to the other one's body, measured to its nose-to-tail line.</summary>
        float Reach(Animal o)
        {
            Vector3 f = o.Forward * (o.Length * 0.4f), a = o.Pos - f, ab = f * 2f;
            float t = Mathf.Clamp01(Vector3.Dot(Mouth - a, ab) / ab.sqrMagnitude);
            return (a + ab * t - Mouth).magnitude - o.Length * 0.12f;
        }

        public void TryBite(Animal o)
        {
            if (biteTimer > 0f || o.safeFor > 0f || dead || o.dead || Kin(o)) return;
            // Rivals only bite what they are after. The player bites everything in reach, except its own species.
            if (!isPlayer && !(brain != null && brain.Target == o) && !(angry > 0f && attacker == o)) return;
            if (Reach(o) > Length * 0.13f + 0.15f) return;
            biteTimer = 0.6f;
            rig.Bite();
            o.Hurt(Bite * Random.Range(0.85f, 1.15f) * (surging ? 1.25f : 1f), this);
        }

        public void Hurt(float dmg, Animal by)
        {
            hp -= dmg;
            calm = 0f;
            attacker = by;
            angry = 6f;
            rig.Flash();
            Vector3 away = Pos - by.Pos;
            away.y = 0;
            vel += away.normalized * Mathf.Min(6f, 2.5f * by.Length / Length);
            FX.Burst(Pos + Vector3.up * (Length * 0.1f), new Color(0.85f, 0.15f, 0.15f), 7, 0.5f + Length * 0.12f);
            if (isPlayer || by.isPlayer) Sfx.Hit();
            if (isPlayer)
            {
                CameraRig.Shake(0.4f);
                GameManager.I.OnHurt();
            }
            if (hp <= 0f) World.Kill(this, by);
        }
    }
}
