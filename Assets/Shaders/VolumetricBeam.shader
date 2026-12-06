Shader "Custom/VolumetricBeam"
{
    Properties
    {
        [HDR] _Color ("Beam Color", Color) = (0.8, 0.9, 1, 1)
        _Intensity ("Intensity", Range(0, 2)) = 0.15
        _Softness ("Edge Softness", Range(0.5, 8)) = 3
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Back

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _Softness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionCS = TransformObjectToHClip(
                    input.positionOS.xyz);

                output.positionWS = TransformObjectToWorld(
                    input.positionOS.xyz);

                output.normalWS = TransformObjectToWorldNormal(
                    input.normalOS);

                output.positionOS = input.positionOS.xyz;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 viewDir = normalize(
                    GetCameraPositionWS() - input.positionWS);

                float edge = pow(
                    saturate(abs(dot(
                        normalize(input.normalWS), viewDir))),
                    _Softness
                );

                float fade = saturate(
                    (input.positionOS.y + 1.0) / 2.0
                );

                float alpha = edge * fade * _Intensity;

                return half4(_Color.rgb, alpha * _Color.a);
            }

            ENDHLSL
        }
    }
}