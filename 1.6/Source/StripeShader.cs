using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace ConfigurableScheduleComp;

[StaticConstructorOnStartup]
public static class StripeShader
{
	public static readonly Shader multicolorMaskShader = ShaderDatabase.LoadShader("Custom_MulticolorMaskUI");
	public static readonly Texture2D textureTwo = ContentFinder<Texture2D>.Get("UI/Stripes/Two");
	public static readonly Texture2D textureThree = ContentFinder<Texture2D>.Get("UI/Stripes/Three");
	public static readonly Texture2D textureFour = ContentFinder<Texture2D>.Get("UI/Stripes/Four");
	public static readonly Texture2D textureFive = ContentFinder<Texture2D>.Get("UI/Stripes/Five");
	public static readonly Texture2D textureSix = ContentFinder<Texture2D>.Get("UI/Stripes/Six");
	public static readonly Texture2D textureSeven = ContentFinder<Texture2D>.Get("UI/Stripes/Seven");
	public static readonly Texture2D textureEight = ContentFinder<Texture2D>.Get("UI/Stripes/Eight");
	public static readonly Texture2D textureNine = ContentFinder<Texture2D>.Get("UI/Stripes/Nine");
	public static readonly Texture2D textureTen = ContentFinder<Texture2D>.Get("UI/Stripes/Ten");
	public static readonly Texture2D textureEleven = ContentFinder<Texture2D>.Get("UI/Stripes/Eleven");
	public static readonly Texture2D textureTwelve = ContentFinder<Texture2D>.Get("UI/Stripes/Twelve");

	private static readonly Color neutralColor = new(0.5f, 0.5f, 0.5f, 0.5f);

	private const string ColorsName = "_Colors";

	public static readonly int colors = Shader.PropertyToID(ColorsName);

	private static readonly Material stripedMaterial =
		MaterialPool.MatFrom(Texture2D.whiteTexture, multicolorMaskShader, Color.white);

	public static readonly Texture2D[] maskTextures =
	[
		Texture2D.blackTexture,
		textureTwo,
		textureThree,
		textureFour,
		textureFive,
		textureSix,
		textureSeven,
		textureEight,
		textureNine,
		textureTen,
		textureEleven,
		textureTwelve
	];

	public static void DrawStripedRect(Rect rect, Vector2 offset, params IEnumerable<Color> colorEnumerable)
	{
		Color[] colorArray = colorEnumerable as Color[] ?? colorEnumerable.ToArray();
		int i = colorArray.Length;
		if (i == 1)
		{
			Widgets.DrawRectFast(rect, colorArray[0]);
			return;
		}
		else if (i > 12)
		{
			i = 8;
		}

		Color[] colorArray2 = new Color[12];
		for (int j = 0; j < 12; j++)
		{
			colorArray2[j] = j < colorArray.Length ? colorArray[j] : Color.black;
		}

		Texture2D maskTexture = maskTextures[i - 1];
		stripedMaterial.SetColorArray(colors, colorArray2);

		stripedMaterial.SetTexture(ShaderPropertyIDs.MaskTex, maskTexture);
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}

		Vector2 size = new(rect.width / maskTexture.width, rect.height / maskTexture.height);

		Graphics.DrawTexture(rect, Texture2D.whiteTexture,
			new Rect(offset.x / maskTexture.width % 1, offset.y / maskTexture.height % 1, size.x, size.y), 0, 0, 0, 0,
			neutralColor,
			stripedMaterial);
	}
}