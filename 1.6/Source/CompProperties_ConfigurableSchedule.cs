using System.Collections.Generic;
using System.Linq;
using System.Xml;
using JetBrains.Annotations;
using Verse;

namespace ConfigurableScheduleComp;

[PublicAPI]
public class CompProperties_ConfigurableSchedule : CompProperties
{
	public CompProperties_ConfigurableSchedule()
	{
		compClass = typeof(CompConfigurableSchedule);
	}

	public override IEnumerable<string> ConfigErrors(ThingDef parentDef)
	{
		foreach (string text in base.ConfigErrors(parentDef))
		{
			yield return text;
		}

		if (defaultTimes != null && defaultTimes.Count != 24)
		{
			yield return
				$"{parentDef.defName}'s Configurable Schedule default has {finalizedDefaultTimes.Length} time slices, should have 24.";
		}

		if (!groups.NullOrEmpty() && !states.NullOrEmpty())
		{
			yield return $"{parentDef.defName}'s Configurable Schedule has both groups and states defined.";
		}

		if (groups.NullOrEmpty() && states.NullOrEmpty())
		{
			yield return $"{parentDef.defName}'s Configurable Schedule doesn't have groups or states defined.";
		}
	}

	public override void ResolveReferences(ThingDef parentDef)
	{
		base.ResolveReferences(parentDef);
		if (!groups.NullOrEmpty())
		{
			finalizedGroups = groups!;
		}
		else if (!states.NullOrEmpty())
		{
			finalizedGroups = [states!];
		}
		else
		{
			finalizedGroups = [];
		}

		stateOrder[ConfigurableScheduleStateDefOf.None] = 0;
		int i = 0;
		foreach (List<ConfigurableScheduleStateDef> group in finalizedGroups)
		{
			foreach (ConfigurableScheduleStateDef state in group)
			{
				i++;
				stateOrder[state] = i;
			}
		}

		for (i = 0; i < finalizedGroups.Count; i++)
		{
			foreach (ConfigurableScheduleStateDef state in finalizedGroups[i])
			{
				groupForState[state] = i;
			}
		}

		if (defaultTimes is not null)
		{
			for (i = 0; i < defaultTimes.Count; i++)
			{
				finalizedDefaultTimes[i] = defaultTimes[i].ToHashSet();
			}
		}
		else
		{
			for (i = 0; i < 24; i++)
			{
				finalizedDefaultTimes[i] = [];
			}
		}

		if (overrideLabels is null) return;
		foreach (OverrideLabelEntry entry in overrideLabels)
		{
			overrideLabelsFinalized.Add(entry.key, entry.value);
		}
	}

	public string LabelFor(ConfigurableScheduleStateDef state)
	{
		return overrideLabelsFinalized.TryGetValue(state, out string label) ? label : state.label;
	}

	public TaggedString LabelCapFor(ConfigurableScheduleStateDef state)
	{
		if (labelCapCache.TryGetValue(state, out TaggedString label)) return label;
		label = LabelFor(state).CapitalizeFirst();
		labelCapCache[state] = label;
		return label;
	}

	private Dictionary<ConfigurableScheduleStateDef, TaggedString> labelCapCache = [];

	[Unsaved] public Dictionary<ConfigurableScheduleStateDef, string> overrideLabelsFinalized = [];

	public List<OverrideLabelEntry>? overrideLabels;

	[Unsaved] public Dictionary<ConfigurableScheduleStateDef, int> stateOrder = [];

	[Unsaved] public Dictionary<ConfigurableScheduleStateDef, int> groupForState = [];

	[Unsaved] public HashSet<ConfigurableScheduleStateDef>[] finalizedDefaultTimes =
		new HashSet<ConfigurableScheduleStateDef>[24];

	public List<List<ConfigurableScheduleStateDef>>? defaultTimes;

	[Unsaved] public List<List<ConfigurableScheduleStateDef>> finalizedGroups = null!;

	public List<List<ConfigurableScheduleStateDef>>? groups;

	public List<ConfigurableScheduleStateDef>? states;

	public class OverrideLabelEntry
	{
		[UsedImplicitly] internal ConfigurableScheduleStateDef key = null!;
		[MustTranslate] [UsedImplicitly] internal string value = null!;

		public void LoadDataFromXmlCustom(XmlNode xmlRoot)
		{
			XmlHelper.ParseElements(this, xmlRoot, "key", "value");
		}
	}
}