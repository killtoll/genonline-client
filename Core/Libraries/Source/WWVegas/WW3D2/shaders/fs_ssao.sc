$input v_texcoord0

// TheSuperHackers @feature bobtista 15/06/2026 Screen-space ambient occlusion.
// Reconstructs view-space position from the scene depth target and samples a
// camera-facing hemisphere; a sample is occluded when the stored geometry at its
// screen position is closer to the camera than the sample point. Output is a
// single AO factor (1 = unoccluded).

#include <bgfx_shader.sh>

SAMPLER2D(s_sceneDepth, 1); // R32F, stores clip.z/clip.w (homogeneous depth)

uniform mat4 u_ssaoInvProj;
uniform mat4 u_ssaoProj;
uniform vec4 u_ssaoParams;    // x = radius, y = intensity, z = bias
uniform vec4 u_postTexelSize; // .xy = 1/width, 1/height

#define SSAO_SAMPLES 12

vec3 reconstructViewPos(vec2 uv, float ndcDepth)
{
	vec2 ndcXY = uv * 2.0 - 1.0;
#if !BGFX_SHADER_LANGUAGE_GLSL
	ndcXY.y = -ndcXY.y;
#endif
	vec4 clip = vec4(ndcXY, ndcDepth, 1.0);
	vec4 view = mul(u_ssaoInvProj, clip);
	return view.xyz * sign(view.w) / max(abs(view.w), 0.0000001);
}

// KT Ultra. Screen-space horizon sampling in view units, reconstructed at
// output resolution from the high-resolution depth target. Keep light on
// uninterrupted sloping terrain by comparing taps to the receiver plane.
void main()
{
    vec2 uv = v_texcoord0;
    float depth = texture2D(s_sceneDepth,uv).x;
    if (depth >= 0.99999 || depth <= 0.00001)
    {
        gl_FragColor = vec4(1.0,1.0,1.0,1.0);
        return;
    }
    vec2 px = u_postTexelSize.xy;
    vec3 center = reconstructViewPos(uv,depth);
    vec2 stepX = vec2(px.x,0.0);
    vec2 stepY = vec2(0.0,px.y);
    vec3 r = reconstructViewPos(uv+stepX,texture2D(s_sceneDepth,uv+stepX).x) - center;
    vec3 l = center - reconstructViewPos(uv-stepX,texture2D(s_sceneDepth,uv-stepX).x);
    vec3 d = reconstructViewPos(uv+stepY,texture2D(s_sceneDepth,uv+stepY).x) - center;
    vec3 u = center - reconstructViewPos(uv-stepY,texture2D(s_sceneDepth,uv-stepY).x);
    vec3 plane = cross(abs(r.z)<abs(l.z)?r:l, abs(d.z)<abs(u.z)?d:u);
    plane *= inversesqrt(max(dot(plane,plane),1e-12));
    if(dot(plane,center)>0.0) plane = -plane;
    float radius = u_ssaoParams.x;
    vec4 clip = mul(u_ssaoProj,vec4(center,1.0));
    vec4 shift = mul(u_ssaoProj,vec4(radius,radius,0.0,0.0));
    vec2 sizeUV = min(abs(shift.xy)*(0.5/max(abs(clip.w),0.001)),px*60.0);
    // Spiral pairs are stable within each native pixel. Pairs straddle the
    // fragment to avoid directional bias at vertical edges.
    float angle = fract(52.982*fract(dot(floor(uv/px),vec2(0.06711056,0.00583715))))*6.2831853;
    vec2 axis = vec2(cos(angle),sin(angle));
    float occlusion=0.0;
    for(int i=0;i<SSAO_SAMPLES;++i)
    {
        float fraction = (float(i)+0.6)/float(SSAO_SAMPLES);
        vec2 p = uv + axis*sizeUV*(0.052+0.948*fraction*fraction);
        axis = vec2(-0.737369*axis.x - 0.675490*axis.y,0.675490*axis.x - 0.737369*axis.y);
        float z = texture2D(s_sceneDepth,p).x;
        vec3 delta = reconstructViewPos(p,z)-center;
        float dist2=max(dot(delta,delta),0.0001);
        float w = 1.0 - smoothstep(radius*radius*0.055,radius*radius,dist2);
        float slope = max(0.0,(dot(plane,delta)-u_ssaoParams.z)*inversesqrt(dist2)-0.055);
        if (p.x>0.0 && p.x<1.0 && p.y>0.0 && p.y<1.0 && z>0.00001 && z<0.99999)
            occlusion += w*slope;
    }
    float ao=clamp(1.0-occlusion*(u_ssaoParams.y/float(SSAO_SAMPLES)),0.62,1.0);
    // The two blur passes use the other channels as a depth guide.
    float guide = min(abs(center.z)*(1.0/2048.0),0.99999)*255.0;
    gl_FragColor = vec4(ao,floor(guide)/255.0,fract(guide),1.0);
}
