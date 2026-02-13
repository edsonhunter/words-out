Shader "myShader/Default"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Clock ("Clock Texture", 2D) = "white"{}
		_Color ("Tint", Color) = (1,1,1,1)
        _ClockColor ("Clock Color", Color) = (1, 1, 1, 1)
        _Speed ("Speed", Range(1, 10)) = 1
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
	}

	SubShader
	{
		Tags
		{ 
			"Queue"="Transparent" 
			"IgnoreProjector"="True" 
			"RenderType"="Transparent" 
			"PreviewType"="Plane"
			"CanUseSpriteAtlas"="True"
		}

		Cull Off
		Lighting Off
		ZWrite Off
		Blend One OneMinusSrcAlpha

		Pass
		{
		CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ PIXELSNAP_ON
			#include "UnityCG.cginc"
			
			struct appdata_t
			{
				float4 vertex   : POSITION;
				float4 color    : COLOR;
				float2 texcoord : TEXCOORD0;
                float2 texcoord1 : TEXCOORD1;
			};

			struct v2f
			{
				float4 vertex   : SV_POSITION;
				fixed4 color    : COLOR;
				float2 texcoord  : TEXCOORD0;
                float2 texcoord1 : TEXCOORD1;
			};
			
			fixed4 _Color, _ClockColor;
            sampler2D _MainTex, _Clock;
            float4 _Clock_ST;
			sampler2D _AlphaTex;
			float _AlphaSplitEnabled;
            float _Speed;

			v2f vert(appdata_t IN)
			{
				v2f OUT;
				OUT.vertex = UnityObjectToClipPos(IN.vertex);
				OUT.texcoord = IN.texcoord;
                OUT.texcoord1 = TRANSFORM_TEX(IN.texcoord1, _Clock);
				OUT.color = IN.color * _Color;
				#ifdef PIXELSNAP_ON
				OUT.vertex = UnityPixelSnap (OUT.vertex);
				#endif

				return OUT;
			}

			fixed4 SampleSpriteTexture (float2 uv)
			{
				fixed4 color = tex2D (_MainTex, uv);

#if UNITY_TEXTURE_ALPHASPLIT_ALLOWED
				if (_AlphaSplitEnabled)
					color.a = tex2D (_AlphaTex, uv).r;
#endif //UNITY_TEXTURE_ALPHASPLIT_ALLOWED

				return color;
			}

			fixed4 frag(v2f IN) : SV_Target
			{
				fixed4 c = SampleSpriteTexture (IN.texcoord) * IN.color;
                fixed4 clock = tex2D(_Clock, float2(IN.texcoord1.x * (_Time.x * _Speed), IN.texcoord1.y * (_Time.x * _Speed))) * _ClockColor;
				c.rgb *= c.a;
				return clock;
			}
		ENDCG
		}
	}
}