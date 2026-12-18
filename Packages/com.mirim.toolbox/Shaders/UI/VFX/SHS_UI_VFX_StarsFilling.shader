Shader "Mirim/UI/VFX/Stars Falling"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        
        _Tiling ("Tiling", Vector) = (1, 1, 0, 0)
        _OffsetY ("Offset Y", Float) = 0

        _SeedOffset ("Seed Offset", Float) = 3.14
        _SafeArea ("Safe Area", int) = 1
        _Layers ("Layers", int) = 4
        _Density ("Density", Range(0, 1)) = 0.5
        _GridScale ("Grid Scale", Float) = 5
        _FallingSpeed ("Falling Speed", Float) = 1
        _FillLevel ("Fill Level", Range(0, 1)) = 0
        _FillLevelTarget ("Fill Level Target", Range(0, 1)) = 1
        _FallingRotationSpeed ("Falling Rotation Speed", Float) = 1

        _AlphaFallTilingSizeSoft ("Alpha Fall Tiling Size Soft", Vector) = (1, 8, 0.5, 0.5)

        [HDR] _CenterGlowColor ("Glow Color", Color) = (1,1,1,1)
        _CenterGlowTilingSizeSoft ("Glow Tiling Size Soft", Vector) = (1, 8, 0.5, 0.5)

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
            Blend One OneMinusSrcAlpha 
            ZTest [unity_GUIZTestMode]
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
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
                float2 uv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_TexelSize;

            float4 _Tiling;
            float _OffsetY;
            float _SeedOffset;
            int _SafeArea;
            int _Layers;
            float _Density;
            float _GridScale;
            float _FallingSpeed;
            float _FillLevel;
            float _FillLevelTarget;
            float _FallingRotationSpeed;

            float4 _AlphaFallTilingSizeSoft;

            float4 _CenterGlowColor;
            float4 _CenterGlowTilingSizeSoft;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float2 Hash22(float2 p) 
            {
                float3 p3 = frac(float3(p.xyx) * float3(.1031, .1013, .0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx+p3.yz)*p3.zy);
            }

            float Hash12(float2 p) 
            {
                float3 p3  = frac(float3(p.xyx) * .1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            static const float2 HEX_GRID_SKEW = float2(1.0, 1.7320508);
            float4 StochasticHexTiling(float2 uv, float scale, UnityTexture2D mainTex, float fillLevel, float speed, float density, int layerSeed) 
            {
                float fillLevelFixed = fillLevel * 2;
                float isFalling = saturate(step(fillLevel, uv.y));
                float time = isFalling == 1 ? _Time.y : fillLevelFixed;

                float2 newUV = uv;
                newUV = ((uv - 0.5) * _Tiling.xy) + 0.5 + 0.06;
                newUV.y *= isFalling <= 1 ? lerp(1, 1.3, EaseOutCubic(fillLevel)) : 1;
                newUV.x += lerp(-1., 1., Hash12(layerSeed)) * _SeedOffset;
                newUV.y += lerp(-3.14, 3.14, Hash12(layerSeed));
                newUV.y += speed * time;
                newUV.y += _OffsetY;
                newUV *= scale;

                float offsetFallX = ((0.5 - uv.x)) * pow((uv.y - fillLevel), 1.2) * 10;
                offsetFallX = isFalling <= 0 ? 0 : offsetFallX;
                newUV.x += offsetFallX;

                float timeImpact = time * 30;
                float impactDuration = 1.0;
                float impactLerp = (timeImpact % impactDuration);
                float id = timeImpact - impactLerp;
                float impactUV = id + (EaseOutCubic(saturate((timeImpact % impactDuration) / (impactDuration))));
                newUV.y += ((impactUV * 0.01) * step(speed, 1));

                float2 uv1 = newUV;
                float2 uv2 = newUV + (HEX_GRID_SKEW * 0.5);
    
                float2 h1 = floor(uv1 / HEX_GRID_SKEW);
                float2 h2 = floor(uv2 / HEX_GRID_SKEW);
    
                float2 f1 = frac(uv1 / HEX_GRID_SKEW) - 0.5;
                float2 f2 = frac(uv2 / HEX_GRID_SKEW) - 0.5;
    
                f1 *= HEX_GRID_SKEW;
                f2 *= HEX_GRID_SKEW;

                float w1 = dot(f1, f1);
                float w2 = dot(f2, f2);
    
                float2 cell1, cell2, cell3;
                float2 offset1, offset2, offset3;
    
                if(w1 < w2) {
                    cell1 = h1; offset1 = f1;
                    cell2 = h2; offset2 = f2;
                    cell3 = h1 + float2(f1.x > 0.0 ? 1.0 : -1.0, 0.0);
                    offset3 = f1 - float2(f1.x > 0.0 ? 1.0 : -1.0, 0.0) * HEX_GRID_SKEW; 
                } else {
                    cell1 = h2; offset1 = f2;
                    cell2 = h1; offset2 = f1;
                    cell3 = h2 + float2(f2.x > 0.0 ? 1.0 : -1.0, 0.0);
                    offset3 = f2 - float2(f2.x > 0.0 ? 1.0 : -1.0, 0.0) * HEX_GRID_SKEW;
                }

                float2 rand1 = lerp(-1.0, 1.0, Hash22(cell1)) * _Tiling.w + (sin(impactUV + cell1) * 0.01);
                float2 rand2 = lerp(-1.0, 1.0, Hash22(cell2)) * _Tiling.w + (sin(impactUV + cell2) * 0.01);
                float2 rand3 = lerp(-1.0, 1.0, Hash22(cell3)) * _Tiling.w + (sin(impactUV + cell3) * 0.01);

                float radius = _AlphaFallTilingSizeSoft.z;
                float softness = _AlphaFallTilingSizeSoft.w;
                float circleFall = smoothstep(radius, radius - softness, length((uv - float2(0.5, fillLevel)) * _AlphaFallTilingSizeSoft.xy));
                float2 circleFallSize = float2(lerp(10, 1, EaseOutCubic(circleFall)).xx); 
                circleFallSize.x *= lerp(5, 1, EaseOutCubic(circleFall));
                circleFallSize = isFalling <= 0 ? 1 : circleFallSize;

                float jitterAmount = 0.5;
                uv1 = (offset1 * _Tiling.z * circleFallSize) + 0.5 + ((rand1 - 0.5) * jitterAmount);
                uv2 = (offset2 * _Tiling.z * circleFallSize) + 0.5 + ((rand2 - 0.5) * jitterAmount);
                float2 uv3 = (offset3 * _Tiling.z * circleFallSize) + 0.5 + ((rand3 - 0.5) * jitterAmount);

                float rotationSpeed1 = (_Time.y * _FallingRotationSpeed * lerp(-1, 1, Hash12(cell1))) * (floor(isFalling));
                float rotationSpeed2 = (_Time.y * _FallingRotationSpeed * lerp(-1, 1, Hash12(cell2))) * (floor(isFalling));
                float rotationSpeed3 = (_Time.y * _FallingRotationSpeed * lerp(-1, 1, Hash12(cell3))) * (floor(isFalling));

                uv1 = Rotate_Radians(uv1, float2(0.5, 0.5), ((Hash12(cell1) - 0.5) * 2.) + rotationSpeed1);
                uv2 = Rotate_Radians(uv2, float2(0.5, 0.5), ((Hash12(cell2) - 0.5) * 2.) + rotationSpeed2);
                uv3 = Rotate_Radians(uv3, float2(0.5, 0.5), ((Hash12(cell3) - 0.5) * 2.) + rotationSpeed3);

                float4 col1 = SAMPLE_TEXTURE2D(mainTex.tex, mainTex.samplerstate, mainTex.GetTransformedUV(uv1));
                float4 col2 = SAMPLE_TEXTURE2D(mainTex.tex, mainTex.samplerstate, mainTex.GetTransformedUV(uv2));
                float4 col3 = SAMPLE_TEXTURE2D(mainTex.tex, mainTex.samplerstate, mainTex.GetTransformedUV(uv3));

                float z1 = Hash12(cell1);
                float z2 = Hash12(cell2);
                float z3 = Hash12(cell3);

                float alphaThreshold = 0.1;
    
                z1 = lerp(-1., z1, ceil(col1.a - alphaThreshold));
                z2 = lerp(-1., z2, ceil(col2.a - alphaThreshold));
                z3 = lerp(-1., z3, ceil(col3.a - alphaThreshold));

                float maxZ = max(z1, max(z2, max(z3, -0.5)));

                float p1 = step(maxZ, z1);
                float p2 = step(maxZ, z2) * (1.0 - p1);
                float p3 = step(maxZ, z3) * (1.0 - p1) * (1.0 - p2);

                float4 finalColor = col1 * p1 + col2 * p2 + col3 * p3;

                float winningRow = cell1.y * p1 + cell2.y * p2 + cell3.y * p3;
                float winningColumn = cell1.x * p1 + cell2.x * p2 + cell3.x * p3;
                float maskLeft = step(_SafeArea, winningColumn);
                float maskRight = step(winningColumn, scale - _SafeArea);
                float finalMask = maskLeft * maskRight;

                float2 idFall = float2(winningRow, winningColumn);
                float densityMask = step(Hash12(idFall), density);

                float positionCircle = 0;
                if ((fillLevelFixed + (1 - _FillLevelTarget)) > 0.97) 
                {
                    float endPhase = saturate(((fillLevelFixed + (1 - _FillLevelTarget)) - 0.97) / 0.03); 
                    positionCircle = (endPhase * 0.50);
                }
                float circleFallMask = smoothstep(radius, radius - (softness * 0.1), length((uv - float2(0.5, fillLevel - positionCircle))));
                finalColor *= finalMask * densityMask * (lerp(1, saturate(lerp(0, 10, circleFallMask)), floor(isFalling)));
                
                return finalColor;
            }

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

                float4 layerFall = float4(0, 0, 0, 0);
                float4 layer = float4(0, 0, 0, 0);
                float3 color = float3(0, 0, 0);
                float alpha = 0;

                float fillLevel = _FillLevel / 2.;
                float radius = _CenterGlowTilingSizeSoft.z;
                float softness = _CenterGlowTilingSizeSoft.w;
                float centerGlowCircle = smoothstep(radius, radius - softness, length((input.uv - float2(0.5, fillLevel - 0.25)) * _CenterGlowTilingSizeSoft.xy));
                float isFalling = step(fillLevel, input.uv.y);

                for(int i = 0; i < _Layers; i++)
                {
                    layerFall = StochasticHexTiling(input.uv, _GridScale, mainTex, fillLevel, _FallingSpeed, _Density, i);
                    layer = StochasticHexTiling(input.uv, _GridScale, mainTex, fillLevel, 0, 1, i);

                    layer = lerp(layer, layerFall, isFalling);
                    color = lerp(color, layer.rgb, layer.a);
                    alpha = max(alpha, layer.a);

                    color += ((centerGlowCircle * _CenterGlowColor.rgb) / (_Layers - 3)) * (1 - isFalling);
                    alpha += ((centerGlowCircle * _CenterGlowColor.a) / (_Layers - 3)) * (1 - isFalling);
                }

                float impactDuration = clamp(Hash12(floor(_Time.y * 5.)), 0.15, 0.4);
                float impactUV = lerp(0, 2, saturate((_Time.y % impactDuration) / impactDuration));

                color *= input.color.rgb * input.color.a;
                alpha *= input.color.a;

                return float4(color, alpha);
            }
            ENDHLSL
        }
    }
}