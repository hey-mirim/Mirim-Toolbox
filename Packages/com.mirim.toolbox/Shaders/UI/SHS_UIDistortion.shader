Shader "Mirim/UI/Distortion"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Distortion ("Distortion Intensity", Range(-2, 2)) = 0.5
        _Radius ("Radius", Range(0, 2)) = 0.5
        _Color ("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 screenPos : TEXCOORD1;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float _Distortion;
            float _Radius;
            fixed4 _Color;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.screenPos = ComputeScreenPos(o.vertex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                // Resolve coordenadas de tela
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                
                // Centraliza
                float2 centerVec = screenUV - 0.5;
                
                // Correção de Aspecto automática
                float aspect = _ScreenParams.x / _ScreenParams.y;
                centerVec.x *= aspect;

                float d = length(centerVec);
                float2 uvFinal = i.uv;

                if (d < _Radius) {
                    float m = d / _Radius;
                    float f = pow(m, _Distortion + 1.0);
                    float2 dir = normalize(centerVec);
                    
                    // O deslocamento precisa considerar o aspecto inverso para o UV não "esmagar"
                    float2 distortionOffset = dir * (f - m) * _Radius;
                    distortionOffset.x /= aspect;
                    
                    uvFinal = i.uv + distortionOffset;
                }

                fixed4 col = tex2D(_MainTex, uvFinal);
                return col * i.color;
            }
            ENDCG
        }
    }
}