// Everything solid: atoms, animals, plants. Colours come from the mesh. The body can bend in a travelling wave.
Shader "Evolution/Creature"
{
    Properties
    {
        _BaseColor("Tint", Color) = (1,1,1,1)
        _Gloss("Gloss", Range(0,1)) = 0.35
        _Rim("Rim light", Range(0,2)) = 0.5
        _Emission("Emission", Color) = (0,0,0,0)
        _SeeThrough("Opens up in front of the player", Float) = 0
        _Bend("Bend: amount, waves, phase, vertical", Vector) = (0,0,0,0)
        _BendRange("Bend: head z, 1/length", Vector) = (0,1,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Evo.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor, _Emission, _Bend, _BendRange;
            float _Gloss, _Rim, _SeeThrough;
        CBUFFER_END
        float4 _EvoPlayer;      // position and size

        float3 BendIt(float3 p)
        {
            float w = saturate((_BendRange.x - p.z) * _BendRange.y);
            float o = sin(_Bend.z + p.z * _Bend.y) * _Bend.x * (0.12 + w * w);
            return p + (_Bend.w > 0.5 ? float3(0, o, 0) : float3(o, 0, 0));
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 c : COLOR; };
            V vert(A i)
            {
                V o;
                o.w = TransformObjectToWorld(BendIt(i.v.xyz));
                o.p = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(i.n);
                o.c = float4(SRGBToLinear(i.c.rgb), 1);      // mesh colours are written as they look
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                if (_SeeThrough > 0.5)
                {
                    // Trees between the camera and the player turn into a fine mesh.
                    float3 ray = GetCameraPositionWS() - _EvoPlayer.xyz, d = i.w - _EvoPlayer.xyz;
                    float along = dot(d, ray) / dot(ray, ray);
                    float off = length(d - ray * along) / _EvoPlayer.w;
                    float2 q = fmod(floor(i.p.xy), 2.0);
                    if (along > 0.0) clip(smoothstep(0.7, 1.3, off) - (q.x * 0.5 + q.y * 0.25 + 0.12));
                }
                float3 n = normalize(i.n), v = normalize(GetCameraPositionWS() - i.w);
                float3 albedo = i.c.rgb * _BaseColor.rgb;
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                float nl = saturate(dot(n, l.direction) * 0.8 + 0.2) * lerp(0.35, 1.0, l.shadowAttenuation);
                float3 col = albedo * (l.color * nl + lerp(_EvoGround.rgb, _EvoSky.rgb, n.y * 0.5 + 0.5));
                float3 h = normalize(l.direction + v);
                col += l.color * pow(saturate(dot(n, h)), lerp(8, 90, _Gloss)) * _Gloss * 0.7;
                float rim = pow(1.0 - saturate(dot(n, v)), 3.0);
                col += rim * _Rim * _EvoSky.rgb * (albedo + 0.25);
                col += _EvoCaustics * Caustic(i.w.xz * 0.8) * saturate(n.y) * (albedo + 0.1) * 0.7;
                col += _Emission.rgb;
                return half4(col, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A { float4 v : POSITION; float3 n : NORMAL; };
            float4 vert(A i) : SV_POSITION
            {
                float3 w = TransformObjectToWorld(BendIt(i.v.xyz));
                float4 p = TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(i.n), _LightDirection));
                #if UNITY_REVERSED_Z
                p.z = min(p.z, UNITY_NEAR_CLIP_VALUE);
                #else
                p.z = max(p.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return p;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
