// See-through, wobbling skin with a bright edge: cell membranes, jellyfish bells, drifting bubbles.
Shader "Evolution/Membrane"
{
    Properties
    {
        _BaseColor("Colour", Color) = (0.4,1,0.8,0.15)
        _Edge("Edge brightness", Range(0,4)) = 1.4
        _Wobble("Wobble", Range(0,0.3)) = 0.05
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Edge, _Wobble;
            CBUFFER_END
            struct A { float4 v : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(A i)
            {
                V o;
                float3 q = i.v.xyz;
                float t = _Time.y * 1.6;
                q += i.n * _Wobble * (sin(q.x * 7 + t) + sin(q.z * 6 - t * 1.3) + sin(q.y * 5 + t * 0.7)) * 0.4;
                o.w = TransformObjectToWorld(q);
                o.p = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(i.n);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float f = 1.0 - saturate(dot(normalize(i.n), normalize(GetCameraPositionWS() - i.w)));
                float e = pow(f, 2.5);
                float3 c = _BaseColor.rgb * (0.55 + e * _Edge);
                return half4(c, saturate(_BaseColor.a + e * 0.85 * saturate(_BaseColor.a * 5)));
            }
            ENDHLSL
        }
    }
}
