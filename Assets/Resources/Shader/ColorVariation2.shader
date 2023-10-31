Shader "Kameron/ColorVariation2" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_Parts1Color ("Parts1 Color", Color) = (1,1,1,1)
		_Parts2Color("Parts2 Color", Color) = (1,1,1,1)
		_Parts3Color("Parts3 Color", Color) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_Parts1Tex("Parts1 (RGB)", 2D) = "white" {}
		_Parts2Tex("Parts2 (RGB)", 2D) = "white" {}
		_Parts3Tex("Parts3 (RGB)", 2D) = "white" {}
	}
	SubShader {
		Tags { "RenderType"="Opaque" }
		
		CGPROGRAM
		#pragma surface surf Lambert fullforwardshadows
		#pragma shader_feature _INTERPOLATED_PARTS_COLOR 
		#pragma shader_feature _INVERT_PARTS_COLOR_MASK

		sampler2D _MainTex;
		sampler2D _Parts1Tex;
		sampler2D _Parts2Tex;
		sampler2D _Parts3Tex;

		struct Input {
			float2 uv_MainTex;
			float2 uv_Parts1Tex;
			float2 uv_Parts2Tex;
			float2 uv_Parts3Tex;
		};

		fixed4 _Color;
		fixed4 _Parts1Color;
		fixed4 _Parts2Color;
		fixed4 _Parts3Color;

		void surf (Input IN, inout SurfaceOutput o) {
			fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * _Color;
			fixed4 p1 = tex2D(_Parts1Tex, IN.uv_Parts1Tex) * _Color;
			fixed4 p2 = tex2D(_Parts2Tex, IN.uv_Parts2Tex) * _Color;
			fixed4 p3 = tex2D(_Parts3Tex, IN.uv_Parts3Tex) * _Color;

			p1.a = 1 - p1.a;
			p2.a = 1 - p2.a;
			p3.a = 1 - p3.a;

			o.Albedo = c.rgb * lerp(float3(1, 1, 1), _Parts1Color.rgb, p1.a);
			o.Albedo = o.Albedo.rgb * lerp(float3(1, 1, 1), _Parts2Color.rgb, p2.a);
			o.Albedo = o.Albedo.rgb * lerp(float3(1, 1, 1), _Parts3Color.rgb, p3.a);

			o.Alpha = 1;
		}
		ENDCG
	} 
	FallBack "Standard"
	//FallBack "Diffuse"
}

