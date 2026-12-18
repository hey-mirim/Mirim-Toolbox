Shader "Mirim/UI/Blur"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}

        [Header(Blur)]
        _BlurRadius ("Blur Radius", Range(0., 50.)) = 0.5
        _BlurDistance ("Blur Distance", Range(0., 10.)) = 1.0
        _BlurAlpha ("Blur Alpha", Range(0., 1.)) = 1.0
        _MipMap ("MipMap", Range(0, 5)) = 0.0

        _BrightnessCorrection ("Brightness Correction", float) = 2.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent" 
            "RenderType" = "Transparent" 
        }

        Pass
        {           
            Blend SrcAlpha OneMinusSrcAlpha 

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.mirim.toolbox/Shaders/Util/SSG_Util.cginc"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 color : COLOR;
                float4 positionCS : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            float4 _CameraColorTexture_TexelSize;
            sampler2D _CameraColorTexture;
            int _BlurRadius;
            float _BlurDistance;
            int _MipMap;
            float _BrightnessCorrection;
            float _BlurAlpha;

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.screenPos = ComputeScreenPos(output.positionCS);
                output.color = input.color;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                float2 uv = input.screenPos.xy / input.screenPos.w;
                half4 col = half4(0, 0, 0, 0);

                col = GaussianBlur(uv, _CameraColorTexture, _CameraColorTexture_TexelSize, _MipMap, _BlurRadius, ((_BlurDistance / 2160) * _ScreenParams.y) * input.color.a) * _BrightnessCorrection;

                col = col * input.color;
                col.a *= _BlurAlpha;

                return col;
            }
            ENDHLSL
        }
    }
}