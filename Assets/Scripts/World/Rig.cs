using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>Moves a built body: swimming wave, walking legs, flapping wings, pulsing bell, snapping head.</summary>
    public class Rig : MonoBehaviour
    {
        public Renderer body;
        public Transform bodyPivot, head, bell;
        public List<Transform> legs = new List<Transform>();
        public List<float> legPhase = new List<float>();
        public List<Transform> wings = new List<Transform>();
        public float bend = 0.05f, waves = 7f, headZ = 0.5f, invLength = 1f;
        public bool vertical;           // whales and dolphins beat their tail up and down
        public float swing = 28f;       // degrees
        public float fly;               // height above the ground
        public bool alwaysFlap;

        Material own;
        float phase, flash, bite;
        Vector3 headHome, pivotHome;

        void Awake()
        {
            phase = Random.value * 10f;
            if (head != null) headHome = head.localEulerAngles;
            if (bodyPivot != null) pivotHome = bodyPivot.localPosition;
            if (body == null) return;
            own = new Material(body.sharedMaterial);
            own.SetVector(Mats.BendRange, new Vector4(headZ, invLength, 0, 0));
            body.sharedMaterial = own;
            Pose(0.3f, 0f);
        }

        void OnDestroy()
        {
            if (own != null) Destroy(own);
        }

        public void Flash() => flash = 1f;
        public void Bite() => bite = 1f;

        /// <param name="effort">0 = resting, 1 = full speed, more when sprinting.</param>
        public void Pose(float effort, float dt)
        {
            phase += dt * (2f + effort * 9f);
            flash = Mathf.Max(0f, flash - dt * 5f);
            bite = Mathf.Max(0f, bite - dt * 5f);
            if (own != null)
            {
                own.SetVector(Mats.Bend, new Vector4(bend * (0.35f + 0.65f * Mathf.Min(1.4f, effort)), waves, phase, vertical ? 1f : 0f));
                own.SetColor(Mats.Emission, new Color(0.9f, 0.15f, 0.1f) * flash);
            }
            for (int i = 0; i < legs.Count; i++)
                legs[i].localRotation = Quaternion.Euler(Mathf.Sin(phase + legPhase[i] * Mathf.PI * 2f) * swing * Mathf.Min(1.2f, effort), 0f, 0f);
            float flap = alwaysFlap || effort > 1.05f ? Mathf.Sin(phase * 0.8f) * 32f + 8f : -4f;
            for (int i = 0; i < wings.Count; i++) wings[i].localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -flap : flap);
            if (head != null)
                head.localEulerAngles = headHome + new Vector3(Mathf.Sin(phase * 2f) * 2.5f * effort - Mathf.Sin(bite * Mathf.PI) * 26f, 0f, 0f);
            if (bell != null)
            {
                float p = Mathf.Sin(phase * 0.7f);
                bell.localScale = new Vector3(1f + p * 0.1f, 1f + p * 0.1f, 1f - p * 0.12f);
            }
            if (bodyPivot != null)
                bodyPivot.localPosition = pivotHome + Vector3.up * (fly + (legs.Count > 0 ? Mathf.Abs(Mathf.Sin(phase)) * 0.018f * effort : 0f));
        }
    }

    /// <summary>Slow constant turn, for electron orbits and drifting parts.</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 speed;
        void Update() => transform.Rotate(speed * Time.deltaTime, Space.Self);
    }
}
