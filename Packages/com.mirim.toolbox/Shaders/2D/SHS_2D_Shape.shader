Shader "Mirim/2D/Shape"
{
    Properties
    {
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendSRC ("Blend Mode Source", Int) = 5 
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendDST ("Blend Mode Destination", Int) = 10

        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        [HDR] _Color ("Color", Color) = (1,1,1,1)
        _TexSizeOffset ("Tex Size Offset", Vector) = (1,1,0,0)
        [Toggle] _Invert ("Invert", Int) = 0.0

        [Header(Blur)]
        _BlurRadius ("Blur Radius", Range(0., 50.)) = 0.5
        _BlurDistance ("Blur Distance", Range(0., 30.)) = 1.0
        _MipMap ("MipMap", Range(0, 5)) = 1.0

        [Toggle] _UseBlackoutFade ("Use Blackout Fade", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Blend [_BlendSRC] [_BlendDST]
            ZWrite Off
            Cull Off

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
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_TexelSize;
                float4 _TexSizeOffset;
                int _Invert;
                int _BlurRadius;
                float _BlurDistance;
                int _MipMap;
                float _UseBlackoutFade;
            CBUFFER_END

            sampler2D _MainTex;
            float4 _Color;
            
            // global float, used in Challenge Blackout, set by ChallengeEffectsManager
            float _BlackoutFade;

            Varyings vert (Attributes IN) 
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            float4 frag (Varyings IN) : SV_Target 
            {
                float2 uv = ((IN.uv - 0.5) * _TexSizeOffset.xy + _TexSizeOffset.zw) + 0.5;
                float4 tex;

                if(uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1) tex = tex2D(_MainTex, uv);
                else if(_BlurRadius > 0) tex = GaussianBlur(uv, _MainTex, _MainTex_TexelSize, _MipMap, _BlurRadius, _BlurDistance);

                float blackoutFade = _UseBlackoutFade > 0.5 ? _BlackoutFade : 1.0;

                return (_Invert ? 1. - tex.a : tex.a) * IN.color * _Color * blackoutFade;           
            }
            ENDHLSL
        }
    }
}