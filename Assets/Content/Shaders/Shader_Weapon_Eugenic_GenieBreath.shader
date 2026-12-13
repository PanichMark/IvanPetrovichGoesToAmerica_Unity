Shader "Custom/EugenicGenie_Shader"
{
    Properties
    {
        [MainTexture] _BaseMap ("Color Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _ScrollSpeed ("Scroll Speed (Negative = Right to Left)", Range(-10, 10)) = -0.1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                float _ScrollSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);

                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.positionCS = positionInputs.positionCS;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 scrollingUV = input.uv;
                // A negative speed scrolls the texture from right to left.
                scrollingUV.x -= _Time.y * _ScrollSpeed;

                // Explicitly repeat the scrolling axis so motion continues even when
                // the texture importer's Wrap Mode is Clamp.
                float2 sampleUV = scrollingUV;
                sampleUV.x = frac(sampleUV.x);

                // Use derivatives from the unwrapped UVs to avoid a mip-filtering seam
                // where the wrapped U coordinate jumps from 1 back to 0.
                float2 uvDdx = ddx(input.uv);
                float2 uvDdy = ddy(input.uv);
                half4 baseSample = SAMPLE_TEXTURE2D_GRAD(
                    _BaseMap,
                    sampler_BaseMap,
                    sampleUV,
                    uvDdx,
                    uvDdy) * _BaseColor;
                return baseSample;
            }
            ENDHLSL
        }
    }
    FallBack Off
}