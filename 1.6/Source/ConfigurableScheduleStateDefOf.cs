using JetBrains.Annotations;
using RimWorld;

namespace ConfigurableScheduleComp;

[PublicAPI]
[DefOf]
public class ConfigurableScheduleStateDefOf
{
	public static ConfigurableScheduleStateDef None = null!;
	public static ConfigurableScheduleStateDef Scheduled = null!;

	static ConfigurableScheduleStateDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(ConfigurableScheduleStateDefOf));
	}
}