// Three-color gradient sky for URP: top, horizon and bottom, with adjustable transition sharpness.
Shader "HouseBuilder/Gradient Skybox"
{
    Properties
    {
        _TopColor ("Top", Color) = (0.55, 0.8, 1, 1)
        _HorizonColor ("Horizon", Color) = (1, 0.85, 0.72, 1)
        _BottomColor ("Bottom", Color) = (0.56, 0.75, 0.48, 1)
        _Sharpness ("Transition Sharpness", Range(0.5, 10)) = 3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Background"
            "Queue" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half _Sharpness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                // The skybox mesh is centered on the camera, so the object-space position is the view direction.
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float height = normalize(input.direction).y;

                // 0 at the horizon, 1 straight up or down. A higher sharpness narrows the horizon band.
                half blend = 1.0 - pow(1.0 - saturate(abs(height)), _Sharpness);
                half3 target = height >= 0.0 ? _TopColor.rgb : _BottomColor.rgb;
                return half4(lerp(_HorizonColor.rgb, target, blend), 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
