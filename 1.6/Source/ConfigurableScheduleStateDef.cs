using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using UnityEngine;
using Verse;

namespace ConfigurableScheduleComp;

[PublicAPI]
public class ConfigurableScheduleStateDef : Def
{
	[field: MaybeNull] public Texture2D ColorTexture => field ??= SolidColorMaterials.NewSolidColorTexture(color);

	[NoTranslate] public string? signalStart;
	[NoTranslate] public string? signalEnd;
	public Color color;
}