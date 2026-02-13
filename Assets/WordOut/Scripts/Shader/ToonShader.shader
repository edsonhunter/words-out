Shader "Trab1/ToonShader"
{
    Properties
    {

		_Color("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}

		//Calcula a intensidade da sombra
		[HDR] 
		_AmbientColor ("Ambient Color", Color) = (0.4, 0.4, 0.4, 1)

		//Propriedades para o Especular
		[HDR]
		_SpecColor ("Specular Color", Color) = (0.9, 0.9, 0.9, 1)
		_Ns ("Glossiness", Range(0,12)) = 3
		_SpecDetail("Specular Detail", 2D) = "white"{}

		//Propriedades para o Fresnel
		[HDR]
		_FresnelColor  ("Fresnel Color", Color) = (1,1,1,1)
		_FresnelAmount ("Fresnel Intensity", Range(0,1)) = 0.5
		_FresnelLimit  ("Fresnel Limite", Range(0,1)) = 0.2

    }
    SubShader
    {
        Tags { 			
				"RenderType"="Opaque"
				//"LightMode" = "ForwardBase"
				"PassFlags" = "OnlyDirectional"
			 }

        CGPROGRAM
        #pragma surface surf MToon

        sampler2D _MainTex;
		sampler2D _SpecDetail;
		float _FresnelAmount;
		float _FresnelLimit;
		float _Ns; //Concentração Especular

        struct Input
        {
            float2 uv_MainTex;
        };

		fixed4 _Color;
		fixed4 _FresnelColor;
		fixed4 _AmbientColor;

		half4 LightingMToon (SurfaceOutput s, half3 lightDir, half3 viewDir, half atten)
		{
			s.Normal = normalize(s.Normal);
			viewDir = normalize(viewDir);

			//Calculo de Bling Phong com alterações
			//Calcula a iluminação da Luz Direcional
			half  ndotl  = saturate(dot(s.Normal, lightDir));
			half3 h      = normalize(lightDir + viewDir); //halfVector
			float ndoth  = saturate(dot(s.Normal, h));

			//float lightIntensity = ndotl > 0 ? 1 : 0; // Borda sharp do toon shader, se NdotL for maior que 1 ele coloca intensidade como 1

			//Borda do toon mais suave de acordo com o Smoothstep
			float lightIntensity = smoothstep(0, 0.02, ndotl);
			float ndotns = pow(ndoth * lightIntensity, _Ns * _Ns); //Intensidade do Especular
			ndotns *= tex2D(_SpecDetail, s.Normal * 2).r; //Adiciona os "risquinhos" no brilho

			//Deixar especular Sharp
			float specularSmooth = smoothstep(0.005, 0.01, ndotns);
			float4 specular = specularSmooth * _SpecColor; //Cor do Especular

			//Fresnel
			float4 fresnelDot = 1 - dot(viewDir, s.Normal);
			float fresnelIntensity = fresnelDot * pow(ndotl, _FresnelLimit);
			fresnelIntensity = smoothstep(_FresnelAmount - 0.01, _FresnelAmount + 0.01, fresnelIntensity); //Fresnel Sharp

			float4 fresnel = fresnelIntensity * _FresnelColor;
			
			//Multiplica a intensidade da luz com as
			//propriedades de Cor e Intensidade da Luz da cena
			//_LightColor0 é um Vector4 (cor.r, cor.g, cor.b, intensidade) da luz
			float4 light = lightIntensity * _LightColor0;

			float4 corfinal;
			corfinal.rgb = s.Albedo * (_AmbientColor + light + specular + fresnel);
			corfinal.a = s.Alpha;

			return corfinal;
		}

        void surf (Input IN, inout SurfaceOutput o)
        {
			float4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb * _Color;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
