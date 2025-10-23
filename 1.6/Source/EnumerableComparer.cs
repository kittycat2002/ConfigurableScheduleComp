using System.Collections.Generic;
using System.Linq;

namespace ConfigurableScheduleComp;

public class EnumerableComparer<T>(IEqualityComparer<T>? comparer = null) : IEqualityComparer<IEnumerable<T>>
{
	public bool Equals(IEnumerable<T>? x, IEnumerable<T>? y)
	{
		if (ReferenceEquals(x, y)) return true;
		if (x is null) return false;
		if (y is null) return false;
		return comparer is null ? x.SequenceEqual(y) : x.SequenceEqual(y, comparer);
	}

	public int GetHashCode(IEnumerable<T> obj)
	{
		return obj.GetHashCode();
	}
}