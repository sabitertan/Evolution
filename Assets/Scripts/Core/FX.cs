using UnityEngine;

namespace Evo
{
    /// <summary>All particle bursts, from one shared particle system.</summary>
    public static class FX
    {
        static ParticleSystem burst;

        public static void Init(Transform parent)
        {
            var go = new GameObject("Burst");
            go.transform.SetParent(parent, false);
            burst = go.AddComponent<ParticleSystem>();
            burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = burst.main;
            main.playOnAwake = false;
            main.loop = false;
            main.maxParticles = 500;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = burst.emission;
            emission.enabled = false;
            var size = burst.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.5f, 0.8f), new Keyframe(1, 0)));
            var damp = burst.limitVelocityOverLifetime;
            damp.enabled = true;
            damp.dampen = 0.08f;
            damp.limit = 0.2f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = Kit.Sphere;
            r.sharedMaterial = Resources.Load<Material>("Evo_Particle");
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        public static void Burst(Vector3 pos, Color c, int count, float scale = 1f)
        {
            for (int i = 0; i < count; i++)
                burst.Emit(new ParticleSystem.EmitParams
                {
                    position = pos + Random.insideUnitSphere * (0.25f * scale),
                    velocity = Random.insideUnitSphere * (4.5f * scale) + Vector3.up * scale,
                    startSize = Random.Range(0.05f, 0.14f) * scale,
                    startLifetime = Random.Range(0.4f, 0.9f),
                    startColor = Color.Lerp(c, Color.white, Random.value * 0.4f)
                }, 1);
        }
    }
}
