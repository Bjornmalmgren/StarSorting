shader_type spatial;
//render_mode unshaded;
render_mode shadows_disabled;

uniform vec3 BaseColor: source_color;
uniform vec3 GlowColor: source_color;
uniform sampler2D BaseColorTexture: source_color;
uniform bool UseColorTexture;
uniform float Metallic: hint_range(0.0, 1.0, 0.001);
uniform sampler2D MetallicTexture;
uniform bool UseMetallicTexture;
uniform float bands;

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
	
	float Metal = 1.0;
	
	if (UseMetallicTexture == true) {
		Metal = texture(MetallicTexture, UV).r;
	}
	else {
		Metal = Metallic;
	}
	
	
	//OUTPUT
	ALBEDO = Color;
	METALLIC = Metal;
}

void light() {
	
	
	float LightFactor = smoothstep(0.0, 1.0, dot(NORMAL, LIGHT)) * ATTENUATION;
	float SSS_LightFactor = smoothstep(-1.0, 1.0, dot(NORMAL, LIGHT)) * ATTENUATION;
	vec3 NdotLight = LightFactor * LIGHT_COLOR;
	vec3 Halfdot = SSS_LightFactor * LIGHT_COLOR * GlowColor;
	
	float CombinedLightFactor = LightFactor + (SSS_LightFactor * (1.0 - METALLIC));
	
	vec3 LightBands = (round(LightFactor * bands) / bands) * LIGHT_COLOR;
	vec3 SSS_LightBands = (round(SSS_LightFactor * bands) / bands) * LIGHT_COLOR * GlowColor;
	
	vec3 CombinedLightColor = LightBands + (SSS_LightBands * (1.0 - METALLIC));
	
	float SpecularHighlight = smoothstep(-1.0, 1.0,dot(reflect(normalize(VIEW) * vec3(-1.0), NORMAL), normalize(LIGHT)));
	vec3 Specular = pow(SpecularHighlight, 10.0) * ATTENUATION * LIGHT_COLOR * METALLIC * ALBEDO;
	Specular = mix(Specular, step(0.15, Specular), 0.1);
	
	DIFFUSE_LIGHT += CombinedLightColor;
	SPECULAR_LIGHT += Specular;
}
