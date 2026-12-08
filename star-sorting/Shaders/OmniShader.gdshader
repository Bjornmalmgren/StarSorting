shader_type spatial;
//render_mode unshaded;

uniform vec3 BaseColor: source_color;
uniform sampler2D BaseColorTexture: source_color;
uniform bool UseColorTexture;
<<<<<<< Updated upstream
=======
uniform float Metallic: hint_range(0.0, 1.0, 0.001);
uniform sampler2D MetallicTexture;
uniform bool UseMetallicTexture;
uniform float bands;

>>>>>>> Stashed changes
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
	
<<<<<<< Updated upstream
	
	//OUTPUT
	ALBEDO = Color;
=======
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
>>>>>>> Stashed changes
}

void light() {
	
<<<<<<< Updated upstream
	float NdotL = smoothstep(0.0, 1.0, dot(NORMAL, LIGHT)) * ATTENUATION;
	vec3 NdotLLight = NdotL * LIGHT_COLOR;
	
	
	
	
	
	DIFFUSE_LIGHT += NdotLLight;
=======
	
	
	float LightFactor = clamp(dot(NORMAL, LIGHT), 0.0, 1.0) * ATTENUATION;
	vec3 NdotLLight = LightFactor * LIGHT_COLOR;
	
	vec3 lightbands = (round(LightFactor * bands) / bands) * LIGHT_COLOR;
	
	float SpecularHighlight = smoothstep(-1.0, 1.0,dot(reflect(normalize(VIEW) * vec3(-1.0), NORMAL), normalize(LIGHT)));
	vec3 Specular = pow(SpecularHighlight, 10.0) * ATTENUATION * LIGHT_COLOR * METALLIC * ALBEDO;
	Specular = mix(Specular, step(0.15, Specular), 0.1);
	
	DIFFUSE_LIGHT += mix(NdotLLight, lightbands, 0.5);
	SPECULAR_LIGHT += Specular;
>>>>>>> Stashed changes
}
