// Grass blades drawn with GPU instancing (see GrassField): a gradient from the base to the tip,
// swaying in the wind and shrinking into the ground with distance. Lit like the flat ground below,
// so the blades blend with it. Object-space height must be 0 at the base and _BladeHeight at the tip.
Shader "HouseBuilder/Stylized Grass"
{
    Properties
    {
        _RootColor ("Root", Color) = (0.37, 0.66, 0.29, 1)
        _TipColor ("Tip", Color) = (0.55, 0.8, 0.37, 1)
        [NoScaleOffset] _PatchMap ("Patches", 2D) = "white" {}
        _PatchSize ("Patches Size (m)", Float) = 26
        _BladeHeight ("Blade Height", Float) = 0.3
        _HeightScale ("Height Scale", Range(0, 1)) = 1
        _WindStrength ("Wind Strength (m)", Float) = 0.06
        _WindSpeed ("Wind Speed", Float) = 1.6
        _FadeStart ("Fade Start (m)", Float) = 28
        _FadeEnd ("Fade End (m)", Float) = 40
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _RootColor;
                half4 _TipColor;
                float _PatchSize;
                float _BladeHeight;
                float _HeightScale;
                float _WindStrength;
                float _WindSpeed;
                float _FadeStart;
                float _FadeEnd;
            CBUFFER_END

            TEXTURE2D(_PatchMap);
            SAMPLER(sampler_PatchMap);

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half2 heightAndFog : TEXCOORD1;
                half3 tint : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);

                float height = saturate(input.positionOS.y / _BladeHeight);
                float3 root = TransformObjectToWorld(float3(0, 0, 0));
                float fade = 1.0 - smoothstep(_FadeStart, _FadeEnd, distance(root, _WorldSpaceCameraPos));

                float3 positionOS = input.positionOS.xyz;
                positionOS.y *= fade * _HeightScale;
                float3 positionWS = TransformObjectToWorld(positionOS);

                // Two waves of different length, so the rhythm does not repeat visibly. Roots stand still.
                float wave = sin(_Time.y * _WindSpeed + root.x * 0.6 + root.z * 0.4)
                           + 0.5 * sin(_Time.y * _WindSpeed * 2.3 + root.x * 1.7);
                positionWS.xz += float2(1.0, 0.5) * wave * _WindStrength * height * height * fade * _HeightScale;

                output.tint = SAMPLE_TEXTURE2D_LOD(_PatchMap, sampler_PatchMap, root.xz / _PatchSize, 0).rgb;
                output.positionWS = positionWS;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.heightAndFog = half2(height, ComputeFogFactor(output.positionCS.z));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                const half3 up = half3(0, 1, 0);
                half3 albedo = lerp(_RootColor.rgb, _TipColor.rgb, input.heightAndFog.x) * input.tint;
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half3 light = SampleSH(up) + sun.color * saturate(dot(up, sun.direction)) * sun.shadowAttenuation;
                return half4(MixFog(albedo * light, input.heightAndFog.y), 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
