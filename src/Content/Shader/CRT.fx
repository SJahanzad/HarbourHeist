// CRT.fx
// ———————————————————————————————————————————————————————————————
// 1) Declare the texture and sampler
sampler2D s0;

// 2) Your uniforms
cbuffer CRTParams
{
    float2 ScreenSize;   // backbuffer size in pixels
    float  Time;         // seconds since start
}

// 3) Entry point
struct PSInput
{
    float4 Position : SV_POSITION;
    float2 UV       : TEXCOORD0;
};

float4 MainPS(PSInput input) : SV_Target
{
    float2 uv = input.UV;

    // — barrel / pincushion distortion —
    float2 p = uv * 2 - 1;
    float  r2 = dot(p,p);
    p *= lerp(1.0, 1.01, r2);
    uv = p * 0.5 + 0.5;

    // check if uv is out of bounds
    if (uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1)
    {
        return float4(0, 0, 0, 1);
    }

    float4 c = tex2D(s0, uv);

    // — scanlines & noise —
    float scan  = sin((uv.y * ScreenSize.y / 3 + Time * 30) * 3.14159) * 0.04;
    float noise = (frac(sin(dot(uv + Time, float2(12.9898,78.233))) * 43758.5453) - 0.5) * 0.06;
    c.rgb += scan + noise;

    return c;
}

// 5) Technique targeting ps_4_0 (or level 9_1 if you need to support older hardware)
technique CRT
{
    pass P0
    {
        PixelShader = compile ps_2_0 MainPS();
    }
}
