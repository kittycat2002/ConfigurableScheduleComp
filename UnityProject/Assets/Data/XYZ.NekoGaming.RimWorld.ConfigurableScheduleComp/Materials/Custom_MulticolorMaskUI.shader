Shader "Custom/MulticolorMaskUI"
{
	Properties
	{
		_MainTex ("Texture", any) = "white" {}
		_MaskTex ("Mask texture", 2D) = "black" {}
	}
	SubShader
	{
		Pass
		{
			Name ""
			Blend SrcAlpha OneMinusSrcAlpha, One One
			ZClip On
			ZTest Always
			ZWrite Off
			Cull Off
			CGPROGRAM
			#include "UnityCG.cginc"

			#pragma vertex vert
			#pragma fragment frag


			struct appdata
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
				float2 texcoord : TEXCOORD;
			};

			struct v2f
			{
				float4 position : SV_POSITION;
				float4 color : COLOR;
				float2 texcoord : TEXCOORD;
				float2 texcoord1 : TEXCOORD1;
			};

			float4x4 unity_GUIClipTextureMatrix;
			float4 _MainTex_ST;

			v2f vert(appdata v)
			{
				v2f o;
				o.position = UnityObjectToClipPos(v.vertex.xyz);
				o.color = v.color;
				float3 view_pos = UnityObjectToViewPos(v.vertex.xyz);
				o.texcoord1 = mul(unity_GUIClipTextureMatrix, float4(view_pos.xy, 0, 1.0));
				o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				return o;
			}

			struct fout
			{
				float4 sv_target : SV_Target;
			};

			float _ManualTex2SRGB;
			float4 _Colors[12];

			sampler2D _MainTex;
			sampler2D _MaskTex;
			sampler2D _GUIClipTexture;

			fout frag(v2f inp)
			{
				fout o;
				half4 main_color = tex2D(_MainTex, inp.texcoord.xy);
				half4 mask_color = tex2D(_MaskTex, inp.texcoord.xy);
				half4 clip_tex = tex2D(_GUIClipTexture, inp.texcoord1.xy);
				half3 color = mask_color * 255;
				half3 num = color.xyz % 4;
				color.xyz -= num;
				half3 channels_0 = num / 3;
				num = color.xyz / 4 % 4;
				color.xyz -= num * 4;
				half3 channels_1 = num / 3;
				num = color.xyz / 16 % 4;
				color.xyz -= num * 16;
				half3 channels_2 = num / 3;
				num = color.xyz / 64 % 4;
				half3 channels_3 = num / 3;
				half4 final_color = lerp(1, _Colors[0], channels_0.z);
				final_color *= lerp(1, _Colors[1], channels_1.z);
				final_color *= lerp(1, _Colors[2], channels_2.z);
				final_color *= lerp(1, _Colors[3], channels_3.z);
				final_color *= lerp(1, _Colors[4], channels_0.y);
				final_color *= lerp(1, _Colors[5], channels_1.y);
				final_color *= lerp(1, _Colors[6], channels_2.y);
				final_color *= lerp(1, _Colors[7], channels_3.y);
				final_color *= lerp(1, _Colors[8], channels_0.x);
				final_color *= lerp(1, _Colors[9], channels_1.x);
				final_color *= lerp(1, _Colors[10], channels_2.x);
				final_color *= lerp(1, _Colors[11], channels_3.x);

				main_color = lerp(main_color, main_color * final_color, mask_color.w);
				main_color.w *= clip_tex.w;
				o.sv_target.xyzw = main_color;
				return o;
			}
			ENDCG

		}
	}
}