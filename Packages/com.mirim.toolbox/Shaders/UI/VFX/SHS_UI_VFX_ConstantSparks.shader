Shader "Mirim/UI/VFX/ConstantSparks"
{
    Properties
    {
        [HDR] _BaseColor ("Color", Color) = (1, 0.7, 0.2, 1)
        [HDR] _BaseColor2 ("Color 2", Color) = (1, 0.7, 0.2, 1)
        _Alpha ("Alpha", Range(0, 1)) = 1
        _Radius ("Radius", Range(0, 2)) = 1
        _Amount ("Amount", int) = 50
        _OffsetY ("Offset Y", Float) = 0.5
        _OffsetCurvedY ("Offset Curved Y", Float) = 0.0
        _EmissionSpeed ("Emission Speed", Range(0.1, 5)) = 1.0
        _Gravity ("Gravity", Range(-10, 10)) = 4.0
        _Spread ("Spread", Range(0.1, 5)) = 2.0
        _SparkSize ("Spark Size", Range(0.001, 0.1)) = 0.02
        _OffsetTime ("Offset Time", Float) = 0
        [Toggle] _RunParticles ("Run Particles", int) = 0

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
        
        Cull Off
        Blend One OneMinusSrcAlpha 
        ZTest [unity_GUIZTestMode]
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define NUM_SPARKS 1

            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _BaseColor2;
                float _Alpha;
                float _OffsetY;
                float _OffsetCurvedY;
                int _Amount;
                float _Radius;
                float _EmissionSpeed; 
                float _Gravity;
                float _Spread; 
                float _SparkSize;
                float _OffsetTime;
                int _RunParticles;
            CBUFFER_END

            float3 hash31(float p)
            {
                float3 p3 = frac(p * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xxy + p3.yzz) * p3.zyx); 
            }
            
            float Hash12(float2 p) 
            {
                float3 p3  = frac(float3(p.xyx) * .1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target 
            {
                float2 uv = (input.uv - float2(0.5, _OffsetY + (_OffsetCurvedY * (1. - sin(input.uv.x * 3.14))))) * 4.0; 
                float4 finalColor = float4(0,0,0,0);

                float speed = _Time.y * _EmissionSpeed;

                for (int i = 0; i < NUM_SPARKS * _Amount; i++) 
                {
                    float3 rand = hash31((float)i + _OffsetTime);
                    
                    float t = frac(speed + rand.z);
                    float offsetX = lerp(-_Radius, _Radius, Hash12(speed - t));

                    float2 vel = float2(offsetX * 2.0, rand.y * 2.0 + 1.0) * _Spread;
                    
                    float2 pos = vel * t;
                    pos.y -= _Gravity * (t * t);
                    pos.x += offsetX;

                    float dist = length(uv - pos);
                    
                    float brightness = _SparkSize / dist;
                    brightness *= (1.0 - t); 
                    
                    finalColor.rgb += pow(brightness, 2.5) * lerp(_BaseColor, _BaseColor2, rand.y);
                    finalColor.a += brightness;
                }

                finalColor.a /= NUM_SPARKS * _Amount;
                return finalColor * _Alpha;
            }
            ENDHLSL
        }
    }
}
