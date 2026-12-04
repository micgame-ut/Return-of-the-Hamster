#ifndef BAKED_SKY_INCLUDED
#define BAKED_SKY_INCLUDED

TEXTURECUBE(_BakedSky);
SAMPLER(sampler_BakedSky);

void BakedSky_float(float3 Dir, out float3 Out)
{
    Out = SAMPLE_TEXTURECUBE_LOD(_BakedSky, sampler_BakedSky, Dir, 0).rgb;
}

void BakedSky_half(half3 Dir, out half3 Out)
{
    Out = SAMPLE_TEXTURECUBE_LOD(_BakedSky, sampler_BakedSky, Dir, 0).rgb;
}

#endif
