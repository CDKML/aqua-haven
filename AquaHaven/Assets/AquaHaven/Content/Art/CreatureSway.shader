// Lumi's tentacles and Bloo's tail (#85): URP's unlit sprite shader, bending only the part of the picture that hangs
// or trails. Driven per renderer by a MaterialPropertyBlock; without one the picture is untouched.
Shader "AquaHaven/Creature sway"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        // x: phase in radians; y: swing in UV; z: steady bend in UV, sideways.
        [HideInInspector] _Sway ("Sway", Vector) = (0, 0, 0, 0)
        // x: where the loose part starts, in UV; y: its length; z: 0 hangs down, 1 trails to the left; w: how far its
        // tip lags behind, in radians.
        [HideInInspector] _Part ("Part", Vector) = (0, 1, 0, 0)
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
                float4 _Sway;
                float4 _Part;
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
                float tail = _Part.z;
                float loose = saturate((_Part.x - lerp(input.uv.y, input.uv.x, tail)) / _Part.y);
                float swing = sin(_Sway.x - loose * _Part.w) * _Sway.y * loose;
                input.uv.x += (swing + _Sway.z * loose) * (1 - tail);
                // A tail beats toward and away from us, so it shortens as it swings, and its tip lifts a little.
                float shorten = 1 + 5 * abs(_Sway.y) * (0.5 + 0.5 * sin(_Sway.x));
                input.uv.x = lerp(input.uv.x, _Part.x - (_Part.x - input.uv.x) * shorten, tail * step(input.uv.x, _Part.x));
                input.uv.y += swing * tail;
                return CommonUnlitFragment(input, input.color);
            }
            ENDHLSL
        }
    }
}
