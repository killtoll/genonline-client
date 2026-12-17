$input v_sceneDepth

// TheSuperHackers @feature bobtista 27/04/2026 Write normalized scene
// depth into an R32F render target for future post effects and particles.

#include <bgfx_shader.sh>

void main()
{
	gl_FragColor = vec4(gl_FragCoord.z, gl_FragCoord.z, gl_FragCoord.z, 1.0); // use raster depth, not perspective-interpolated z/w
}
