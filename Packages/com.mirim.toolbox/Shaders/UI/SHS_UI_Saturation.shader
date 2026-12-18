Shader "Mirim/UI/Saturation"
{
    Properties
    {        
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendSRC ("Blend Mode Source", Int) = 5 
        [Enum(UnityEngine.Rendering.BlendMode)] _BlendDST ("Blend Mode Destination", Int) = 10

        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Saturation ("Saturation", Range(0, 1)) = 0

        [Header(Stencil)]
        _StencilComp("Stencil Comparison", Float) = 8
        _Stencil("Stencil ID", Float) = 0
        _StencilOp("Stencil Operation", Float) = 0
        _StencilWriteMask("Stencil Write Mask", Float) = 255
        _StencilReadMask("Stencil Read Mask", Float) = 255
        _ColorMask("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
            "UniversalMaterialType" = "Unlit"
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"       
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        ColorMask [_ColorMask]

        Pass
        {           
            Cull Off
            Blend [_BlendSRC] [_BlendDST]
            ZTest [unity_GUIZTestMode]
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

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
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_TexelSize;
            float _Saturation;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                UnityTexture2D mainTex = UnityBuildTexture2DStructNoScale(_MainTex);
                float4 col = SAMPLE_TEXTURE2D(mainTex.tex, mainTex.samplerstate, mainTex.GetTransformedUV(input.uv));

                col.rgb = lerp(Luminance(col.rgb).xxx, col.rgb, _Saturation);
                col *= input.color;

                return col;
            }
            ENDHLSL
        }
    }
}