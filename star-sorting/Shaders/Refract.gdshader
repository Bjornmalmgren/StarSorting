shader_type spatial;
//render_mode depth_draw_always;
//render_mode unshaded;

uniform vec3 BaseColor: source_color;
uniform sampler2D ScreenTexture: hint_screen_texture;
uniform sampler2D MaskTexture;
uniform float bands;
uniform float RefractionStrength = 1.0;

void vertex() {
	// Called for every vertex the material is visible on.
	
	
}

void fragment() {
	// Called for every pixel the material is visible on.
	
	vec2 refNormal = vec2(NORMAL.x, NORMAL.y) * RefractionStrength;
	
	vec2 refUV = SCREEN_UV + refNormal;
	
	vec3 Screen = texture(ScreenTexture, SCREEN_UV).rgb;
	
	//OUTPUT
	ALBEDO = Screen * BaseColor;
	EMISSION = texture(MaskTexture, UV).rgb;
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
