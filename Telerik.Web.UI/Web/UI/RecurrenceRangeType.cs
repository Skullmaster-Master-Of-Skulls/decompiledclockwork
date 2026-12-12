using System;

namespace Telerik.Web.UI
{
	/// <summary>Specifies the frequency of a recurrence.</summary>
	// Token: 0x02000804 RID: 2052
	public enum RecurrenceRangeType
	{
		/// <summary>Indicates recurrence with no end.</summary>
		// Token: 0x040012F7 RID: 4855
		Indefinitely,
		/// <summary>Indicates recurrence with specific number of occurrences.</summary>
		// Token: 0x040012F8 RID: 4856
		GivenOccurrences,
		/// <summary>Indicates recurrence with end date.</summary>
		// Token: 0x040012F9 RID: 4857
		UntilGivenDate
	}
}
