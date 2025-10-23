using UnityEngine;
using Verse;

namespace ConfigurableScheduleComp;

public static class WidgetRowExtensions
{
	public static Rect GetRect(this WidgetRow row, float width, float height = 24f)
	{
		row.IncrementYIfWillExceedMaxWidth(width);
		Rect rect = new(row.LeftX(width), row.FinalY, width, height);
		row.IncrementPosition(width + row.CellGap);
		return rect;
	}

	public static Rect ButtonRectFixedHeight(this WidgetRow row, string label, float? fixedWidth = null,
		float height = 24f)
	{
		Rect rect = row.ButtonRect(label, fixedWidth);
		rect.height = height;
		return rect;
	}
}