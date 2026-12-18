Shader "Mirim/UI/VFX/PageCurl Atlas"
{
Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ScaleStick ("Scale Stick", Float) = 1
        _Amount ("Curl Amount", Range(0, 1)) = 0.5
        _Radius ("Curl Radius", Range(0.01, 0.5)) = 0.1
        _Angle ("Curl Angle", Range(0, 360)) = 15.0
        _BackColor ("Back Page Color", Color) = (0.9, 0.9, 0.9, 1)
        [Toggle] _UseRLikeAmount ("Use R Like Amount", int) = 0
        [Toggle] _UseAsMask ("Use As Mask", int) = 0

        _AmountGlow ("Glow Amount", Range(0, 1)) = 0.5
        _SmoothGlow ("Smooth Glow", Vector) = (1,1,1,1)
        [HDR] _GlowColor ("Glow Color", Color) = (1,1,1,1)

        [Header(Stencil)]
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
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

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 uvRemap : TEXCOORD1;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 uvRemap : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _ScaleStick;
            fixed4 _BackColor;
            float _Amount;
            int _UseRLikeAmount;
            int _UseAsMask;
            float _Radius;
            float _Angle;
            float _AmountGlow;
            float2 _SmoothGlow;
            fixed4 _GlowColor;

            float2 RemapAtlasUV(float2 localUV, float4 remap)
            {
                return remap.xy + localUV * remap.zw;
            }

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.uvRemap = v.uvRemap;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // convert atlas UVs to local 1-0
                float2 uv = (i.texcoord - i.uvRemap.xy) / i.uvRemap.zw;
                // apply scale in local UV space
                uv = ((uv - 0.5) * _ScaleStick) + 0.5;

                float cylinderCircumference = UNITY_PI * _Radius;

                float angleRad = _Angle * (UNITY_PI / 180.0);
                float2 dir = float2(cos(angleRad), sin(angleRad));

                float2 pivot = float2(0.5, 0.5);
                float foldDistance = lerp(-1.0, 1.0, _UseRLikeAmount == 0 ? _Amount : i.color.r);
                float2 origin = pivot + dir * foldDistance;

                float distanceToFold = dot(uv - origin, dir);

                if (distanceToFold < 0.0)
                {                    
                    clip(-0.01);
                    return float4(0, 0, 0, 0); 
                }

                float newDistanceToFold = distanceToFold + cylinderCircumference;
                float newDistanceToFold2 = distanceToFold - cylinderCircumference;

                float2 newUv = uv;
                float shadow = 0;
                float cosTheta = 0;

                if (newDistanceToFold < cylinderCircumference * 1.7)
                {
                    float theta = distanceToFold / _Radius;
                    
                    float sinTheta = 1.5 - cos(theta);
                    cosTheta = 1 - cos(theta);
                    
                    newUv = origin + dir * (_Radius * sinTheta) + (uv - origin - dir * distanceToFold);
                    
                    shadow = (1.0 - cosTheta) * 0.5; 
                } 

                newUv = lerp(uv, newUv, lerp(0, 1, saturate(shadow)));

                float2 backUv = origin - dir * distanceToFold + (newUv - origin - dir * distanceToFold);


                fixed4 backCol = _BackColor;
                backCol.a = tex2D(_MainTex, RemapAtlasUV(backUv, i.uvRemap)).a;
                float dropShadow = smoothstep(cylinderCircumference, cylinderCircumference + 0.2, newDistanceToFold);
                backCol.rgb -= (1.0 - dropShadow) * 0.5;

                if(backUv.y > 1 || backUv.y < 0
                    || backUv.x > 1 || backUv.x < 0) backCol.a = 0;

                if (distanceToFold > 0.0)
                {
                    float4 col = tex2D(_MainTex, RemapAtlasUV(newUv, i.uvRemap)) * _Color * (_UseRLikeAmount == 0 ? i.color : 1.);
                    col.rgb -= saturate(shadow);
                    
                    if (newUv.y > 1 || newUv.y < 0
                        || newUv.x > 1 || newUv.x < 0)
                            col.a = 0;

                    col.rgb += saturate(mul(pow(cos((0.5 - uv.r) + lerp(-1, 1, _AmountGlow)), _SmoothGlow.g), _SmoothGlow.r)) * _GlowColor; 
                    col = lerp(col, backCol, backCol.a);
                    col.a *= i.color.a * _Color.a;

                    if(_UseAsMask == 1) col.a = lerp(col.a - 0.01, -1., backCol.a);
                    clip(col.a);
                    return col;
                }

                return float4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}