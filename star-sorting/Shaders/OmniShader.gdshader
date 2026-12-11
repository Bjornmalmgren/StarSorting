shader_type spatial;
//render_mode unshaded;

uniform vec3 BaseColor: source_color;
uniform sampler2D BaseColorTexture: source_color;
uniform bool UseColorTexture;
uniform float Metallic: hint_range(0.0, 1.0, 0.001);
uniform sampler2D MetallicTexture;
uniform bool UseMetallicTexture;
uniform float bands;

//FRUNCTIONS
float banding(float input){
	float lightbands = (round(input * bands) / bands);
	return lightbands;
}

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
	
	float NdotL = smoothstep(0.0, 1.0, dot(NORMAL, LIGHT)) * ATTENUATION;
	vec3 NdotLLight = NdotL * LIGHT_COLOR;
	
	vec3 LightBands = (round(NdotL * bands) / bands) * LIGHT_COLOR;
	
	//calculating specular
	float SpecularHighlight = smoothstep(-1.0, 1.0,dot(reflect(normalize(VIEW) * vec3(-1.0), NORMAL), normalize(LIGHT)));
	
	float SpecularFactor = pow(SpecularHighlight, 10.0) * ATTENUATION * METALLIC;
	vec3 SpecularLight = SpecularFactor * LIGHT_COLOR * ALBEDO;
	
	vec3 SpecularBands = banding(SpecularFactor) * LIGHT_COLOR * ALBEDO;
	
	
	//banding specular light
	
	
	
	DIFFUSE_LIGHT += mix(NdotLLight, LightBands, 0.5);
	SPECULAR_LIGHT += mix(SpecularLight, SpecularBands, 0.5);
}
