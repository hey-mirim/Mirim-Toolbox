Shader "Mirim/UI/SilhouetteFill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _SilhouetteColor ("Silhouette Color", Color) = (0.41, 0.22, 0.45, 1)
        _FillColor ("Fill Color", Color) = (0.73, 0.19, 0.72, 1)
        _Fill ("Fill", Range(0, 1)) = 0
        _ShowArt ("Show Art", Range(0, 1)) = 0
        _UVRect ("UV Rect", Vector) = (0, 0, 1, 1)
        _WaveAmplitude ("Wave Amplitude", Float) = 0.02
        _WaveFrequency ("Wave Frequency", Float) = 9
        _WaveSpeed ("Wave Speed", Float) = 1

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        ColorMask [_ColorMask]

        Pass
        {
            Name "SilhouetteFill"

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
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _SilhouetteColor;
                float4 _FillColor;
                float _Fill;
                float _ShowArt;
                float4 _UVRect;
                float _WaveAmplitude;
                float _WaveFrequency;
                float _WaveSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 art = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                half alpha = art.a * IN.color.a;
                float2 local = (IN.uv - _UVRect.xy) / max(_UVRect.zw - _UVRect.xy, 0.0001);

                float time = _Time.y * _WaveSpeed;
                float wave = sin(local.x * _WaveFrequency + time) * 0.6 + sin(local.x * _WaveFrequency * 1.7 - time * 1.3 + 1.1) * 0.4;
                float edgeFade = saturate(_Fill * 12.0) * saturate((1.0 - _Fill) * 12.0);
                float surface = _Fill + wave * _WaveAmplitude * edgeFade;

                float aa = fwidth(local.y);
                float filled = 1.0 - smoothstep(surface - aa, surface + aa, local.y);

                half4 finalColor = lerp(_SilhouetteColor, _FillColor, filled);
                finalColor.rgb = lerp(finalColor.rgb, art.rgb, _ShowArt);
                float isTinted = step(min(IN.color.r, min(IN.color.g, IN.color.b)), 0.999);
                finalColor.rgb = lerp(finalColor.rgb, IN.color.rgb, isTinted);
                finalColor.a *= alpha;
                return finalColor;
            }
            ENDHLSL
        }
    }
}
