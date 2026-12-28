// The backdrop under everything, drawn from noise in world space: glowing fluid, sea floor or grassland.
Shader "Evolution/Ground"
{
    Properties
    {
        _A("Colour A", Color) = (0,0,0,1)
        _B("Colour B", Color) = (0,0,0,1)
        _C("Colour C", Color) = (0,0,0,1)
        _Mode("0 fluid, 1 sea floor, 2 land", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Evo.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _A, _B, _C;
                float _Mode;
            CBUFFER_END
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 v : POSITION)
            {
                V o;
                o.w = TransformObjectToWorld(v.xyz);
                o.p = TransformWorldToHClip(o.w);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.w.xz;
                float t = _Time.y;
                if (_Mode < 0.5)
                {
                    float2 q = p * 0.045;
                    float2 warp = float2(Fbm(q + t * 0.03), Fbm(q + 5.2 - t * 0.025));
                    float f = Fbm(q + warp * 1.8);
                    float3 c = lerp(_A.rgb, _B.rgb, smoothstep(0.3, 0.75, f));
                    c += _C.rgb * pow(saturate(1.0 - abs(f - 0.5) * 9.0), 2.0) * 0.22;
                    return half4(c, 1);
                }
                float big = Fbm(p * 0.06), fine = Fbm(p * 0.9);
                float3 col = lerp(_A.rgb, _B.rgb, smoothstep(0.35, 0.65, big));
                if (_Mode < 1.5)
                {
                    float ripple = sin(p.x * 1.2 + Fbm(p * 0.25) * 9.0) * 0.5 + 0.5;     // sand ripples
                    col *= 0.82 + 0.13 * ripple + 0.12 * fine;
                }
                else
                {
                    col = lerp(col, _C.rgb, smoothstep(0.58, 0.72, Fbm(p * 0.11 + 31.0)));   // bare earth
                    col *= 0.72 + 0.5 * fine;
                }
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                col *= l.color * l.direction.y * lerp(0.35, 1.0, l.shadowAttenuation) + _EvoSky.rgb;
                col += _EvoCaustics * Caustic(p * 0.7) * _C.rgb * 0.3;
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
