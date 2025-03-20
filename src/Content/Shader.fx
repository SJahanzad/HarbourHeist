sampler s0;

float4 PixelShaderFunction(float2 coords: TEXCOORD0) : COLOR0
{
    float4 color = tex2D(s0, coords);
    int red = (int)(color.r * 255);
    int green = (int)(color.g * 255);
    int blue = (int)(color.b * 255);
    if (red >= 190 && green <= 45 && blue <= 30)
    {
        return float4(27 / 255.0f, 41 / 255.0f, 196 / 255.0f, 1);
    }
    return color;
}

technique Technique1
{
    pass Pass1
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}
