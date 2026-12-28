using UnityEngine;

namespace Evo
{
    /// <summary>A loose item drifting in the world. Whoever pulls hardest gets it.</summary>
    public class Morsel : MonoBehaviour
    {
        public Item item;
        public Form from;           // the species these remains came from, or null
        public Vector3 vel;
        public float age;
        Vector3 drift;
        float turnAt, size;
        Transform body;

        public Vector3 Pos => transform.position;
        /// <summary>Radius in the world.</summary>
        public float Size => item.Food ? 0.35f * size : item.radius;

        public static Morsel Create(Item item, Transform parent)
        {
            var go = Models.Of(item, parent);
            var m = go.AddComponent<Morsel>();
            m.item = item;
            m.body = go.transform.Find("Body");
            return m;
        }

        public void Place(Vector3 pos, float scale, Vector3 push)
        {
            transform.position = pos;
            transform.localScale = Vector3.one * scale;
            size = scale;
            vel = push;
            from = null;
            age = 0f;
            turnAt = 0f;
            body.localRotation = Quaternion.Euler(0, Random.value * 360f, 0);
            gameObject.SetActive(true);
        }

        public void Tick(float dt)
        {
            age += dt;
            if (age > turnAt)
            {
                turnAt = age + Random.Range(1f, 3f);
                Vector2 d = Random.insideUnitCircle * (item.Food ? item.swims ? 1.4f * size : 0.12f : 0.7f);
                drift = new Vector3(d.x, 0, d.y);
            }
            bool still = item.Food && !item.swims && World.Realm == Realm.Land;
            vel = Vector3.Lerp(vel, still ? Vector3.zero : drift, 1f - Mathf.Exp(-1.6f * dt));
            transform.position += vel * dt;
            if (item.swims)
            {
                if (vel.sqrMagnitude > 0.01f) body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.LookRotation(new Vector3(vel.x, 0, vel.z)), 6f * dt);
            }
            else if (!still) body.Rotate(0, 25f * dt, 0, Space.Self);
        }
    }
}
