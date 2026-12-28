using UnityEngine;

namespace Evo
{
    /// <summary>Decides for every rival, and for the player during the automated test: flee, hunt, gather or wander.</summary>
    public class Brain
    {
        readonly Organism me;
        readonly float courage;         // how eagerly it hunts
        float thinkIn, chaseTime, restTime;
        Vector2 wander = Random.insideUnitCircle.normalized;

        public Organism Target { get; private set; }

        public Brain(Organism me, float courage)
        {
            this.me = me;
            this.courage = courage;
            thinkIn = Random.value * 0.25f;
        }

        public void Tick(float dt)
        {
            chaseTime = Target != null ? chaseTime + dt : 0f;
            restTime -= dt;
            thinkIn -= dt;
            if (thinkIn > 0f) return;
            thinkIn = 0.18f + Random.value * 0.08f;
            Think();
        }

        void Think()
        {
            Target = null;
            me.surge = false;
            float sense = me.Sense;

            Organism threat = null, prey = null;
            float nearThreat = sense, nearPrey = sense;
            foreach (var o in World.Organisms)
            {
                if (o == me || o.dead) continue;
                float d = (o.Pos - me.Pos).magnitude - o.Radius - me.Radius;
                bool after = o is Animal && o.brain != null && o.brain.Target == me;
                if (o.Beats(me) && o.Hunts && (o.isPlayer || o is Cluster || after || d < sense * 0.45f))
                {
                    if (d < nearThreat) { nearThreat = d; threat = o; }
                }
                else if (me.Hunts && o.safeFor <= 0f && (me.Beats(o) || me is Animal a && a.attacker == o && me.Power > o.Power * 0.8f) && d < nearPrey)
                {
                    nearPrey = d;
                    prey = o;
                }
            }

            if (threat != null && nearThreat < sense * 0.6f)
            {
                Vector3 away = (me.Pos - threat.Pos).normalized;
                // A slight sideways turn, so that prey does not run in a perfectly straight line.
                away += Vector3.Cross(Vector3.up, away) * wander.x * 0.45f;
                Go(away, nearThreat < sense * 0.25f && me.stamina > 0.3f);
                return;
            }

            if (chaseTime > 7f) restTime = 5f;
            if (prey != null && restTime <= 0f && nearPrey < sense * courage)
            {
                Target = prey;
                Vector3 aim = prey.Pos + prey.vel * Mathf.Clamp(nearPrey * 0.1f, 0f, 0.6f) - me.Pos;
                Go(aim, nearPrey < sense * 0.3f && nearPrey > 0.3f && me.stamina > 0.5f);
                return;
            }

            Morsel best = null;
            float bestScore = 0f;
            float range = sense * 1.3f;
            var animal = me as Animal;
            var cluster = me as Cluster;
            foreach (var m in World.Morsels)
            {
                float d = (m.Pos - me.Pos).magnitude;
                if (d > range || !me.Wants(m)) continue;
                float worth = 1f;
                if (animal != null) worth = animal.ValueOf(m.item);
                else foreach (var n in me.form.needs) if (n.item == m.item.id && cluster.Count(n.item) >= n.count) worth = 0.15f;
                float score = worth / (1.5f + d);
                if (score > bestScore) { bestScore = score; best = m; }
            }
            if (best != null)
            {
                Go(best.Pos - me.Pos, me.isPlayer && me is Cluster && me.stamina > 0.9f);
                return;
            }

            if (Random.value < 0.06f) wander = Random.insideUnitCircle.normalized;
            me.move = wander * 0.7f;
        }

        void Go(Vector3 dir, bool surge)
        {
            dir.y = 0f;
            me.move = dir.sqrMagnitude < 0.02f ? Vector2.zero : new Vector2(dir.x, dir.z).normalized;
            me.surge = surge;
        }
    }
}
