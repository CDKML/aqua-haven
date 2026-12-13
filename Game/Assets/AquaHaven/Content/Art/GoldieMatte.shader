Shader "AquaHaven/Matte paint"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct Painted { float4 position : SV_POSITION; half4 color : COLOR; };
            Painted Vert(float4 vertexOS : POSITION, half4 paint : COLOR)
            {
                Painted o;
                o.position = TransformObjectToHClip(vertexOS.xyz);
                o.color = paint;
                #ifndef UNITY_COLORSPACE_GAMMA
                o.color.rgb = SRGBToLinear(paint.rgb);
                #endif
                return o;
            }
            half4 Frag(Painted i) : SV_Target { return i.color; }
            ENDHLSL
        }
    }
}
