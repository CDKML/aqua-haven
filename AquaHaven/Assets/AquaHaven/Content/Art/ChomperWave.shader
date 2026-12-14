// Chomper's hit wave (#45): URP's unlit sprite shader, plus a ring that spreads from the tap point
// across his body and bends the texture as it passes. Driven per renderer by a MaterialPropertyBlock.
Shader "AquaHaven/Chomper wave"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        // xy: tap point in sprite UV; z: seconds since the hit; w: strength 0..1.
        [HideInInspector] _Hit ("Hit", Vector) = (0.5, 0.5, 0, 0)
        // x: ripples per UV unit (radians); y: ring speed in UV per second; z: bend in UV; w: ring width in UV.
        _Wave ("Wave", Vector) = (38, 1.5, 0.08, 0.17)
    }

    SubShader
    {
        Tags {"Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 color : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY SKINNED_SPRITE

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Hit;
                float4 _Wave;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonUnlitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 away = input.uv - _Hit.xy;
                float r = length(away) + 1e-4;
                float front = _Hit.z * _Wave.y;
                float band = exp(-pow((r - front) / _Wave.w, 2));
                // The bend pushes outward along the ring and fades with strength; zero strength leaves him untouched.
                input.uv -= (away / r) * sin((r - front) * _Wave.x) * band * _Wave.z * _Hit.w;
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
