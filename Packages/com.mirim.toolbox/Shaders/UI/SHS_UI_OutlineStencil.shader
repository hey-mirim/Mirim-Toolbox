Shader "Mirim/UI/OutlineStencil"
{
    Properties
    {
        [HideInInspector][NoScaleOffset]_MainTex("_MainTex", 2D) = "white" {}
        _Thickness("Thickness", Range(0, 1)) = 0.55
        _OutlineColor("OutlineColor", Color) = (1, 0.9636168, 0.7122642, 1)
        _BorderSmoothness("BorderSmoothness", Range(0, 1)) = 0.1
        _SecondLineThickness("SecondLineThickness", Range(0, 1)) = 0
        _SecondLineColor("SecondLineColor", Color) = (0.4716981, 0.4716981, 0.4716981, 1)
        [Header(Stencil)]
        _StencilComp("Stencil Comparison", Float) = 8
        _Stencil("Stencil ID", Float) = 0
        _StencilOp("Stencil Operation", Float) = 0
        _StencilWriteMask("Stencil Write Mask", Float) = 255
        _StencilReadMask("Stencil Read Mask", Float) = 255
        [HideInInspector]_ColorMask("ColorMask", Float) = 15
        [HideInInspector]_ClipRect("ClipRect", Vector) = (0, 0, 0, 0)
        [HideInInspector]_UIMaskSoftnessX("UIMaskSoftnessX", Float) = 1
        [HideInInspector]_UIMaskSoftnessY("UIMaskSoftnessY", Float) = 1
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }
    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
            "Queue"="Transparent"
            // DisableBatching: <None>
            "ShaderGraphShader"="true"
            "ShaderGraphTargetId"="UniversalCanvasSubTarget"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Pass
        {
            Name "Default"
            Tags
            {
                // LightMode: <None>
            }
        
            // Render State
            Cull Off
        Blend One OneMinusSrcAlpha
        ZTest [unity_GUIZTestMode]
        ZWrite Off
        ColorMask [_ColorMask]
        Stencil
        {
        ReadMask [_StencilReadMask]
        WriteMask [_StencilWriteMask]
        Ref [_Stencil]
        CompFront [_StencilComp]
        PassFront [_StencilOp]
        CompBack [_StencilComp]
        PassBack [_StencilOp]
        }
        
            // Debug
            // <None>
        
            // --------------------------------------------------
            // Pass
        
            HLSLPROGRAM
        
            // Pragmas
            #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag
        
            // Keywords
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
        #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            // GraphKeywords: <None>
        
            #define CANVAS_SHADERGRAPH
        
            // Defines
           #define _SURFACE_TYPE_TRANSPARENT 1
           #define ATTRIBUTES_NEED_NORMAL
           #define ATTRIBUTES_NEED_TEXCOORD0
           #define ATTRIBUTES_NEED_TEXCOORD1
           #define ATTRIBUTES_NEED_COLOR
           #define ATTRIBUTES_NEED_VERTEXID
           #define ATTRIBUTES_NEED_INSTANCEID
           #define VARYINGS_NEED_POSITION_WS
           #define VARYINGS_NEED_NORMAL_WS
           #define VARYINGS_NEED_TEXCOORD0
           #define VARYINGS_NEED_TEXCOORD1
           #define VARYINGS_NEED_COLOR
        
        #define REQUIRE_DEPTH_TEXTURE
        #define REQUIRE_NORMAL_TEXTURE
        
           #define SHADERPASS SHADERPASS_CUSTOM_UI
        #define _DISABLE_COLOR_TINT 1
        
           #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRendering.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/UnityInstancing.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"
        #include "Packages/com.unity.shadergraph/ShaderGraphLibrary/Functions.hlsl"
        
            // --------------------------------------------------
            // Structs and Packing
        
        
            struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 color : COLOR;
             float4 uv0 : TEXCOORD0;
             float4 uv1 : TEXCOORD1;
            #if UNITY_ANY_INSTANCING_ENABLED || defined(ATTRIBUTES_NEED_INSTANCEID)
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
             uint vertexID : VERTEXID_SEMANTIC;
        };
        struct SurfaceDescriptionInputs
        {
             float4 uv0;
             float4 VertexColor;
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float3 positionWS;
             float3 normalWS;
             float4 texCoord0;
             float4 texCoord1;
             float4 color;
            #if UNITY_ANY_INSTANCING_ENABLED || defined(VARYINGS_NEED_INSTANCEID)
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
        };
        struct VertexDescriptionInputs
        {
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0 : INTERP0;
             float4 texCoord1 : INTERP1;
             float4 color : INTERP2;
             float3 positionWS : INTERP3;
             float3 normalWS : INTERP4;
            #if UNITY_ANY_INSTANCING_ENABLED || defined(VARYINGS_NEED_INSTANCEID)
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
        };
        
            PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.texCoord0.xyzw = input.texCoord0;
            output.texCoord1.xyzw = input.texCoord1;
            output.color.xyzw = input.color;
            output.positionWS.xyz = input.positionWS;
            output.normalWS.xyz = input.normalWS;
            #if UNITY_ANY_INSTANCING_ENABLED || defined(VARYINGS_NEED_INSTANCEID)
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.texCoord0 = input.texCoord0.xyzw;
            output.texCoord1 = input.texCoord1.xyzw;
            output.color = input.color.xyzw;
            output.positionWS = input.positionWS.xyz;
            output.normalWS = input.normalWS.xyz;
            #if UNITY_ANY_INSTANCING_ENABLED || defined(VARYINGS_NEED_INSTANCEID)
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            return output;
        }
        
        
            // -- Property used by ScenePickingPass
            #ifdef SCENEPICKINGPASS
            float4 _SelectionID;
            #endif
        
            // -- Properties used by SceneSelectionPass
            #ifdef SCENESELECTIONPASS
            int _ObjectId;
            int _PassValue;
            #endif
        
            //UGUI has no keyword for when a renderer has "bloom", so its nessecary to hardcore it here, like all the base UI shaders.
            half4 _TextureSampleAdd;
        
            // --------------------------------------------------
            // Graph
        
            // Graph Properties
            CBUFFER_START(UnityPerMaterial)
        float _Thickness;
        float4 _OutlineColor;
        float _BorderSmoothness;
        float _SecondLineThickness;
        float4 _SecondLineColor;
        float _Stencil;
        float _StencilOp;
        float _StencilWriteMask;
        float _StencilReadMask;
        float _ColorMask;
        float4 _ClipRect;
        float _UIMaskSoftnessX;
        float _UIMaskSoftnessY;
        UNITY_TEXTURE_STREAMING_DEBUG_VARS;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        float4 _MainTex_TexelSize;
        
            // Graph Includes
            // GraphIncludes: <None>
        
            // Graph Functions
            
        void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
        {
            Out = smoothstep(Edge1, Edge2, In);
        }
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_OneMinus_float(float In, out float Out)
        {
            Out = 1 - In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Ceiling_float(float In, out float Out)
        {
            Out = ceil(In);
        }
        
        void Unity_Lerp_float(float A, float B, float T, out float Out)
        {
            Out = lerp(A, B, T);
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        void Unity_Lerp_float4(float4 A, float4 B, float4 T, out float4 Out)
        {
            Out = lerp(A, B, T);
        }
        
            /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
            // Graph Vertex
            // GraphVertex: <None>
        
            /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreSurface' */
        
            // Graph Pixel
            struct SurfaceDescription
        {
            float3 BaseColor;
            float Alpha;
            float3 Emission;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_c7f8165fc53e4a91986ff664a378a322_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_c7f8165fc53e4a91986ff664a378a322_Out_0_Texture2D.tex, _Property_c7f8165fc53e4a91986ff664a378a322_Out_0_Texture2D.samplerstate, _Property_c7f8165fc53e4a91986ff664a378a322_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_R_4_Float = _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4.r;
            float _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_G_5_Float = _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4.g;
            float _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_B_6_Float = _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4.b;
            float _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_A_7_Float = _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4.a;
            float _Smoothstep_364a2889ddae42d0bc0c62b79eec9d96_Out_3_Float;
            Unity_Smoothstep_float(float(0.95), float(1), _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_A_7_Float, _Smoothstep_364a2889ddae42d0bc0c62b79eec9d96_Out_3_Float);
            float4 _Multiply_f0564cba49a34ae899e0747f5d225867_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_RGBA_0_Vector4, (_Smoothstep_364a2889ddae42d0bc0c62b79eec9d96_Out_3_Float.xxxx), _Multiply_f0564cba49a34ae899e0747f5d225867_Out_2_Vector4);
            float4 _Multiply_c6798a46f0704603913e8261c19a7b72_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Multiply_f0564cba49a34ae899e0747f5d225867_Out_2_Vector4, IN.VertexColor, _Multiply_c6798a46f0704603913e8261c19a7b72_Out_2_Vector4);
            float _Property_75304a1ffb734e148e3fedd728edcbcd_Out_0_Float = _Thickness;
            float _OneMinus_24b02eb936c246709e61a13edeff0ac8_Out_1_Float;
            Unity_OneMinus_float(_Property_75304a1ffb734e148e3fedd728edcbcd_Out_0_Float, _OneMinus_24b02eb936c246709e61a13edeff0ac8_Out_1_Float);
            float _Property_f04e233937c54596bad484219f9b18e8_Out_0_Float = _BorderSmoothness;
            float _Add_2113998eaca1459cae2b84ee5617236e_Out_2_Float;
            Unity_Add_float(_OneMinus_24b02eb936c246709e61a13edeff0ac8_Out_1_Float, _Property_f04e233937c54596bad484219f9b18e8_Out_0_Float, _Add_2113998eaca1459cae2b84ee5617236e_Out_2_Float);
            float _Clamp_746f6f7a79e0440f86051b804c46af96_Out_3_Float;
            Unity_Clamp_float(_Add_2113998eaca1459cae2b84ee5617236e_Out_2_Float, float(0), float(0.9999999), _Clamp_746f6f7a79e0440f86051b804c46af96_Out_3_Float);
            float _Smoothstep_5faaf222803a4ea2af7fc552a560e23d_Out_3_Float;
            Unity_Smoothstep_float(_OneMinus_24b02eb936c246709e61a13edeff0ac8_Out_1_Float, _Clamp_746f6f7a79e0440f86051b804c46af96_Out_3_Float, _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_A_7_Float, _Smoothstep_5faaf222803a4ea2af7fc552a560e23d_Out_3_Float);
            float _Subtract_f1bfaf0c57e74541b80894814d825a36_Out_2_Float;
            Unity_Subtract_float(_Smoothstep_5faaf222803a4ea2af7fc552a560e23d_Out_3_Float, _Smoothstep_364a2889ddae42d0bc0c62b79eec9d96_Out_3_Float, _Subtract_f1bfaf0c57e74541b80894814d825a36_Out_2_Float);
            float _Property_dccab2becbb941efa56b495deaff50fe_Out_0_Float = _Thickness;
            float _Property_b4b6beaf69c54a46a891ad4bf60cc46b_Out_0_Float = _SecondLineThickness;
            float _Subtract_0303ba283a86491b9e431cd7a4309bdd_Out_2_Float;
            Unity_Subtract_float(_Property_dccab2becbb941efa56b495deaff50fe_Out_0_Float, _Property_b4b6beaf69c54a46a891ad4bf60cc46b_Out_0_Float, _Subtract_0303ba283a86491b9e431cd7a4309bdd_Out_2_Float);
            float _OneMinus_4c7fe21a267e4b2bbcd9b2f537e3b305_Out_1_Float;
            Unity_OneMinus_float(_Subtract_0303ba283a86491b9e431cd7a4309bdd_Out_2_Float, _OneMinus_4c7fe21a267e4b2bbcd9b2f537e3b305_Out_1_Float);
            float _Clamp_e74a4720673247a4b9a9c4a90ba557e7_Out_3_Float;
            Unity_Clamp_float(_OneMinus_4c7fe21a267e4b2bbcd9b2f537e3b305_Out_1_Float, float(0), float(0.99), _Clamp_e74a4720673247a4b9a9c4a90ba557e7_Out_3_Float);
            float _Property_5c72b5ad081a47a092c1fdfc052aa589_Out_0_Float = _BorderSmoothness;
            float _Add_1970bab8e11b4c23891e7dc33a0c4db8_Out_2_Float;
            Unity_Add_float(_OneMinus_4c7fe21a267e4b2bbcd9b2f537e3b305_Out_1_Float, _Property_5c72b5ad081a47a092c1fdfc052aa589_Out_0_Float, _Add_1970bab8e11b4c23891e7dc33a0c4db8_Out_2_Float);
            float _Clamp_506e15019c7146108440c6075080e428_Out_3_Float;
            Unity_Clamp_float(_Add_1970bab8e11b4c23891e7dc33a0c4db8_Out_2_Float, float(0), float(0.9999999), _Clamp_506e15019c7146108440c6075080e428_Out_3_Float);
            float _Smoothstep_4691e32e32c94150b4bb850ffcaf2e64_Out_3_Float;
            Unity_Smoothstep_float(_Clamp_e74a4720673247a4b9a9c4a90ba557e7_Out_3_Float, _Clamp_506e15019c7146108440c6075080e428_Out_3_Float, _SampleTexture2D_3aeef35889ad44c68d7b64e74dd36d68_A_7_Float, _Smoothstep_4691e32e32c94150b4bb850ffcaf2e64_Out_3_Float);
            float _Subtract_2bacce8daff44fceb37e003ec77fc4c8_Out_2_Float;
            Unity_Subtract_float(_Smoothstep_5faaf222803a4ea2af7fc552a560e23d_Out_3_Float, _Smoothstep_4691e32e32c94150b4bb850ffcaf2e64_Out_3_Float, _Subtract_2bacce8daff44fceb37e003ec77fc4c8_Out_2_Float);
            float _Subtract_daf79875ff4342f7afc8b18c3292d19a_Out_2_Float;
            Unity_Subtract_float(_Subtract_f1bfaf0c57e74541b80894814d825a36_Out_2_Float, _Subtract_2bacce8daff44fceb37e003ec77fc4c8_Out_2_Float, _Subtract_daf79875ff4342f7afc8b18c3292d19a_Out_2_Float);
            float _Property_bdbdbf112c134a5dbdbe44c507d1a636_Out_0_Float = _SecondLineThickness;
            float _Ceiling_2c2e81f4444b409b97e9d3b6f7fc80a3_Out_1_Float;
            Unity_Ceiling_float(_Property_bdbdbf112c134a5dbdbe44c507d1a636_Out_0_Float, _Ceiling_2c2e81f4444b409b97e9d3b6f7fc80a3_Out_1_Float);
            float _Lerp_d32f7c15b37d4b239987050aff461819_Out_3_Float;
            Unity_Lerp_float(_Subtract_f1bfaf0c57e74541b80894814d825a36_Out_2_Float, _Subtract_daf79875ff4342f7afc8b18c3292d19a_Out_2_Float, _Ceiling_2c2e81f4444b409b97e9d3b6f7fc80a3_Out_1_Float, _Lerp_d32f7c15b37d4b239987050aff461819_Out_3_Float);
            float4 _Property_d77f4c2f48234e9e92572ca5c1e2c1a7_Out_0_Vector4 = _OutlineColor;
            float4 _Multiply_38e0a2b9fad24b78ac8f5ba7cfdf9a4a_Out_2_Vector4;
            Unity_Multiply_float4_float4((_Lerp_d32f7c15b37d4b239987050aff461819_Out_3_Float.xxxx), _Property_d77f4c2f48234e9e92572ca5c1e2c1a7_Out_0_Vector4, _Multiply_38e0a2b9fad24b78ac8f5ba7cfdf9a4a_Out_2_Vector4);
            float4 _Property_5a57a0c8c8f94405b57bb789db15e2de_Out_0_Vector4 = _SecondLineColor;
            float4 _Multiply_98fee714b422494cb24366d25d4ba98a_Out_2_Vector4;
            Unity_Multiply_float4_float4((_Subtract_2bacce8daff44fceb37e003ec77fc4c8_Out_2_Float.xxxx), _Property_5a57a0c8c8f94405b57bb789db15e2de_Out_0_Vector4, _Multiply_98fee714b422494cb24366d25d4ba98a_Out_2_Vector4);
            float4 _Add_50315ec2087840bea23eb0959a448020_Out_2_Vector4;
            Unity_Add_float4(_Multiply_38e0a2b9fad24b78ac8f5ba7cfdf9a4a_Out_2_Vector4, _Multiply_98fee714b422494cb24366d25d4ba98a_Out_2_Vector4, _Add_50315ec2087840bea23eb0959a448020_Out_2_Vector4);
            float4 _Lerp_06055f515ab149a1b9c82483060deb9d_Out_3_Vector4;
            Unity_Lerp_float4(_Multiply_38e0a2b9fad24b78ac8f5ba7cfdf9a4a_Out_2_Vector4, _Add_50315ec2087840bea23eb0959a448020_Out_2_Vector4, (_Ceiling_2c2e81f4444b409b97e9d3b6f7fc80a3_Out_1_Float.xxxx), _Lerp_06055f515ab149a1b9c82483060deb9d_Out_3_Vector4);
            float4 _Add_ccf60232c685449ab9022bfd9a88cfd3_Out_2_Vector4;
            Unity_Add_float4(_Multiply_c6798a46f0704603913e8261c19a7b72_Out_2_Vector4, _Lerp_06055f515ab149a1b9c82483060deb9d_Out_3_Vector4, _Add_ccf60232c685449ab9022bfd9a88cfd3_Out_2_Vector4);
            float _Property_074f3f2acf434eb9989eb47a1b9fc91a_Out_0_Float = _Thickness;
            float _Ceiling_7b9798d0e9914e3c860ae2c439dfadbd_Out_1_Float;
            Unity_Ceiling_float(_Property_074f3f2acf434eb9989eb47a1b9fc91a_Out_0_Float, _Ceiling_7b9798d0e9914e3c860ae2c439dfadbd_Out_1_Float);
            float4 _Lerp_64dcd7900f60482cb83d46d53e47db4c_Out_3_Vector4;
            Unity_Lerp_float4(_Multiply_c6798a46f0704603913e8261c19a7b72_Out_2_Vector4, _Add_ccf60232c685449ab9022bfd9a88cfd3_Out_2_Vector4, (_Ceiling_7b9798d0e9914e3c860ae2c439dfadbd_Out_1_Float.xxxx), _Lerp_64dcd7900f60482cb83d46d53e47db4c_Out_3_Vector4);
            float _Lerp_5b664729f6b74c4081d7b1b0a86bf75e_Out_3_Float;
            Unity_Lerp_float(_Smoothstep_364a2889ddae42d0bc0c62b79eec9d96_Out_3_Float, _Smoothstep_5faaf222803a4ea2af7fc552a560e23d_Out_3_Float, _Ceiling_7b9798d0e9914e3c860ae2c439dfadbd_Out_1_Float, _Lerp_5b664729f6b74c4081d7b1b0a86bf75e_Out_3_Float);
            surface.BaseColor = (_Lerp_64dcd7900f60482cb83d46d53e47db4c_Out_3_Vector4.xyz);
            surface.Alpha = _Lerp_5b664729f6b74c4081d7b1b0a86bf75e_Out_3_Float;
            surface.Emission = float3(0, 0, 0);
            return surface;
        }
        
            // --------------------------------------------------
            // Build Graph Inputs
        
            SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
            /* WARNING: $splice Could not find named fragment 'CustomInterpolatorCopyToSDI' */
        
        
        
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 =                                        input.texCoord0;
            output.VertexColor =                                input.color;
        #if UNITY_ANY_INSTANCING_ENABLED
        #else // TODO: XR support for procedural instancing because in this case UNITY_ANY_INSTANCING_ENABLED is not defined and instanceID is incorrect.
        #endif
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN                output.FaceSign =                                   IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
            return output;
        }
        
            // --------------------------------------------------
            // Main
        
            #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/CanvasPass.hlsl"
        
            ENDHLSL
        }
    }
    CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
    FallBack "Hidden/Shader Graph/FallbackError"
}