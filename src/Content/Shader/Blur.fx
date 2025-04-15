sampler2D s0;
float2 TextureSize; 
float Weights[5] = {0.2270270270, 0.1945945946, 0.1216216216, 0.0540540541, 0.0162162162};

float4 Blur(float2 texCoord, float2 texOffset)
{
    float4 result = tex2D(s0, texCoord) * 0.2270270270;
    result += tex2D(s0, texCoord + texOffset * 1) * 0.1945945946;
    result += tex2D(s0, texCoord - texOffset * 1) * 0.1945945946;
    result += tex2D(s0, texCoord + texOffset * 2) * 0.1216216216;
    result += tex2D(s0, texCoord - texOffset * 2) * 0.1216216216;
    result += tex2D(s0, texCoord + texOffset * 3) * 0.0540540541;
    result += tex2D(s0, texCoord - texOffset * 3) * 0.0540540541;
    result += tex2D(s0, texCoord + texOffset * 4) * 0.0162162162;
    result += tex2D(s0, texCoord - texOffset * 4) * 0.0162162162;

    return result;
}

float4 BlurH(float2 texCoord : TEXCOORD0) : COLOR0
{
    float2 texOffset = float2(1.0 / TextureSize.x, 0.0); // horizontal
    return Blur(texCoord, texOffset);
}

float4 BlurV(float2 texCoord : TEXCOORD0) : COLOR0
{
    float2 texOffset = float2(0.0, 1.0 / TextureSize.y); // vertical
    return Blur(texCoord, texOffset);
}

technique BlurHorizontal
{
    pass Pass1
    {
        PixelShader = compile ps_3_0 BlurH();
    }
}

technique BlurVertical
{
    pass Pass1
    {
        PixelShader = compile ps_3_0 BlurV();
    }
}
