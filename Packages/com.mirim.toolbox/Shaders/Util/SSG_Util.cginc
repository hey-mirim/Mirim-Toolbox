half4 GaussianBlur(float2 uv, sampler2D tex, float4 tex_TexelSize, int mipMap, int radius, float distance)
{
    int totalWeight = 0;
    float4 color = 0;
    float2 pixelOffset;
    float weight;
    float normalizedDistance;
    float inverseNormalizedDistance;
    float distanceToCenterPixel;
    
    for (int y = -radius; y <= radius; y++)
    {
        for (int x = -radius; x <= radius; x++)
        {
            pixelOffset.x = x;
            pixelOffset.y = y;
            distanceToCenterPixel = length(pixelOffset);
            pixelOffset = uv.xy + (pixelOffset * distance * tex_TexelSize.xy);
            
            if (pixelOffset.x < 0. || pixelOffset.x > 1. || pixelOffset.y < 0. || pixelOffset.y > 1.) continue;
            if (distanceToCenterPixel > float(radius)) continue;

            color += tex2Dlod(tex, float4(pixelOffset, 0, mipMap));

            totalWeight++;
        }
    }

    return (color / totalWeight);
}

float3 Contraste(float3 color, float contraste)
{
    float contrastFactor = 1.0 + contraste;
    return (color - 0.5) * contrastFactor + 0.5;
}

static const float3 LUM_COEFF = float3(0.299, 0.587, 0.114);
float3 Saturation(float3 color, float saturation)
{
    float luminance = dot(color, LUM_COEFF);
    float3 gray = float3(luminance, luminance, luminance);
    float saturFactor = 1.0 + saturation;
    return lerp(gray, color, saturFactor);
}

float2 CalcTilingAndOffset(float2 UV, float2 Tiling, float2 Offset)
{
    return (UV * Tiling + Offset);
}

float2 Rotate_Radians(float2 UV, float2 Center, float Rotation)
{
                //rotation matrix
    UV -= Center;
    float s = sin(Rotation);
    float c = cos(Rotation);

                //center rotation matrix
    float2x2 rMatrix = float2x2(c, -s, s, c);
    rMatrix *= 0.5;
    rMatrix += 0.5;
    rMatrix = rMatrix * 2 - 1;

                //multiply the UVs by the rotation matrix
    UV.xy = mul(UV.xy, rMatrix);
    UV += Center;

    return UV;
}

float Rectangle_Fastest(float2 UV, float Width, float Height)
{
    float2 d = abs(UV * 2 - 1) - float2(Width, Height);
    d = saturate(1 - d / fwidth(d));
    return min(d.x, d.y);
}


float2 GradientNoise_Dir(float2 p)
{
    // Permutation and hashing used in webgl-nosie goo.gl/pX7HtC
    p = p % 289;
    // need full precision, otherwise half overflows when p > 1
    float x = float(34 * p.x + 1) * p.x % 289 + p.y;
    x = (34 * x + 1) * x % 289;
    x = frac(x / 41) * 2 - 1;
    return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
}

void GradientNoise(float2 UV, float Scale, out float Out)
{
    float2 p = UV * Scale;
    float2 ip = floor(p);
    float2 fp = frac(p);
    float d00 = dot(GradientNoise_Dir(ip), fp);
    float d01 = dot(GradientNoise_Dir(ip + float2(0, 1)), fp - float2(0, 1));
    float d10 = dot(GradientNoise_Dir(ip + float2(1, 0)), fp - float2(1, 0));
    float d11 = dot(GradientNoise_Dir(ip + float2(1, 1)), fp - float2(1, 1));
    fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
    Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
}

void Hash_Tchou_2_1_uint(uint2 v, out uint o)
{
    // ~6 alu (2 mul)
    v.y ^= 1103515245U;
    v.x += v.y;
    v.x *= v.y;
    v.x ^= v.x >> 5u;
    v.x *= 0x27d4eb2du;
    o = v.x;
}

void Hash_Tchou_2_1_float(float2 i, out float o)
{
    uint r;
    uint2 v = (uint2) (int2) round(i);
    Hash_Tchou_2_1_uint(v, r);
    o = (r >> 8) * (1.0 / float(0x00ffffff));
}

float SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
{
    float2 i = floor(uv);
    float2 f = frac(uv);
    f = f * f * (3.0 - 2.0 * f);
    uv = abs(frac(uv) - 0.5);
    float2 c0 = i + float2(0.0, 0.0);
    float2 c1 = i + float2(1.0, 0.0);
    float2 c2 = i + float2(0.0, 1.0);
    float2 c3 = i + float2(1.0, 1.0);
    float r0;
    Hash_Tchou_2_1_float(c0, r0);
    float r1;
    Hash_Tchou_2_1_float(c1, r1);
    float r2;
    Hash_Tchou_2_1_float(c2, r2);
    float r3;
    Hash_Tchou_2_1_float(c3, r3);
    float bottomOfGrid = lerp(r0, r1, f.x);
    float topOfGrid = lerp(r2, r3, f.x);
    float t = lerp(bottomOfGrid, topOfGrid, f.y);
    return t;
}

float SimpleNoise_Deterministic(float2 UV, float Scale)
{
    float Out;
    float freq, amp;
    Out = 0.0f;
    freq = pow(2.0, float(0));
    amp = pow(0.5, float(3 - 0));
    Out += SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy * (Scale / freq))) * amp;
    freq = pow(2.0, float(1));
    amp = pow(0.5, float(3 - 1));
    Out += SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy * (Scale / freq))) * amp;
    freq = pow(2.0, float(2));
    amp = pow(0.5, float(3 - 2));
    Out += SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy * (Scale / freq))) * amp;
    
    return Out;
}

void Remap(float In, float2 InMinMax, float2 OutMinMax, out float Out)
{
    Out = OutMinMax.x + (In - InMinMax.x) * (OutMinMax.y - OutMinMax.x) / (InMinMax.y - InMinMax.x);
}

void RandomRange(float2 Seed, float Min, float Max, out float Out)
{
     float randomno =  frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
     Out = lerp(Min, Max, randomno);
}

void Ellipse(float2 UV, float Width, float Height, out float Out)
{
    float d = length((UV * 2 - 1) / float2(Width, Height));
    Out = saturate((1 - d) / fwidth(d));
}

float Polygon(float2 UV, float Sides, float Width, float Height)
{
    float pi = 3.14159265359;
    float aWidth = Width * cos(pi / Sides);
    float aHeight = Height * cos(pi / Sides);
    float2 uv = (UV * 2 - 1) / float2(aWidth, aHeight);
    uv.y *= -1;
    float pCoord = atan2(uv.x, uv.y);
    float r = 2 * pi / Sides;
    float distance = cos(floor(0.5 + pCoord / r) * r - pCoord) * length(uv);

#if defined(SHADER_STAGE_RAY_TRACING)
    return saturate((1.0 - distance) * 1e7);
#else
    return saturate((1 - distance) / fwidth(distance));
#endif
}

void PolarCoordinates(float2 UV, float2 Center, float RadialScale, float LengthScale, out float2 Out)
{
    float2 delta = UV - Center;
    float radius = length(delta) * 2 * RadialScale;
    float angle = atan2(delta.x, delta.y) * 1.0/6.28 * LengthScale;
    Out = float2(radius, angle);
}

float2 PolarMap(float2 uv, float shift, float inner)
{
    uv = float2(0.5, 0.5) - uv;
        
    float px = 1.0 - frac(atan2(uv.y, uv.x) / 6.28 + 0.25) + shift;
    float py = (sqrt(uv.x * uv.x + uv.y * uv.y) * (1.0 + inner * 2.0) - inner) * 2.0;
    
    return float2(px, py);
}


float3 RGBToHSV(float3 rgb)
{
    float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    float4 p = (rgb.g < rgb.b) ? float4(rgb.b, rgb.g, K.w, K.z) : float4(rgb.g, rgb.b, K.x, K.y);
    float4 q = (rgb.r < p.x) ? float4(p.x, p.y, p.w, rgb.r) : float4(rgb.r, p.y, p.z, p.x);

    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

float3 HSVToRGB(float3 hsv)
{
    float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    float3 p = abs(frac(hsv.xxx + K.xyz) * 6.0 - K.www);
    return hsv.z * lerp(K.xxx, saturate(p - K.xxx), hsv.y);
}

float3 AdjustSaturation(float3 rgb, float saturationFactor)
{
    // Converte de RGB para HSV
    float3 hsv = RGBToHSV(rgb);
    
    // Ajusta a saturação multiplicando pelo fator fornecido
    hsv.y = saturate(hsv.y * saturationFactor);

    // Converte de volta para RGB
    return HSVToRGB(hsv);
}

inline float3 RotateHue(float3 color, float hueDegrees)
{
    float angle = radians(hueDegrees);
    float3 k = float3(0.57735, 0.57735, 0.57735);
    float cosA = cos(angle);
    float sinA = sin(angle);

    return color * cosA + cross(k, color) * sinA + k * dot(k, color) * (1 - cosA);
}

float3 hash3(float2 p)
{
    float3 q = float3(dot(p, float2(127.1, 311.7)),
				   dot(p, float2(269.5, 183.3)),
				   dot(p, float2(419.2, 371.9)));
    return frac(sin(q) * 43758.5453);
}

void Voronoise_float(in float2 p, float u, float v, out float OUT)
{
    float k = 1.0 + 63.0 * pow(1.0 - v, 6.0);

    float2 i = floor(p);
    float2 f = frac(p);
    
    float2 a = float2(0.0, 0.0);
    for (int y = -2; y <= 2; y++)
        for (int x = -2; x <= 2; x++)
        {
            float2 g = float2(x, y);
            float3 o = hash3(i + g) * float3(u, u, 1.0);
            float2 d = g - f + o.xy;
            float w = pow(1.0 - smoothstep(0.0, 1.414, length(d)), k);
            a += float2(o.z * w, w);
        }
	
    OUT = a.x / a.y;
}

inline float2 Voronoi_RandomVector(float2 UV, float offset)
{
    float2x2 m = float2x2(15.27, 47.63, 99.41, 89.98);
    UV = frac(sin(mul(UV, m)));
    return float2(sin(UV.y * +offset) * 0.5 + 0.5, cos(UV.x * offset) * 0.5 + 0.5);
}

void Voronoi(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
{
    float2 g = floor(UV * CellDensity);
    float2 f = frac(UV * CellDensity);
    float t = 8.0;
    float3 res = float3(8.0, 0.0, 0.0);

    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            float2 lattice = float2(x, y);
            float2 offset = Voronoi_RandomVector(lattice + g, AngleOffset);
            float d = distance(lattice + offset, f);

            if (d < res.x)
            {
                res = float3(d, offset.x, offset.y);
                Out = res.x;
                Cells = res.y;
            }
        }
    }
}

void CircularOffset_float(float size, float2 uv, float2 uvPI, float fill, out float OUT, out float OUT2)
{
    float color = 0;
    float endColor = 0;
    float2 customUV = float2(0, 0);

    for (int y = 1; y >= -1; y--)
    {
        for (int x = 1; x >= -1; x--)
        {
            customUV = uv + float2(size * x, size * y);
            color = atan2(customUV.x, customUV.y);
            Remap(color, uvPI, float2(0., 1.), color);     
            endColor += floor(color + fill);
        }
    }
    
    OUT = endColor / 9.;
    OUT2 = endColor;

}

float EaseOutQuad(float t)
{
    t = saturate(t);
    float invT = 1.0 - t;
    return 1.0 - (invT * invT);
}

float EaseOutCubic(float t)
{
    t = saturate(t);
    float invT = 1.0 - t;
    return 1.0 - (invT * invT * invT);
}
