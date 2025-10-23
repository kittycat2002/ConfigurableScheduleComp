using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ConfigurableScheduleComp;

[StaticConstructorOnStartup]
public class ConfigurableScheduleGizmo(CompConfigurableSchedule comp) : Gizmo
{
	private ConfigurableScheduleStateDef selectedState = ConfigurableScheduleStateDefOf.None;

	private static HashSet<ConfigurableScheduleStateDef>[]? copiedData;

	private bool CanPaste()
	{
		if (copiedData is null) return false;
		bool allEmpty = true;
		foreach (HashSet<ConfigurableScheduleStateDef> hour in copiedData)
		{
			if (hour.Count == 0) continue;
			allEmpty = false;
			if (hour.Intersect(comp.Props.groupForState.Keys).Any()) return true;
		}

		return allEmpty;
	}

	public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
	{
		if (groupedGizmos is not null)
		{
			List<Gizmo> group = FindMatchingGroup(this);
			groupedGizmos.RemoveWhere(gizmo => !group.Contains(gizmo));
		}

		Rect gizmoRect = new(topLeft.x, topLeft.y, GetWidth(maxWidth), 75f);
		Widgets.DrawWindowBackground(gizmoRect);
		Rect leftRect = gizmoRect.ContractedBy(6f);
		leftRect = leftRect.LeftPartPixels(leftRect.width - 33f);
		DrawStateButtons(leftRect.TopPartPixels(24f));
		DrawTimeTable(leftRect.BottomPartPixels(39f));
		Rect rightRect = gizmoRect.ContractedBy(4f);
		rightRect = rightRect.RightPartPixels(32f);
		Rect copyRect = rightRect.TopPartPixels(32f);
		Widgets.DrawBox(copyRect, lineTexture: borderTexture);
		if (Widgets.ButtonImage(copyRect, copyTexture))
		{
			copiedData = comp.scheduledTimes.Select(hour => hour.ToHashSet()).ToArray();
		}

		Rect pasteRect = rightRect.BottomPartPixels(32f);
		Widgets.DrawBox(pasteRect, lineTexture: borderTexture);
		bool canPaste = CanPaste();
		if (canPaste)
		{
			if (Widgets.ButtonImage(pasteRect, pasteTexture))
			{
				for (int i = 0; i < copiedData!.Length; i++)
				{
					HashSet<ConfigurableScheduleStateDef> hour = copiedData[i];
					comp.scheduledTimes[i] =
						hour.Where(state => comp.Props.groupForState.ContainsKey(state)).ToHashSet();
				}
			}
		}
		else
		{
			using (new TextBlock(Color.gray))
			{
				GUI.DrawTexture(pasteRect, pasteTexture);
			}
		}

		return new GizmoResult(GizmoState.Clear);
	}

	private void DrawStateButtons(Rect rect)
	{
		WidgetRow row = new(rect.x, rect.y, UIDirection.RightThenDown, gap: 2f);
		DrawStateButton(row.ButtonRectFixedHeight(comp.Props.LabelCapFor(ConfigurableScheduleStateDefOf.None)),
			ConfigurableScheduleStateDefOf.None);
		bool skipLine = comp.Props.finalizedGroups.Count == 1;
		foreach (List<ConfigurableScheduleStateDef> group in comp.Props.finalizedGroups)
		{
			if (!skipLine)
			{
				Rect lineRect = row.GetRect(1f);
				using (new TextBlock(borderColor))
				{
					Widgets.DrawLineVertical(lineRect.x, lineRect.y, lineRect.height);
				}
			}

			skipLine = false;

			foreach (ConfigurableScheduleStateDef state in group)
			{
				DrawStateButton(row.ButtonRectFixedHeight(comp.Props.LabelCapFor(state)), state);
			}
		}
	}

	private void DrawStateButton(Rect rect, ConfigurableScheduleStateDef state)
	{
		rect = rect.ContractedBy(2f);
		Widgets.DrawRectFast(rect, state.color);
		if (Widgets.ButtonInvisible(rect))
		{
			selectedState = state;
			if (groupedGizmos is not null)
			{
				foreach (ConfigurableScheduleGizmo gizmo in groupedGizmos)
				{
					gizmo.selectedState = state;
				}
			}

			SoundDefOf.Tick_High.PlayOneShotOnCamera();
		}

		if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}

		using (new TextBlock(TextAnchor.MiddleCenter))
		{
			Widgets.Label(rect, comp.Props.LabelCapFor(state));
		}

		if (selectedState == state)
		{
			Widgets.DrawBox(rect, 2);
		}
	}

	private void DrawTimeTable(Rect rect)
	{
		float cellWidth = rect.width / 24f;
		float headerHeight = Prefs.DisableTinyText ? 19f : 15f;
		Rect headerRect = rect.TopPartPixels(headerHeight);
		using (new TextBlock(GameFont.Tiny, TextAnchor.LowerCenter))
		{
			for (int i = 0; i < 24; i++)
			{
				Widgets.Label(
					new Rect(headerRect.x + i * cellWidth + 1f, headerRect.y, cellWidth, headerRect.height + 3f),
					i.ToString());
			}
		}

		Widgets.DrawLineHorizontal(rect.x, rect.y + headerHeight, rect.width, borderColor);

		Rect timeTableRect = rect.BottomPartPixels(rect.height - headerHeight);
		for (int i = 0; i < 24; i++)
		{
			DrawTimeBlock(new Rect(timeTableRect.x + i * cellWidth, timeTableRect.y, cellWidth, timeTableRect.height),
				i);
		}
	}

	private void DrawTimeBlock(Rect rect, int hour)
	{
		rect = rect.ContractedBy(1f);
		HashSet<ConfigurableScheduleStateDef> stateSet = comp.scheduledTimes[hour];
		if (stateSet.Count == 0)
		{
			Widgets.DrawRectFast(rect, ConfigurableScheduleStateDefOf.None.color);
		}
		else
		{
			StripeShader.DrawStripedRect(rect, new Vector2(rect.x, 0f),
				stateSet.OrderBy(state => comp.Props.stateOrder[state]).Select(state => state.color));
		}

		bool mouseLeft = Input.GetMouseButton(0);
		bool mouseRight = Input.GetMouseButton(1);
		bool eitherMouseButton = mouseLeft || mouseRight;
		if (!eitherMouseButton)
		{
			MouseoverSounds.DoRegion(rect);
		}

		if (!Mouse.IsOver(rect)) return;
		Widgets.DrawBox(rect, 2);
		bool feedback = false;
		if (mouseLeft)
		{
			feedback = AddState(selectedState, hour);
			if (groupedGizmos is not null)
			{
				foreach (ConfigurableScheduleGizmo gizmo in groupedGizmos)
				{
					feedback = feedback || gizmo.AddState(selectedState, hour);
				}
			}
		}
		else if (mouseRight && selectedState != ConfigurableScheduleStateDefOf.None)
		{
			feedback = RemoveState(selectedState, hour);
			if (groupedGizmos is not null)
			{
				foreach (ConfigurableScheduleGizmo gizmo in groupedGizmos)
				{
					feedback = feedback || gizmo.RemoveState(selectedState, hour);
				}
			}
		}

		if (feedback)
		{
			SoundDefOf.Designate_DragStandard_Changed_NoCam.PlayOneShotOnCamera();
		}
	}

	private bool AddState(ConfigurableScheduleStateDef state, int hour)
	{
		HashSet<ConfigurableScheduleStateDef> stateSet = comp.scheduledTimes[hour];
		if (state == ConfigurableScheduleStateDefOf.None)
		{
			if (stateSet.Count <= 0) return false;
			stateSet.Clear();
		}
		else
		{
			if (stateSet.Contains(state)) return false;
			int group = comp.Props.groupForState[state];
			// ReSharper disable once ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
			foreach (ConfigurableScheduleStateDef state2 in stateSet)
			{
				if (comp.Props.groupForState[state2] != group) continue;
				stateSet.Remove(state2);
				break;
			}

			stateSet.Add(state);
		}

		comp.RecalculateAllowed();
		return true;
	}

	private bool RemoveState(ConfigurableScheduleStateDef state, int hour)
	{
		HashSet<ConfigurableScheduleStateDef> stateSet = comp.scheduledTimes[hour];
		if (!stateSet.Contains(state)) return false;
		stateSet.Remove(state);

		comp.RecalculateAllowed();
		return true;
	}

	private static readonly Color borderColor = new(1f, 1f, 1f, 0.2f);

	private float? cachedButtonWidth;
	public readonly CompConfigurableSchedule comp = comp;

	private float CachedButtonWidth
	{
		get
		{
			if (cachedButtonWidth.HasValue)
			{
				return cachedButtonWidth.Value;
			}

			float width = Text.CalcSize(comp.Props.LabelCapFor(ConfigurableScheduleStateDefOf.None)).x + 20f;
			bool skipLine = comp.Props.finalizedGroups.Count == 1;
			foreach (List<ConfigurableScheduleStateDef> group in comp.Props.finalizedGroups)
			{
				if (!skipLine)
				{
					width += 3f;
				}

				skipLine = false;

				foreach (ConfigurableScheduleStateDef state in group)
				{
					width += Text.CalcSize(comp.Props.LabelCapFor(state)).x + 22f;
				}
			}

			cachedButtonWidth = width;
			return width;
		}
	}

	private static readonly IEqualityComparer<List<ConfigurableScheduleStateDef>> comparer =
		new EnumerableComparer<ConfigurableScheduleStateDef>();

	public override bool GroupsWith(Gizmo other)
	{
		return other is ConfigurableScheduleGizmo otherConfigurable &&
		       comp.Props.finalizedGroups.SequenceEqual(otherConfigurable.comp.Props.finalizedGroups, comparer);
	}

	public List<ConfigurableScheduleGizmo>? groupedGizmos;

	// ReSharper disable once InconsistentNaming
	private static readonly Func<Gizmo, List<Gizmo>> FindMatchingGroup = (Func<Gizmo, List<Gizmo>>)AccessTools
		.FirstMethod(typeof(GizmoGridDrawer), method => method.Name.Contains("FindMatchingGroup"))
		.CreateDelegate(typeof(Func<Gizmo, List<Gizmo>>));

	public override void MergeWith(Gizmo other)
	{
		if (other is not ConfigurableScheduleGizmo otherConfigurable)
		{
			Log.ErrorOnce("Tried to merge ConfigurableScheduleGizmo with unexpected type", 1498682417);
			return;
		}

		groupedGizmos ??= [];
		groupedGizmos.Add(otherConfigurable);
		if (otherConfigurable.groupedGizmos is null) return;
		groupedGizmos.AddRange(otherConfigurable.groupedGizmos);
		otherConfigurable.groupedGizmos = null;
	}

	public override float GetWidth(float maxWidth)
	{
		float min = 405f;
		if (Prefs.DisableTinyText)
		{
			min += 96f;
		}

		return Mathf.Clamp(Mathf.Ceil(CachedButtonWidth / 24f) * 24f + 45, min, maxWidth);
	}

	private static readonly Texture2D copyTexture = ContentFinder<Texture2D>.Get("UI/Commands/CopySettings");
	private static readonly Texture2D pasteTexture = ContentFinder<Texture2D>.Get("UI/Commands/PasteSettings");
	private static readonly Texture2D borderTexture = SolidColorMaterials.NewSolidColorTexture(borderColor);
}