// Sunset sky for URP: a gradient from the horizon through the middle to the top, one color below the horizon,
// and a sun with a soft glow. The sun is drawn in the direction of the main light but lower, at _SunAltitude:
// the light needs to fall steeply enough to reach the ground, while the disc should sit just over the hills.
Shader "HouseBuilder/Gradient Skybox"
{
    Properties
    {
        _TopColor ("Top", Color) = (0.73, 0.66, 0.86, 1)
        _MiddleColor ("Middle", Color) = (0.96, 0.74, 0.7, 1)
        _HorizonColor ("Horizon", Color) = (1, 0.72, 0.53, 1)
        _BottomColor ("Bottom", Color) = (0.56, 0.75, 0.48, 1)
        _MiddleHeight ("Middle Height", Range(0.05, 0.9)) = 0.3
        _BottomSharpness ("Bottom Sharpness", Range(0.5, 30)) = 1.5
        _SunColor ("Sun", Color) = (1, 0.88, 0.42, 1)
        _SunBrightness ("Sun Brightness", Range(1, 6)) = 1.7
        _SunAltitude ("Sun Altitude (deg)", Range(0, 60)) = 11
        _SunRadius ("Sun Radius (deg)", Range(0.5, 10)) = 3.6
        _GlowStrength ("Glow Strength", Range(0, 1)) = 0.55
        _GlowRadius ("Glow Radius (deg)", Range(5, 90)) = 38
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
                half4 _MiddleColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half4 _SunColor;
                float _MiddleHeight;
                float _BottomSharpness;
                float _SunBrightness;
                float _SunAltitude;
                float _SunRadius;
                float _GlowStrength;
                float _GlowRadius;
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
                float3 direction = normalize(input.direction);
                float height = direction.y;

                half3 color = lerp(_HorizonColor.rgb, _MiddleColor.rgb, smoothstep(0.0, _MiddleHeight, height));
                color = lerp(color, _TopColor.rgb, smoothstep(_MiddleHeight * 0.6, 1.0, height));
                float below = 1.0 - pow(1.0 - saturate(-height), _BottomSharpness);
                color = lerp(color, _BottomColor.rgb, below);

                float altitude = radians(_SunAltitude);
                float2 azimuth = normalize(_MainLightPosition.xz + float2(1e-5, 0.0));
                float3 sun = float3(azimuth.x * cos(altitude), sin(altitude), azimuth.y * cos(altitude));
                float angle = degrees(acos(clamp(dot(direction, sun), -1.0, 1.0)));

                float glow = pow(saturate(1.0 - angle / _GlowRadius), 2.0) * _GlowStrength * (1.0 - below);
                color = lerp(color, _SunColor.rgb, glow);
                float disc = 1.0 - smoothstep(_SunRadius * 0.93, _SunRadius, angle);
                color = lerp(color, _SunColor.rgb * _SunBrightness, disc);
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
