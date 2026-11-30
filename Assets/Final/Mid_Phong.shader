Shader "CG/Mid_Phong"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Float) = 64
        _Ambient ("Ambient", Float) = 0.25
        [HDR] _EmissionColor ("Emission Color", Color) = (0, 0, 0, 1)
        _PointLightStrength ("Point Light Strength", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            float4 _BaseColor;
            float4 _SpecularColor;
            float _Shininess;
            float _Ambient;
            float4 _EmissionColor;
            float _PointLightStrength;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
                return output;
            }

            float3 PhongLight(float3 N, float3 V, float3 L, float3 lightColor, float3 baseColor)
            {
                float3 R = reflect(-L, N);
                float diffuse = max(0, dot(N, L));
                float specular = pow(max(0, dot(R, V)), _Shininess);
                return (baseColor * diffuse + _SpecularColor.rgb * specular) * lightColor;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - input.positionWS);
                float3 baseColor = tex2D(_BaseMap, input.uv).rgb * _BaseColor.rgb;

                Light mainLight = GetMainLight();
                float3 color = baseColor * _Ambient
                             + PhongLight(N, V, normalize(mainLight.direction), mainLight.color, baseColor);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    float3 lightColor = light.color * light.distanceAttenuation * _PointLightStrength;
                    color += PhongLight(N, V, light.direction, lightColor, baseColor);
                LIGHT_LOOP_END

                color += _EmissionColor.rgb;
                return float4(color, 1);
            }
            ENDHLSL
        }
    }
}