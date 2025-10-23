using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using RimWorld;
using Verse;

namespace ConfigurableScheduleComp;

[PublicAPI]
public class CompConfigurableSchedule : ThingComp
{
	public CompProperties_ConfigurableSchedule Props => (CompProperties_ConfigurableSchedule)props;

	public bool DoAllowed { get; private set; }
	public bool Allowed { get; private set; } = true;

	public HashSet<ConfigurableScheduleStateDef> State
	{
		get;
		internal set
		{
			if (field.SetEquals(value))
			{
				return;
			}

			foreach (ConfigurableScheduleStateDef element in field)
			{
				if (element.signalEnd is null || value.Contains(element)) continue;
				parent.BroadcastCompSignal(element.signalEnd);
			}

			foreach (ConfigurableScheduleStateDef element in value)
			{
				if (element.signalEnd is null || field.Contains(element)) continue;
				parent.BroadcastCompSignal(element.signalStart);
			}

			if (DoAllowed)
			{
				Allowed = value.Contains(ConfigurableScheduleStateDefOf.Scheduled);
			}

			field = value.ToHashSet();
			parent.BroadcastCompSignal("scheduleChanged");
		}
	} = [];

	public override void PostSpawnSetup(bool respawningAfterLoad)
	{
		base.PostSpawnSetup(respawningAfterLoad);
		DoAllowed = Props.groupForState.ContainsKey(ConfigurableScheduleStateDefOf.Scheduled);
		RecalculateAllowed();
		if (DoAllowed)
		{
			Allowed = State.Contains(ConfigurableScheduleStateDefOf.Scheduled);
		}
	}

	public override void CompTickInterval(int delta)
	{
		if (!parent.IsHashIntervalTick(250, delta)) return;
		RecalculateAllowed();
	}

	public override void CompTickRare()
	{
		RecalculateAllowed();
	}

	public override void CompTickLong()
	{
		RecalculateAllowed();
	}

	public void RecalculateAllowed()
	{
		int num = (int)(GenLocalDate.DayPercent(parent) * 24);
		if (num > 23) num = 23;
		Log.Message(num);
		State = scheduledTimes[num];
	}

	public override string? CompInspectStringExtra()
	{
		return null;
	}

	public HashSet<ConfigurableScheduleStateDef>[] scheduledTimes = new HashSet<ConfigurableScheduleStateDef>[24];

	public override void Initialize(CompProperties compProps)
	{
		base.Initialize(compProps);
		for (int i = 0; i < Props.finalizedDefaultTimes.Length; i++)
		{
			scheduledTimes[i] = Props.finalizedDefaultTimes[i].ToHashSet();
		}
	}

	private List<List<ConfigurableScheduleStateDef>> scheduled = new(24);

	public override void PostExposeData()
	{
		base.PostExposeData();
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			foreach (HashSet<ConfigurableScheduleStateDef> hour in scheduledTimes)
			{
				scheduled.Add(hour.ToList());
			}
		}

		Scribe_Collections.Look(ref scheduled, "scheduledTimes", LookMode.Def);
		if (Scribe.mode != LoadSaveMode.PostLoadInit) return;
		if (scheduled is null)
		{
			for (int i = 0; i < Props.finalizedDefaultTimes.Length; i++)
			{
				scheduledTimes[i] = Props.finalizedDefaultTimes[i].ToHashSet();
			}
		}
		else
		{
			for (int i = 0; i < scheduled.Count; i++)
			{
				scheduledTimes[i] = scheduled[i].ToHashSet();
			}

			scheduled.Clear();
		}
	}

	private ConfigurableScheduleGizmo? gizmo;

	public override IEnumerable<Gizmo> CompGetGizmosExtra()
	{
		if (!parent.Faction.IsPlayerSafe()) yield break;
		yield return gizmo ??= new ConfigurableScheduleGizmo(this);
	}
}