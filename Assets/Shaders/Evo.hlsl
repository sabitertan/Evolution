#ifndef EVO_INCLUDED
#define EVO_INCLUDED
// Set once per realm by World: soft light from above and below, and how much sunlight ripples through water.
float4 _EvoSky, _EvoGround;
float _EvoCaustics;

float Hash21(float2 p)
{
    p = frac(p * float2(123.34, 345.45));
    p += dot(p, p + 34.345);
    return frac(p.x * p.y);
}

float Noise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(Hash21(i), Hash21(i + float2(1, 0)), f.x),
                lerp(Hash21(i + float2(0, 1)), Hash21(i + float2(1, 1)), f.x), f.y);
}

float Fbm(float2 p)
{
    float v = 0.0, a = 0.5;
    for (int i = 0; i < 4; i++) { v += a * Noise(p); p = p * 2.03 + 17.1; a *= 0.5; }
    return v;
}

// Thin moving bright lines, like light on a pool floor.
float Caustic(float2 p)
{
    float t = _Time.y * 0.35;
    float a = Noise(p + float2(t, -t * 0.7)), b = Noise(p * 1.3 - float2(t * 0.8, t) + 9.0);
    float l = saturate(1.0 - abs(a - b) * 9.0);
    return l * l;
}
#endif
