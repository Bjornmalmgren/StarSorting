shader_type spatial;
//render_mode unshaded;

uniform vec3 BaseColor: source_color;
uniform sampler2D BaseColorTexture: source_color;
uniform bool UseColorTexture;
void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	// Called for every pixel the material is visible on.
	vec3 Color = vec3(1.0);
	
	if (UseColorTexture == true) {
		Color = texture(BaseColorTexture, UV).rgb;
	}
	else {
		Color = BaseColor;
	}
	
	
	//OUTPUT
	ALBEDO = Color;
}

void light() {
	
	float NdotL = smoothstep(0.0, 1.0, dot(NORMAL, LIGHT)) * ATTENUATION;
	vec3 NdotLLight = NdotL * LIGHT_COLOR;
	
	
	
	
	
	DIFFUSE_LIGHT += NdotLLight;
}
