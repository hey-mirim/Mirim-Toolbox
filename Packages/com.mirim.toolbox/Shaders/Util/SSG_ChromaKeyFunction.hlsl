float3 RGBtoYUV_ChromaKey(float3 rgb)
{
    float3x3 m = float3x3(
        0.299, 0.587, 0.114,
        -0.14713, -0.28886, 0.436,
        0.615, -0.51499, -0.10001
    );
    return mul(m, rgb);
}

void ChromaKeyFunction_float(
    float3 InputColor,          // Cor de entrada (RGB)
    float3 KeyColor,            // Cor chave a ser removida
    float Tolerance,            // Tolerância (0-1)
    float SoftEdge,             // Suavização de bordas (0-1)
    float DespillStrength,      // Força da correção de despill (0-1)
    out float3 OutputColor,     // Cor de saída (RGB)
    out float Alpha             // Valor alpha (transparência)
)
{
    // Converte cores para espaço YUV para melhor separação
    float3 inputYUV = RGBtoYUV_ChromaKey(InputColor);
    float3 keyYUV = RGBtoYUV_ChromaKey(KeyColor);
    
    // Calcula distância no espaço UV (crominância)
    float2 inputUV = inputYUV.yz;
    float2 keyUV = keyYUV.yz;
    float distance = length(inputUV - keyUV);
    
    // Cria máscara de transparência com suavização
    Alpha = smoothstep(Tolerance - SoftEdge, Tolerance + SoftEdge, distance);
    
    // Aplica correção de despill
    float3 correctedColor = InputColor;
    
    // Para chroma key verde
    if (KeyColor.g > KeyColor.r && KeyColor.g > KeyColor.b)
    {
        float spillAmount = max(0, InputColor.g - max(InputColor.r, InputColor.b));
        correctedColor.g = InputColor.g - spillAmount * DespillStrength;
    }
    // Para chroma key azul
    else if (KeyColor.b > KeyColor.r && KeyColor.b > KeyColor.g)
    {
        float spillAmount = max(0, InputColor.b - max(InputColor.r, InputColor.g));
        correctedColor.b = InputColor.b - spillAmount * DespillStrength;
    }
    
    OutputColor = correctedColor;
}

void ChromaKeySimple_float(
    float3 InputColor,          // Cor de entrada (RGB)
    float3 KeyColor,            // Cor chave a ser removida
    float Threshold,            // Limite de remoção (0-1)
    float Smoothness,           // Suavidade da transição (0-1)
    out float3 OutputColor,     // Cor de saída (RGB)
    out float Alpha             // Valor alpha (transparência)
)
{
    // Calcula distância direta no espaço RGB
    float distance = length(InputColor - KeyColor);
    
    // Cria máscara de transparência
    Alpha = smoothstep(Threshold - Smoothness, Threshold + Smoothness, distance);
    
    // Retorna cor original (sem correção de despill)
    OutputColor = InputColor;
}

// Função avançada com mais controles
void ChromaKeyAdvanced_float(
    float3 InputColor,          // Cor de entrada (RGB)
    float3 KeyColor,            // Cor chave a ser removida
    float Tolerance,            // Tolerância (0-1)
    float SoftEdge,             // Suavização de bordas (0-1)
    float DespillStrength,      // Força da correção de despill (0-1)
    float Brightness,           // Ajuste de brilho (0-2)
    float Contrast,             // Ajuste de contraste (0-2)
    float3 TintColor,           // Cor de matiz
    out float3 OutputColor,     // Cor de saída (RGB)
    out float Alpha             // Valor alpha (transparência)
)
{
    // Converte cores para espaço YUV
    float3 inputYUV = RGBtoYUV_ChromaKey(InputColor);
    float3 keyYUV = RGBtoYUV_ChromaKey(KeyColor);
    
    // Calcula distância no espaço UV
    float2 inputUV = inputYUV.yz;
    float2 keyUV = keyYUV.yz;
    float distance = length(inputUV - keyUV);
    
    // Cria máscara de transparência
    Alpha = smoothstep(Tolerance - SoftEdge, Tolerance + SoftEdge, distance);
    
    // Correção de despill
    float3 correctedColor = InputColor;
    
    if (KeyColor.g > KeyColor.r && KeyColor.g > KeyColor.b)
    {
        float spillAmount = max(0, InputColor.g - max(InputColor.r, InputColor.b));
        correctedColor.g = InputColor.g - spillAmount * DespillStrength;
    }
    else if (KeyColor.b > KeyColor.r && KeyColor.b > KeyColor.g)
    {
        float spillAmount = max(0, InputColor.b - max(InputColor.r, InputColor.g));
        correctedColor.b = InputColor.b - spillAmount * DespillStrength;
    }
    
    // Aplica ajustes de cor
    correctedColor = (correctedColor - 0.5) * Contrast + 0.5; // Contraste
    correctedColor *= Brightness; // Brilho
    correctedColor *= TintColor; // Matiz
    
    OutputColor = correctedColor;
}

