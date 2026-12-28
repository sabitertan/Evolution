using System;
using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>One cross-section of a tube: where it is, half its width and half its height.</summary>
    public struct Ring
    {
        public Vector3 p;
        public float rx, ry;
        public Ring(float x, float y, float z, float rx, float ry) { p = new Vector3(x, y, z); this.rx = rx; this.ry = ry; }
        public Ring(Vector3 p, float r) { this.p = p; rx = ry = r; }
    }

    /// <summary>Builds one smooth, vertex-coloured mesh out of tubes, blobs and fins.</summary>
    public class Kit
    {
        /// <summary>Colour from the position along the tube (0..1) and the direction around it.</summary>
        public delegate Color Paint(float along, Vector3 around);

        readonly List<Vector3> v = new List<Vector3>();
        readonly List<Color> c = new List<Color>();
        readonly List<int> t = new List<int>();

        public static Paint Plain(Color col) => (a, d) => col;
        public static Paint Two(Color top, Color belly) => (a, d) => Color.Lerp(belly, top, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.45f, 0.05f, d.y)));
        public static Paint Bands(Color top, Color belly, Color band, float count) => (a, d) =>
            d.y > -0.1f && Mathf.Repeat(a * count, 1f) < 0.4f ? band : Two(top, belly)(a, d);

        /// <summary>A closed tube through the rings, smoothed between them.</summary>
        public Kit Loft(Paint paint, int seg, params Ring[] rings)
        {
            const int sub = 4;
            int n = (rings.Length - 1) * sub + 1;
            var r = new Ring[n];
            for (int i = 0; i < n; i++)
            {
                int k = Mathf.Min(i / sub, rings.Length - 2);
                float f = i / (float)sub - k;
                Ring a = rings[Mathf.Max(0, k - 1)], b = rings[k], d = rings[k + 1], e = rings[Mathf.Min(rings.Length - 1, k + 2)];
                r[i].p = new Vector3(Cat(a.p.x, b.p.x, d.p.x, e.p.x, f), Cat(a.p.y, b.p.y, d.p.y, e.p.y, f), Cat(a.p.z, b.p.z, d.p.z, e.p.z, f));
                r[i].rx = Mathf.Max(0.0005f, Cat(a.rx, b.rx, d.rx, e.rx, f));
                r[i].ry = Mathf.Max(0.0005f, Cat(a.ry, b.ry, d.ry, e.ry, f));
            }

            int start = v.Count;
            Vector3 first = (r[1].p - r[0].p).normalized;
            Vector3 side = Mathf.Abs(first.x) > 0.8f ? Vector3.forward : Vector3.right;
            for (int i = 0; i < n; i++)
            {
                Vector3 along = (r[Mathf.Min(n - 1, i + 1)].p - r[Mathf.Max(0, i - 1)].p).normalized;
                side = (side - along * Vector3.Dot(side, along)).normalized;    // carried along, so the tube never twists
                Vector3 up = Vector3.Cross(along, side);
                for (int s = 0; s < seg; s++)
                {
                    float a = Mathf.PI * 2f * s / seg;
                    Vector3 o = side * (Mathf.Cos(a) * r[i].rx) + up * (Mathf.Sin(a) * r[i].ry);
                    v.Add(r[i].p + o);
                    c.Add(paint(i / (n - 1f), o.normalized));
                }
            }
            for (int i = 0; i < n - 1; i++)
            for (int s = 0; s < seg; s++)
            {
                int A = start + i * seg + s, B = start + i * seg + (s + 1) % seg;
                Tri(A, B, A + seg);
                Tri(B, B + seg, A + seg);
            }
            Cap(r[0].p, start, seg, true, paint(0f, -first));
            Cap(r[n - 1].p, start + (n - 1) * seg, seg, false, paint(1f, first));
            return this;
        }

        void Cap(Vector3 p, int ring, int seg, bool front, Color col)
        {
            int m = v.Count;
            v.Add(p);
            c.Add(col);
            for (int s = 0; s < seg; s++)
            {
                int a = ring + s, b = ring + (s + 1) % seg;
                if (front) Tri(m, b, a); else Tri(m, a, b);
            }
        }

        static float Cat(float a, float b, float c, float d, float t) =>
            0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t);

        void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }

        public Kit Blob(Vector3 p, Vector3 half, Paint paint, Quaternion? rot = null, int seg = 14, int rows = 9)
        {
            Quaternion q = rot ?? Quaternion.identity;
            int start = v.Count;
            for (int y = 0; y <= rows; y++)
            for (int s = 0; s < seg; s++)
            {
                float a = Mathf.PI * y / rows, b = Mathf.PI * 2f * s / seg;
                var d = new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b));
                v.Add(p + q * Vector3.Scale(d, half));
                c.Add(paint(y / (float)rows, q * d));
            }
            for (int y = 0; y < rows; y++)
            for (int s = 0; s < seg; s++)
            {
                int A = start + y * seg + s, B = start + y * seg + (s + 1) % seg;
                if (y > 0) Tri(A, B, B + seg);
                if (y < rows - 1) Tri(A, B + seg, A + seg);
            }
            return this;
        }

        public Kit Ball(Vector3 p, float r, Color col) => Blob(p, Vector3.one * r, Plain(col));
        public Kit Ball(float x, float y, float z, float r, Color col) => Ball(new Vector3(x, y, z), r, col);

        /// <summary>White of the eye with a dark pupil facing outwards.</summary>
        public Kit Eyes(float x, float y, float z, float r)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                Blob(new Vector3(x * s, y, z), Vector3.one * r, Plain(Color.white), null, 10, 6);
                Blob(new Vector3((x + r * 0.45f) * s, y + r * 0.25f, z + r * 0.3f), Vector3.one * (r * 0.72f), Plain(new Color(0.03f, 0.03f, 0.05f)), null, 10, 6);
            }
            return this;
        }

        /// <summary>A pointed cone: teeth, horns, claws.</summary>
        public Kit Spike(Vector3 from, Vector3 to, float r, Color col, Vector3 curve = default) =>
            Loft(Plain(col), 8, new Ring(from, r), new Ring(Vector3.Lerp(from, to, 0.55f) + curve, r * 0.6f), new Ring(to, 0.001f));

        /// <summary>A thin plate through the outline points, a little thicker in the middle.</summary>
        public Kit Fin(Color col, float thick, params Vector3[] p) => Fin(col, col, thick, p);

        public Kit Fin(Color col, Color edge, float thick, params Vector3[] p)
        {
            Vector3 mid = Vector3.zero, n = Vector3.zero;
            for (int i = 0; i < p.Length; i++)
            {
                mid += p[i] / p.Length;
                n += Vector3.Cross(p[i], p[(i + 1) % p.Length]);
            }
            n.Normalize();
            for (int s = -1; s <= 1; s += 2)
            {
                int m = v.Count;
                v.Add(mid + n * (thick * s));
                c.Add(col);
                for (int i = 0; i < p.Length; i++)
                {
                    v.Add(p[i] + n * (thick * 0.15f * s));
                    c.Add(i == 0 ? col : edge);
                }
                for (int i = 0; i < p.Length; i++)
                {
                    int a = m + 1 + i, b = m + 1 + (i + 1) % p.Length;
                    if (s > 0) Tri(m, a, b); else Tri(m, b, a);
                }
            }
            return this;
        }

        /// <summary>Runs the same build for the left (-1) and right (+1) side.</summary>
        public Kit Both(Action<float> build)
        {
            build(-1f);
            build(1f);
            return this;
        }

        public Mesh Mesh(string name)
        {
            var m = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            m.SetVertices(v);
            m.SetColors(c);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        public GameObject Make(Transform parent, string name, Material mat, Vector3 pos = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = Mesh(name);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        // ------------------------------------------------------------ shared meshes

        static Mesh sphere;
        static readonly Dictionary<int, Mesh> rings = new Dictionary<int, Mesh>();

        /// <summary>Radius 1.</summary>
        public static Mesh Sphere => sphere != null ? sphere : sphere =
            new Kit().Blob(Vector3.zero, Vector3.one, Plain(Color.white), null, 28, 18).Mesh("Sphere");

        /// <summary>Flat ring on the ground, outer radius 1, fading inwards.</summary>
        public static Mesh Halo(float width)
        {
            int key = Mathf.RoundToInt(width * 1000f);
            if (rings.TryGetValue(key, out var m) && m != null) return m;
            const int n = 64;
            var vs = new List<Vector3>(); var cs = new List<Color>(); var ts = new List<int>();
            for (int i = 0; i <= n; i++)
            {
                float a = Mathf.PI * 2f * i / n;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                vs.Add(d * (1f - width)); cs.Add(new Color(1, 1, 1, 0));
                vs.Add(d * (1f - width * 0.12f)); cs.Add(Color.white);
                vs.Add(d); cs.Add(new Color(1, 1, 1, 0));
            }
            for (int i = 0; i < n * 3; i += 3)
            for (int k = 0; k < 2; k++)
                ts.AddRange(new[] { i + k, i + k + 1, i + k + 3, i + k + 1, i + k + 4, i + k + 3 });
            m = new Mesh { name = "Halo" };
            m.SetVertices(vs); m.SetColors(cs); m.SetTriangles(ts, 0);
            m.RecalculateBounds();
            return rings[key] = m;
        }

        public static GameObject Part(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            return go;
        }
    }
}
