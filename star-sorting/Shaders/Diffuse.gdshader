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
	
	vec3 NdotL = clamp(dot(NORMAL, LIGHT), 0.0, 1.0) * ATTENUATION * LIGHT_COLOR;
	
	vec3 LightCell = vec3(0.0);
	if ((clamp(dot(NORMAL, LIGHT), 0.0, 1.0) * ATTENUATION) > 0.1) {
		LightCell = vec3(1.0);
	}
	else (((clamp(dot(NORMAL, LIGHT), 0.0, 1.0) * ATTENUATION) > 0.2)){
		LightCell = vec3(0.0);
	}
	
	LightCell = LightCell * clamp(NdotL, 0.0, 1.0) * LIGHT_COLOR;
	LightCell = LightCell + NdotL * 0.1;
	
	
	DIFFUSE_LIGHT += LightCell;
}
