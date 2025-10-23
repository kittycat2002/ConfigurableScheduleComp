using HarmonyLib;
using RimWorld;
using Verse;

namespace ConfigurableScheduleComp.HarmonyPatches;

[HarmonyPatch(typeof(FlickUtility), nameof(FlickUtility.WantsToBeOn))]
file static class FlickUtility_WantsToBeOn_Patch
{
	private static bool Postfix(bool value, Thing t)
	{
		if (!value) return false;
		if (!t.TryGetComp(out CompConfigurableSchedule comp)) return true;
		return !comp.DoAllowed || comp.Allowed;

	}
}