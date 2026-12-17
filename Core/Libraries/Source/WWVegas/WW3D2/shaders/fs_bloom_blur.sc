$input v_texcoord0

// TheSuperHackers @feature bobtista 15/06/2026 Separable Gaussian blur for bloom.
// Run once horizontally then once vertically (direction from u_bloomBlurDir) over
// the half-res bright-pass target.

#include <bgfx_shader.sh>

SAMPLER2D(s_tex0, 0);

uniform vec4 u_bloomBlurDir; // xy = texel step in the blur direction

void main()
{
	// 5-tap Gaussian using linear-sampling offsets/weights (9-tap kernel folded to 5 fetches).
	vec2 d = u_bloomBlurDir.xy;
    if (u_bloomBlurDir.z > 0.5)
    {
        // Depth-guided contact blur. Integer taps preserve the depth packed in GB.
        vec3 center = texture2D(s_tex0,v_texcoord0).rgb;
        float z0 = center.g + center.b * (1.0/255.0);
        float total = center.r;
        float weight = 1.0;
        for (int k=-3;k<=3;++k)
        {
            if(k!=0)
            {
                vec3 samp=texture2D(s_tex0,v_texcoord0+d*float(k)).rgb;
                float dz = abs(samp.g+samp.b*(1.0/255.0)-z0)*2048.0;
                float wk = (1.0-smoothstep(0.45,2.45,dz))*exp2(-0.26*float(k*k));
                total+=wk*samp.r;
                weight+=wk;
            }
        }
        gl_FragColor=vec4(total/weight,center.gb,1.0);
        return;
    }
	vec3 sum = texture2D(s_tex0, v_texcoord0).rgb * 0.227027;
	sum += texture2D(s_tex0, v_texcoord0 + d * 1.3846).rgb * 0.316216;
	sum += texture2D(s_tex0, v_texcoord0 - d * 1.3846).rgb * 0.316216;
	sum += texture2D(s_tex0, v_texcoord0 + d * 3.2308).rgb * 0.070270;
	sum += texture2D(s_tex0, v_texcoord0 - d * 3.2308).rgb * 0.070270;
	gl_FragColor = vec4(sum, 1.0);
}
