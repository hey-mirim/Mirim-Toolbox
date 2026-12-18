Shader "Mirim/PostProcess/VHSEffect"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Grid)]
        [MaterialToggle] _UseGridTiling ("Use Grid Tiling", int) = 0
        _GridSize ("Grid Size", Vector) = (1, 1, 0, 0)
        _GridOffset ("Grid offset", Vector) = (0, 0, 0, 0)

        [Header(Pixalate)]
        _Pixalate ("Pixalate", Range(1, 32)) = 8

        _NoiseIntensity ("Noise Intensity", Range(0, 1)) = 0.1
        _NoiseScale ("Noise Scale", Range(0.001, 10)) = 1.0       
        _NoiseSpeed ("Noise Speed", Range(0.000, 10)) = 1.0       
        [MaterialToggle] _UseMultNoise ("Use Mult Noise", int) = 0

        _ScanLineIntensity ("Scan Line Intensity", Range(0, 1)) = 0.1
        _ScanLineSize ("Scan Line Size", float) = 1000
        _ScanLineSpeed ("Scan Line Speed", float) = 10

        _ChromaticAberration ("Chromatic Aberration", Float) = 0.01
        _ChromaticAberrationIntensity ("Chromatic Aberration Intensity", Range(0, 1)) = 0.01

        _Distortion ("Distortion", Range(0, 0.1)) = 0.01
        _DistortionSize ("Distortion", Float) = 100

        _ColorBleedIntensity ("Color Bleed Intensity", Range(0, 1)) = 0.1

        _TapeWobbleIntensity ("Tape Wobble Intensity", Range(0, 0.1)) = 0.02
        _TapeWobbleSpeed ("Tape Wobble Speed", Range(0, 10)) = 1.0
        _TapeWobbleSize ("Tape Wobble Size", Float) = 10.0

        _BlurSize ("Blur Size", Range(0, 1)) = 0.01

        _CompressionQuality ("Compression Quality", Range(1, 2048)) = 64
        _CompressionArtifactBlockSize ("Compression Artifact Block Size", Range(1, 32)) = 8
        _CompressionArtifactIntensity ("Compression Artifact Intensity", Range(0, 1)) = 0.5
        _CompressionArtifactNoiseScale ("Compression Artifact Noise Scale", Range(0.001, 10)) = 1.0      
        _CompressionArtifactNoiseSpeed ("Compression Artifact Noise Speed", Range(0, 1)) = 1.0        

        [MaterialToggle] _UseEmission ("Use Emission", int) = 0
        _EmissionColor ("Emission Color", Color) = (0,0,0,1)
        _EmissionIntensity ("Emission Intensity", Float) = 1

        [MaterialToggle] _UseVignette ("Use Vignette", int) = 0

        [Header(RectBorder)]
        [MaterialToggle] _UseRectBorder ("_Rect Border Rounding", int) = 0
        _RectBorderSize ("_Rect Border Size", Vector) = (0.3, 0.2, 0, 0)
        _RectBorderRounding ("_Rect Border Rounding", Float) = 0.05
        _RectBorderSmoothEdge ("_Rect Border Smooth Edge", Float) = 1
    }
    SubShader
    {
		Tags { "RenderType"="Opaque" "RenderPipeline" = "UniversalPipeline"}    
        LOD 100
        ZWrite On Cull Off

        Pass
        {
			HLSLPROGRAM

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

			#pragma vertex Vert
            #pragma fragment frag

            TEXTURE2D(_LayerID);
            SAMPLER(sampler_LayerID);

                float4 _Color;

                int _UseGridTiling;
                float2 _GridSize;
                float2 _GridOffset;

                float _Pixalate;
                float _NoiseIntensity;
                float _NoiseScale;
                float _NoiseSpeed;
                int _UseMultNoise;
                float _ScanLineIntensity;
                float _ScanLineSize;
                float _ScanLineSpeed;
                float _ChromaticAberration;
                float _ChromaticAberrationIntensity;
                float _Distortion;
                float _DistortionSize;
                float _ColorBleedIntensity;
                float _TapeWobbleIntensity;
                float _TapeWobbleSpeed;
                float _TapeWobbleSize;
                float _BlurSize;
                float _CompressionQuality;
                float _CompressionArtifactBlockSize;
                float _CompressionArtifactIntensity;
                float _CompressionArtifactNoiseScale;    
                float _CompressionArtifactNoiseSpeed;

                int _UseEmission;
                float4 _EmissionColor;
                float _EmissionIntensity;

                int _UseVignette;

                int _UseRectBorder;
                float2 _RectBorderSize;
                float _RectBorderRounding;
                float _RectBorderSmoothEdge;

            float random (float2 uv)
            {
                return frac(sin(dot(uv, float2(2.9898, 78.233))) * 43758.5453);
            }

            float3 rgb2yiq(float3 rgb)
            {
                float3 yiq;
                yiq.x = dot(rgb, float3(0.299, 0.587, 0.114)); // Y (luma)
                yiq.y = dot(rgb, float3(0.596, -0.274, -0.322)); // I
                yiq.z = dot(rgb, float3(0.211, -0.523, 0.312)); // Q
                return yiq;
            }

            float3 yiq2rgb(float3 yiq)
            {
                float3 rgb;
                rgb.r = dot(yiq, float3(1.0, 0.956, 0.621));
                rgb.g = dot(yiq, float3(1.0, -0.272, -0.647));
                rgb.b = dot(yiq, float3(1.0, -1.106, 1.703));
                return rgb;
            }

            float3 blur(float2 uv, float blurSize)
            {
                float2 offsets[9] = {
                    float2(-1, -1), float2(0, -1), float2(1, -1),
                    float2(-1, 0), float2(0, 0), float2(1, 0),
                    float2(-1, 1), float2(0, 1), float2(1, 1)
                };

                float4 col = float4(0, 0, 0, 0);
                for (int i = 0; i < 9; i++)
                {
                    col += SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID, uv + offsets[i] * blurSize);
                }
                return col / 9.0;
            }

            float3 quantizeColor(float3 color, float levels)
            {
                return round(color * levels) / levels;
            }

            float2 blockifyUV(float2 uv, float blockSize)
            {
                float2 blockUV = uv * _ScreenParams.xy / blockSize;
                blockUV = floor(blockUV) * blockSize / _ScreenParams.xy;
                return blockUV;
            }

            float RoundedRectSDF(float2 p, float2 halfSize, float r)
            {
                float2 d = abs(p) - halfSize + r;
                return min(max(d.x, d.y), 0.0) + length(max(d, float2(0.0, 0.0))) - r;
            }

            float RoundedRectMask(float2 uv, float2 center, float2 halfSize, float rounding, float smoothEdge)
            {
                float2 p = uv - center;
                float d = RoundedRectSDF(p, halfSize, rounding);
                return 1.0 - smoothstep(-smoothEdge, smoothEdge, d);
            }

            half4 frag (Varyings i) : SV_Target
            {                
                float maskRect = lerp(1, RoundedRectMask(i.texcoord, float2(0.5, 0.5), _RectBorderSize, _RectBorderRounding, fwidth(i.texcoord.x) * _RectBorderSmoothEdge), _UseRectBorder);

                float2 gridTiling = _UseGridTiling == 0 ? float2(1, 1) : float2(1. / _GridSize.x, 1. / _GridSize.y);
                float2 gridOffset = _UseGridTiling == 0 ? float2(0, 0) : float2(gridTiling.x * _GridOffset.x, gridTiling.y * _GridOffset.y);

                // Apply tape wobble
                float wobble = sin(i.texcoord.y * _TapeWobbleSize + _Time.y * _TapeWobbleSpeed) * _TapeWobbleIntensity;
                float2 uv = ((i.texcoord * gridTiling) + gridOffset) + float2(wobble, 0);       
                
                // Apply distortion
                uv.x += sin(uv.y * _DistortionSize + _Time.y) * _Distortion;
                uv.y += cos(uv.x * _DistortionSize + _Time.y) * _Distortion;

                //Pixalate
                uv = blockifyUV(uv, _Pixalate);

                // Sample the main texture
                float4 col = SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID, i.texcoord);

                // Convert to YIQ color space
                float3 yiq = rgb2yiq(col.rgb);

                // Apply blur to the chroma channels (IQ)
                float3 blurredYIQ = yiq;
                blurredYIQ.yz = blur(uv, _BlurSize).yz;

                // Blend original and blurred chroma channels
                yiq.yz = lerp(yiq.yz, blurredYIQ.yz, _ColorBleedIntensity);

                // Convert back to RGB
                col.rgb = yiq2rgb(yiq);

                // Apply compression artifacts only where the mask allows
                float2 blockyUV = blockifyUV(uv, _CompressionArtifactBlockSize);
                float4 blockyCol = SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID, blockyUV);
                float3 compressedCol = quantizeColor(blockyCol, _CompressionQuality);
                
                // Generate random mask for compression artifacts
                float artifactMask = random((blockyUV * _CompressionArtifactNoiseScale) + (_Time.y * _CompressionArtifactNoiseSpeed));
                float useArtifact = saturate(artifactMask * _CompressionArtifactIntensity); 

                // Blend between original and compressed color
                col.rgb = lerp(col.rgb, compressedCol, useArtifact);

                // Chromatic aberration
                float2 offset = float2(_ChromaticAberration , 0);
                float4 colR = SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID,  uv + offset);
                float4 colG = SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID,  uv);
                float4 colB = SAMPLE_TEXTURE2D(_LayerID, sampler_LayerID,  uv - offset);
                col.rgb = lerp(col.rgb, float3(colR.r, colG.g, colB.b), _ChromaticAberrationIntensity);

                // Scan lines
                float scanLine = sin(i.texcoord.y * _ScanLineSize + _Time.y * _ScanLineSpeed) * _ScanLineIntensity;
                col.rgb *= 1.0 - scanLine; 

                // Noise
                float2 noiseUV = i.texcoord * _NoiseScale;
                float noise = random(noiseUV + (_Time.y * _NoiseSpeed)) * _NoiseIntensity;
                col.rgb = _UseMultNoise ? col.rgb * (1. - noise) : col.rgb + noise;

                // Vignette
                if(_UseVignette)
                {
                    float vignette = 1.0 - length(i.texcoord - 0.5) * 0.5;
                    col.rgb *= vignette;
                    col.rgb *= maskRect;
                }

                //Emission
                if(_UseEmission)
                {
                    col.rgb += _EmissionColor;
                    col.rgb *= _EmissionIntensity;
                }

                return half4(col);
            }

			ENDHLSL
        }
    }
    FallBack "Diffuse"
}