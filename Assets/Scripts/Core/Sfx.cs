using System;
using UnityEngine;

namespace Evo
{
    /// <summary>Synthesized sounds and a soft background chord per realm. No audio files.</summary>
    public static class Sfx
    {
        public static bool Muted;
        const int Rate = 22050;
        static AudioSource src, pad;
        static readonly AudioClip[] pads = new AudioClip[4];
        static AudioClip pickup, eat, hit, die, evolve, point, click, crash;

        public static void Init(GameObject host)
        {
            src = host.AddComponent<AudioSource>();
            src.playOnAwake = false;
            pad = host.AddComponent<AudioSource>();
            pad.loop = true;
            pad.volume = 0.32f;
            pickup = Tone(0.16f, t => 520f + 180f * t, 0f, 0.26f);
            eat = Tone(0.11f, t => Mathf.Lerp(420f, 240f, t), 0.35f, 0.3f);
            hit = Tone(0.28f, t => Mathf.Lerp(260f, 60f, t), 0.5f, 0.45f);
            die = Tone(0.9f, t => Mathf.Lerp(330f, 70f, t), 0.15f, 0.4f);
            evolve = Tone(1.3f, t => t < 0.2f ? 392f : t < 0.4f ? 523f : t < 0.6f ? 659f : t < 0.8f ? 784f : 1046f, 0f, 0.35f);
            point = Tone(0.35f, t => t < 0.45f ? 784f : 1175f, 0f, 0.26f);
            click = Tone(0.08f, t => 700f, 0f, 0.2f);
            crash = Tone(0.3f, t => Mathf.Lerp(140f, 50f, t), 0.8f, 0.4f);
        }

        static AudioClip Tone(float dur, Func<float, float> freq, float noise, float vol)
        {
            int n = Mathf.CeilToInt(dur * Rate);
            var data = new float[n];
            var rng = new System.Random(n);
            float phase = 0f, lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                phase += freq(t) / Rate;
                float w = Mathf.Sin(phase * Mathf.PI * 2f) * 0.8f + Mathf.Sin(phase * Mathf.PI * 4f) * 0.2f;
                lp += ((float)(rng.NextDouble() * 2.0 - 1.0) - lp) * 0.35f;
                float env = Mathf.Min(1f, t * 60f) * (1f - t) * (1f - t);
                data[i] = (w * (1f - noise) + lp * noise * 1.6f) * env * vol;
            }
            var clip = AudioClip.Create("sfx", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Slowly breathing chord. All waves fit the length exactly, so the loop has no click.</summary>
        static AudioClip Chord(float[] notes)
        {
            const float len = 12f;
            int n = (int)(len * Rate);
            var data = new float[n];
            for (int k = 0; k < notes.Length; k++)
            {
                float f = Mathf.Round(notes[k] * len) / len, lfo = (k % 3 + 1) / len;
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)Rate;
                    float breathe = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * lfo * t + k * 1.7f);
                    float cycle = f * t;
                    cycle -= Mathf.Floor(cycle);
                    data[i] += (Mathf.Sin(2f * Mathf.PI * cycle) + 0.25f * Mathf.Sin(4f * Mathf.PI * cycle)) * breathe * 0.16f;
                }
            }
            var clip = AudioClip.Create("pad", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static void Ambience(Realm r)
        {
            int i = (int)r;
            if (pads[i] == null)
                pads[i] = Chord(r == Realm.Soup ? new[] { 65.4f, 98f, 155.6f, 233.1f } : r == Realm.Cell ? new[] { 73.4f, 110f, 174.6f, 261.6f } :
                    r == Realm.Sea ? new[] { 58.3f, 87.3f, 146.8f, 220f } : new[] { 98f, 146.8f, 196f, 246.9f });
            if (pad.clip != pads[i])
            {
                pad.clip = pads[i];
                pad.Play();
            }
            Apply();
        }

        public static void Apply() => pad.mute = Muted;

        static void Play(AudioClip c, float pitch = 1f)
        {
            if (Muted || src == null) return;
            src.pitch = pitch;
            src.PlayOneShot(c);
        }

        /// <summary>Rises as the recipe fills up.</summary>
        public static void Pickup(float progress) => Play(pickup, 0.8f + progress * 0.8f);
        public static void Eat() => Play(eat, UnityEngine.Random.Range(0.9f, 1.15f));
        public static void Hit() => Play(hit);
        public static void Die() => Play(die);
        public static void Evolve() => Play(evolve);
        public static void Point() => Play(point);
        public static void Click() => Play(click);
        public static void Crash() => Play(crash);
    }
}
