Shader "Kameron/ColorVariation" {
	Properties{
		_Color("Color", Color) = (1,1,1,1)
		_Parts1Color("Parts1 Color", Color) = (1,1,1,1)
		_Parts2Color("Parts2 Color", Color) = (1,1,1,1)
		_Parts3Color("Parts3 Color", Color) = (1,1,1,1)
		_MainTex("Albedo (RGB)", 2D) = "white" {}
		_Parts1Tex("Parts1 (RGB)", 2D) = "white" {}
		_Parts2Tex("Parts2 (RGB)", 2D) = "white" {}
		_Parts3Tex("Parts3 (RGB)", 2D) = "white" {}
		_Glossiness("Smoothness", Range(0,1)) = 0.5
		_Metallic("Metallic", Range(0,1)) = 0.0
	}
	SubShader{
		Tags{ "RenderType" = "Opaque" }
		LOD 200
		cull off

		CGPROGRAM
		// Physically based Standard lighting model, and enable shadows on all light types
#pragma surface surf JP fullforwardshadows 
#pragma surface surf Lambert fullforwardshadows
		// Use shader model 3.0 target, to get nicer looking lighting
#pragma target 3.0
#include "UnityPBSLighting.cginc"

		//BRDF1

		half4 BRDFjp_Unity_PBS(half3 diffColor, half3 specColor, half oneMinusReflectivity, half oneMinusRoughness,half3 normal, half3 viewDir,UnityLight light, UnityIndirect gi)
		{
			half roughness = 1 - oneMinusRoughness;
			half3 halfDir = Unity_SafeNormalize(light.dir + viewDir);
			half nl = light.ndotl;
			half nh = BlinnTerm(normal, halfDir);
			half nv = DotClamped(normal, viewDir);
			half lv = DotClamped(light.dir, viewDir);
			half lh = DotClamped(light.dir, halfDir);
#if UNITY_BRDF_GGX
			half V = SmithGGXVisibilityTerm(nl, nv, roughness);
			half D = GGXTerm(nh, roughness);
#else
			half V = SmithBeckmannVisibilityTerm(nl, nv, roughness);
			half D = NDFBlinnPhongNormalizedTerm(nh, RoughnessToSpecPower(roughness));
#endif
			half nlPow5 = Pow5(1 - nl);
			half nvPow5 = Pow5(1 - nv);
			half Fd90 = 0.5 + 2 * lh * lh * roughness;
			half disneyDiffuse = (1 + (Fd90 - 1) * nlPow5) * (1 + (Fd90 - 1) * nvPow5);

			half specularTerm = max(0, (V * D * nl) * unity_LightGammaCorrectionConsts_PIDiv4);
			half diffuseTerm = disneyDiffuse * nl;

			half grazingTerm = saturate(oneMinusRoughness + (1 - oneMinusReflectivity));
			half3 color = diffColor * (gi.diffuse + light.color * diffuseTerm)
				+ specularTerm * light.color * FresnelTerm(specColor, lh)
				+ gi.specular * FresnelLerp(specColor, grazingTerm, nv);
			return half4(color, 1);
		}
		
		inline half4 LightingJP(SurfaceOutputStandard s, half3 viewDir, UnityGI gi)
		{
			s.Normal = normalize(s.Normal);
			half oneMinusReflectivity;
			half3 specColor;
			s.Albedo = DiffuseAndSpecularFromMetallic(s.Albedo, s.Metallic, /*out*/ specColor, /*out*/ oneMinusReflectivity);
			half outputAlpha;
			s.Albedo = PreMultiplyAlpha(s.Albedo, s.Alpha, oneMinusReflectivity, /*out*/ outputAlpha);
			half4 c = BRDFjp_Unity_PBS(s.Albedo, specColor, oneMinusReflectivity, s.Smoothness, s.Normal, viewDir, gi.light, gi.indirect);
			c.a = outputAlpha;
			return c;
		}

		inline void LightingJP_GI(
			SurfaceOutputStandard s,
			UnityGIInput data,
			inout UnityGI gi)
		{
			gi = UnityGlobalIllumination(data, s.Occlusion, s.Smoothness, s.Normal);
		}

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

		half _Glossiness;
		half _Metallic;

		fixed4 _Color;
		fixed4 _Parts1Color;
		fixed4 _Parts2Color;
		fixed4 _Parts3Color;

		void surf(Input IN, inout SurfaceOutputStandard o) {
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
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
			
			o.Metallic = _Metallic;
			o.Smoothness = _Glossiness;
		}
		ENDCG
	}
	FallBack "Diffuse"
}