Shader "Mirim/2D/OrganicWobble"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        [MainColor] _Color ("Tint", Color) = (1, 1, 1, 1)

        [Header(Shape)]
        _Padding ("Padding", Range(0, 0.5)) = 0.15

        [Header(Wobble)]
        _Amplitude ("Amplitude", Range(0, 0.3)) = 0.06
        _Frequency ("Lobes", Range(1, 12)) = 4
        _Speed ("Speed", Float) = 1.5
        _SecondaryAmplitude ("Secondary Amplitude", Range(0, 0.3)) = 0.03
        _SecondaryFrequency ("Secondary Lobes", Range(1, 12)) = 7
        _SecondarySpeed ("Secondary Speed", Float) = -2.3

        [Header(Pulse)]
        _PulseAmplitude ("Pulse Amplitude", Range(0, 0.2)) = 0.02
        _PulseSpeed ("Pulse Speed", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "False"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "OrganicWobble"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize;
                float4 _Color;
                float _Padding;
                float _Amplitude;
                float _Frequency;
                float _Speed;
                float _SecondaryAmplitude;
                float _SecondaryFrequency;
                float _SecondarySpeed;
                float _PulseAmplitude;
                float _PulseSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz * (1.0 + _Padding * 2.0));
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 centered = (IN.uv - 0.5) * (1.0 + _Padding * 2.0);

                float aspect = _MainTex_TexelSize.z / max(_MainTex_TexelSize.w, 1.0);
                float angle = atan2(centered.y, centered.x * aspect);

                float wave = sin(angle * _Frequency + _Time.y * _Speed) * _Amplitude
                           + sin(angle * _SecondaryFrequency + _Time.y * _SecondarySpeed) * _SecondaryAmplitude
                           + sin(_Time.y * _PulseSpeed) * _PulseAmplitude;

                float2 uv = centered / (1.0 + wave) + 0.5;
                float inside = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);

                half4 finalColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv)) * IN.color;
                finalColor.a *= inside;
                return finalColor;
            }
            ENDHLSL
        }
    }
}
