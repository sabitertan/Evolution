using UnityEngine;

namespace Evo
{
    /// <summary>Anything that competes: the player and every rival, from atoms to whales.</summary>
    public abstract class Organism : MonoBehaviour
    {
        public Form form;
        public bool isPlayer;
        public Brain brain;

        // Set by the player's input or by the brain.
        public Vector2 move;
        public bool surge;

        public Vector3 vel;
        public float stamina = 1f;
        public bool dead;
        public float safeFor = 2.5f;        // seconds of protection after appearing

        protected bool surging;
        float exhausted;
        Transform halo;
        Material haloMat;

        public Vector3 Pos { get => transform.position; set => transform.position = value; }
        public abstract float Radius { get; }
        /// <summary>Who wins. Compared between two organisms.</summary>
        public abstract float Power { get; }
        public abstract float Sense { get; }
        public abstract float PullRadius { get; }
        public bool Surging => surging;
        public virtual bool Hunts => true;

        /// <summary>Animals of the same species leave each other alone. Molecules and cells still compete with their own kind.</summary>
        public bool Kin(Organism o) => !form.Micro && o.form == form;

        public bool Beats(Organism o) => !Kin(o) && Power > o.Power * World.Edge;

        /// <summary>Does this organism want that item?</summary>
        public abstract bool Wants(Item item);
        /// <summary>The same for one piece in the world: nobody eats the remains of its own species.</summary>
        public bool Wants(Morsel m) => Wants(m.item) && (m.from == null || m.from != form);
        public abstract void Take(Morsel m);
        public abstract bool Touches(Morsel m);
        public abstract void Tick(float dt);

        protected void TickCommon(float dt)
        {
            safeFor -= dt;
            exhausted -= dt;
            surging = surge && stamina > 0f && exhausted <= 0f;
            stamina = Mathf.Clamp01(stamina + (surging ? -dt / 2.6f : dt / (isPlayer ? 4.5f - Mathf.Min(2.5f, World.Traits.nerves * 0.2f) : 6f)));
            if (stamina <= 0f) exhausted = 1.2f;
        }

        // ------------------------------------------------------------ halo: who is prey, who is danger

        protected void MakeHalo()
        {
            halo = Kit.Part(transform, "Halo", Kit.Halo(isPlayer ? 0.05f : 0.09f), Mats.Flat(Color.white), Vector3.zero, Vector3.one).transform;
            haloMat = new Material(halo.GetComponent<MeshRenderer>().sharedMaterial);
            halo.GetComponent<MeshRenderer>().sharedMaterial = haloMat;
        }

        protected void TickHalo(float y)
        {
            if (halo == null) return;
            halo.position = Pos + Vector3.up * y;
            halo.rotation = Quaternion.identity;
            float r = isPlayer ? PullRadius : Radius * 1.25f + 0.25f;
            var ls = transform.lossyScale;
            halo.localScale = Vector3.one * (r / Mathf.Max(0.001f, ls.x));
            Color c;
            if (isPlayer) c = new Color(0.55f, 0.95f, 1f, surging ? 0.65f : 0.22f);
            else
            {
                var p = World.Player;
                if (p == null || p.dead) c = Color.clear;
                else if (Kin(p)) c = new Color(0.8f, 0.9f, 1f, 0.3f);
                else if (Beats(p) && Hunts) c = new Color(1f, 0.25f, 0.2f, 0.75f);
                else if (p.Beats(this) && p.Hunts) c = new Color(0.35f, 1f, 0.45f, 0.6f);
                else c = new Color(1f, 0.9f, 0.4f, 0.28f);
            }
            haloMat.SetColor(Mats.BaseColor, c);
        }

        protected virtual void OnDestroy()
        {
            if (haloMat != null) Destroy(haloMat);
        }
    }

    /// <summary>Body upgrades the player earns while growing. Kept for the whole lineage.</summary>
    [System.Serializable]
    public class Traits
    {
        public int nerves, muscles, bones;
        public int Total => nerves + muscles + bones;
    }
}
