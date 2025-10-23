using HarmonyLib;
using Verse;

namespace ConfigurableScheduleComp;

public class ConfigurableScheduleCompMod : Mod
{
	public ConfigurableScheduleCompMod(ModContentPack content) : base(content)
	{
		Harmony harmony = new("XYZ.NekoGaming.RimWorld.ConfigurableScheduleComp");
		harmony.PatchAll();
	}
}