#include "sh_Utils.h"

layout(location = 0) in lowp vec4 v_Colour;
layout(location = 1) in mediump vec2 v_TexCoord;

layout(set = 0, binding = 0) uniform lowp texture2D m_Texture;
layout(set = 0, binding = 1) uniform lowp sampler m_Sampler;

layout(std140, set = 1, binding = 0) uniform m_AnimationData
{
    lowp float progress;
};

layout(location = 0) out vec4 o_Colour;

float alphaFromSignedDistance(float dist)
{
    // Based on <https://bohdon.com/docs/smooth-sdf-shape-edges/>
    const float filterSizeScale = 1.0 / 8.0;

    ivec2 textureResolution = textureSize(sampler2D(m_Texture, m_Sampler), 0);

    vec2 filterVec = vec2(dFdx(v_TexCoord).s, dFdy(v_TexCoord).t) * vec2(textureResolution) * filterSizeScale;
    lowp float filterSize = abs(filterVec.x) + abs(filterVec.y);

    return (dist - 0.5) / filterSize;
}

void main(void)
{
    // todo: workaround for a SPIR-V bug (https://github.com/ppy/osu-framework/issues/5719)
    float one = g_BackbufferDraw ? 1 : 0;

    vec4 texel = texture(sampler2D(m_Texture, m_Sampler), v_TexCoord, -0.9) * one;

    // progress information is stored in the red channel,
    // and alpha information is stored in the green channel.
    float current = texel.r;
    float alpha = alphaFromSignedDistance(texel.g);

    o_Colour = current < progress ? vec4(v_Colour.rgb, v_Colour.a * alpha) : vec4(0);
}
