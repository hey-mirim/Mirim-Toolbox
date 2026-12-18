Shader "Mirim/2D/VFX/UnlitParticle"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color   ("Tint Color", Color) = (1,1,1,1)

        [Space(5)]
        [Header(SINGLE CHANNEL)]
        [Toggle(_USE_SINGLE_CHANNEL)] _USE_SINGLE_CHANNEL ("USE SINGLE CHANNEL", Float) = 0

        [Space(5)]
        [Header(DISSOLVE)]
        [Toggle(_USE_DISSOLVE)] _USE_DISSOLVE ("USE DISSOLVE", Float) = 0
        [NoScaleOffset] _DissolveTex("Dissolve Tex", 2D) = "white" {}
        _DissolveSmooth ("Dissolve Smoothing", Range(0.0001,0.5)) = 0.1
        [ToggleUI] _InvertDissolveTex("Invert Dissolve Tex", Int) = 0
        [ToggleUI] _DoubleDissolve("Double Dissolve", Int) = 0

        [Toggle(_USE_ON_UI)] _USE_ON_UI("USE ON UI", Int) = 0
        _LerpUI ("Lerp UI", Range(0, 1)) = 0
        _RemapUI ("Remap UI: XY = Remap Lerp - ZW = UV Offset", Vector) = (0,1,0,1)

        [Space(5)]
        [Header(OUTLINE)]
        _OutlineThickness ("Outline Thickness", Float) = 0
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" "PreviewType"="Plane" }
        LOD 100

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode"="UniversalForward" "Particle"="True" }

            Blend One OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _ALPHAPREMULTIPLY_ON
            #pragma shader_feature _USE_DISSOLVE
            #pragma shader_feature _USE_SINGLE_CHANNEL
            #pragma shader_feature _USE_ON_UI
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;     //xy = uv, zw = random
                float4 uv           : TEXCOORD0;
                float4 color        : COLOR;
			    float4 texcoord1	: TEXCOORD1;	//additional particle data: x = dissolve, y = animFrame
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float4 uv           : TEXCOORD0;    //uv + particle data
                float4 color        : COLOR;
			    float4 custom1		: TEXCOORD1;	//additional particle data
            };

            TEXTURE2D(_DissolveTex);
            SAMPLER(sampler_DissolveTex);

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);            
            float4 _MainTex_ST;

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                half _InvertDissolveTex;
                half _DoubleDissolve;
                float _DissolveSmooth;
                float _OutlineThickness;
                float4 _OutlineColor;
                float _LerpUI;
                half4 _RemapUI;
            CBUFFER_END

            void GetParticleTexcoords(out float2 outputTexcoord, out float2 outputTexcoord2, inout float outputBlend, in float4 inputTexcoords, in float inputBlend)
	        {
		    #if defined(UNITY_PARTICLE_INSTANCING_ENABLED)
			    if (unity_ParticleUVShiftData.x != 0.0)
			    {
				    UNITY_PARTICLE_INSTANCE_DATA data = unity_ParticleInstanceData[unity_InstanceID];

				    float numTilesX = unity_ParticleUVShiftData.y;
				    float2 animScale = unity_ParticleUVShiftData.zw;
				    #ifdef UNITY_PARTICLE_INSTANCE_DATA_NO_ANIM_FRAME
					    float sheetIndex = 0.0;
				    #else
					    float sheetIndex = data.animFrame;
				    #endif

				    float index0 = floor(sheetIndex);
				    float vIdx0 = floor(index0 / numTilesX);
				    float uIdx0 = floor(index0 - vIdx0 * numTilesX);
				    float2 offset0 = float2(uIdx0 * animScale.x, (1.0 - animScale.y) - vIdx0 * animScale.y); // Copied from built-in as is and it looks like upside-down flip

				    outputTexcoord = inputTexcoords.xy * animScale.xy + offset0.xy;

				    #ifdef _FLIPBOOKBLENDING_ON
					    float index1 = floor(sheetIndex + 1.0);
					    float vIdx1 = floor(index1 / numTilesX);
					    float uIdx1 = floor(index1 - vIdx1 * numTilesX);
					    float2 offset1 = float2(uIdx1 * animScale.x, (1.0 - animScale.y) - vIdx1 * animScale.y);

					    outputTexcoord2.xy = inputTexcoords.xy * animScale.xy + offset1.xy;
					    outputBlend = frac(sheetIndex);
				    #endif
			    }
			    else
		    #endif
			    {
				    outputTexcoord = inputTexcoords.xy;
				    #ifdef _FLIPBOOKBLENDING_ON
					    outputTexcoord2.xy = inputTexcoords.zw;
					    outputBlend = inputBlend;
				    #endif
			    }

		        #ifndef _FLIPBOOKBLENDING_ON
			        outputTexcoord2.xy = inputTexcoords.xy;
			        //outputBlend = 0.5;
		        #endif
	        }

            Varyings Vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv.xy = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color;
                OUT.custom1 = IN.texcoord1;

#if _USE_DISSOLVE
                //GetParticleTexcoords(OUT.uv.xy, OUT.uv.zw, OUT.custom1.y, IN.positionOS, IN.texcoord1.y);
#endif

                return OUT;
            }

            half4 Frag (Varyings IN) : SV_Target
            {
#if _USE_ON_UI			 
                IN.uv.xy += _RemapUI.zw;
                IN.custom1.x = smoothstep(_RemapUI.x, _RemapUI.y, _LerpUI);
#endif
                half4 tex;
#if _USE_SINGLE_CHANNEL
                tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv).rrrr;
#else
                tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
#endif
                tex *= IN.color;

#if _USE_DISSOLVE
			    float2 dissolveUvs = IN.uv.xy;
			    half dissolveTex = SAMPLE_TEXTURE2D(_DissolveTex, sampler_DissolveTex, dissolveUvs.xy).r;
			    half dissolveTexInverted = _InvertDissolveTex <= 0 ? 1 - dissolveTex : dissolveTex;

			    half dissolveTime = IN.custom1.x;

			    half doubleDissolveWidth = 0;
			    if (_DoubleDissolve > 0) doubleDissolveWidth = IN.custom1.y;
#else
			    half dissolveTex = 0;
			    half dissolveTime = 0;
			    half doubleDissolveWidth = 0;
#endif
                
                float particleAlpha = tex.a;
#if _USE_DISSOLVE
			    // Dissolve
			    half time = lerp(-_DissolveSmooth, 1+_DissolveSmooth, dissolveTime);
			    particleAlpha *= smoothstep(dissolveTexInverted - _DissolveSmooth, dissolveTexInverted + _DissolveSmooth, time);
			    if (doubleDissolveWidth > 0)
			    {
				    half dissolveSubtract = smoothstep(dissolveTexInverted - _DissolveSmooth, dissolveTexInverted + _DissolveSmooth, time - doubleDissolveWidth);
				    particleAlpha = saturate(particleAlpha - dissolveSubtract);
			    }

                if (_OutlineThickness > 0)
                {
                    half3 outline = smoothstep((1. - dissolveTex) - _OutlineThickness, (1. - dissolveTex) + (_OutlineThickness * lerp(0.3, 0.9, time)), time);
                    tex.rgb = lerp(_OutlineColor, tex.rgb, saturate(pow(outline, 500)));
                }
#endif
                clip(particleAlpha - 0.001);
                return half4(tex.rgb * particleAlpha, particleAlpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
