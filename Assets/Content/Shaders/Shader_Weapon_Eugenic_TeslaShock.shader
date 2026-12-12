Shader "Custom/EugenicGenie_TeslaShock"
{
    Properties
    {
        [MainTexture] _BaseMap ("Color Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Color", Color) = (1, 1, 1, 1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5

        [NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "white" {}
        [HDR] _EmissionColor ("Emission Color", Color) = (1, 1, 1, 1)

        _PulseSpeed ("Pulse Speed (Local Units / Second)", Range(0.1, 10)) = 2
        _CycleDelay ("Pause After Sweep (Seconds)", Range(0, 10)) = 0
        _PulseSoftness ("Pulse Z Edge Softness", Range(0.001, 0.1)) = 0.02
        _PulseZStart ("Pulse Z Start (Local)", Float) = 1
        _PulseZEnd ("Pulse Z End (Local)", Float) = -1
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

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_EmissionMap);
            SAMPLER(sampler_EmissionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _Smoothness;
                half4 _EmissionColor;
                float _PulseSpeed;
                float _CycleDelay;
                float _PulseSoftness;
                float _PulseZStart;
                float _PulseZEnd;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float localZ : TEXCOORD3;
                half fogFactor : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = NormalizeNormalPerVertex(normalInputs.normalWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.localZ = input.positionOS.z;
                output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                // Start/end are local Z offsets from the object's pivot.
                // The pulse spans the full X/Y cross-section; its fixed thickness is 0.2 local units.
                float pulseHalfWidth = 0.1;
                float zDirection = _PulseZEnd >= _PulseZStart ? 1.0 : -1.0;
                float zLength = abs(_PulseZEnd - _PulseZStart);
                float pulseTravelDistance = zLength + pulseHalfWidth * 2.0;
                float pulseTravelDuration = pulseTravelDistance / max(_PulseSpeed, 0.0001);
                float cycleDuration = pulseTravelDuration + max(_CycleDelay, 0.0);
                float cycleTime = fmod(_Time.y, cycleDuration);
                float pulsePosition = _PulseZStart - zDirection * pulseHalfWidth
                    + zDirection * min(cycleTime, pulseTravelDuration) * _PulseSpeed;
                float edgeSoftness = clamp(_PulseSoftness, 0.0001, pulseHalfWidth);
                float distanceFromPulse = abs(input.localZ - pulsePosition);
                half pulseMask = (1.0 - smoothstep(
                    pulseHalfWidth - edgeSoftness,
                    pulseHalfWidth,
                    distanceFromPulse)) * step(cycleTime, pulseTravelDuration);

                half4 baseSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                half3 emissionSample = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, input.uv).rgb;

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = baseSample.rgb;
                surfaceData.metallic = 0.0;
                surfaceData.specular = half3(0.0, 0.0, 0.0);
                surfaceData.smoothness = _Smoothness;
                surfaceData.normalTS = half3(0.0, 0.0, 1.0);
                surfaceData.emission = emissionSample * _EmissionColor.rgb * pulseMask;
                surfaceData.occlusion = 1.0;
                surfaceData.alpha = baseSample.a * pulseMask;
                surfaceData.clearCoatMask = 0.0;
                surfaceData.clearCoatSmoothness = 0.0;

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = NormalizeNormalPerPixel(input.normalWS);
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = input.fogFactor;
                inputData.vertexLighting = VertexLighting(input.positionWS, inputData.normalWS);
                inputData.bakedGI = SampleSH(inputData.normalWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask = half4(1.0, 1.0, 1.0, 1.0);

                half4 color = UniversalFragmentPBR(inputData, surfaceData);
                color.rgb = MixFog(color.rgb, input.fogFactor);
                return color;
            }
            ENDHLSL
        }
    }
    FallBack Off
}