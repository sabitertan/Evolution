using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>
    /// Shared materials. The base materials live in Resources (created by Evolution > Set Up Project),
    /// which keeps their shaders in player builds.
    /// </summary>
    public static class Mats
    {
        public static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        public static readonly int Emission = Shader.PropertyToID("_Emission");
        public static readonly int Bend = Shader.PropertyToID("_Bend");
        public static readonly int BendRange = Shader.PropertyToID("_BendRange");

        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        static Material Get(string key, string baseName, out bool isNew)
        {
            isNew = !cache.TryGetValue(key, out var m) || m == null;
            if (isNew) cache[key] = m = new Material(Resources.Load<Material>(baseName));
            return m;
        }

        /// <summary>Solid surface; the colours come from the mesh.</summary>
        public static Material Solid(float gloss = 0.35f, float rim = 0.5f, float glow = 0f)
        {
            var m = Get("S" + gloss.ToString("F2") + rim.ToString("F2") + glow.ToString("F2"), "Evo_Creature", out bool isNew);
            if (isNew)
            {
                m.SetFloat("_Gloss", gloss);
                m.SetFloat("_Rim", rim);
                m.SetColor(Emission, Color.white * glow);
            }
            return m;
        }

        /// <summary>Scenery that opens up where it would hide the player.</summary>
        public static Material Scenery()
        {
            var m = Get("Scenery", "Evo_Creature", out bool isNew);
            if (isNew)
            {
                m.SetFloat("_Gloss", 0.12f);
                m.SetFloat("_Rim", 0.3f);
                m.SetFloat("_SeeThrough", 1f);
            }
            return m;
        }

        public static Material Membrane(Color c, float alpha, float wobble = 0.05f)
        {
            c.a = alpha;
            var m = Get("M" + ColorUtility.ToHtmlStringRGBA(c) + wobble.ToString("F3"), "Evo_Membrane", out bool isNew);
            if (isNew)
            {
                m.SetColor(BaseColor, c);
                m.SetFloat("_Wobble", wobble);
            }
            return m;
        }

        public static Material Flat(Color c)
        {
            var m = Get("F" + ColorUtility.ToHtmlStringRGBA(c), "Evo_Flat", out bool isNew);
            if (isNew) m.SetColor(BaseColor, c);
            return m;
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out var c) ? c : Color.magenta;
    }
}
