// Unlit see-through colour, for rings on the ground.
Shader "Evolution/Flat"
{
    Properties { _BaseColor("Colour", Color) = (1,1,1,0.5) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
            CBUFFER_END
            struct A { float4 v : POSITION; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float4 c : COLOR; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.v.xyz); o.c = i.c; return o; }
            half4 frag(V i) : SV_Target { return i.c * _BaseColor; }
            ENDHLSL
        }
    }
}
