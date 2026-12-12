using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the possible values for the <strong>Sorting</strong> property of the RadTagCloud control.
	/// </summary>
	// Token: 0x020011F0 RID: 4592
	public enum TagCloudSorting
	{
		/// <summary>
		/// The TagCloud items are left as they appear in the Items collection (DataSource).
		/// </summary>
		// Token: 0x040031E5 RID: 12773
		NotSorted,
		/// <summary>
		/// The TagCloud items are sorted alphabetically in ascending order.
		/// </summary>
		// Token: 0x040031E6 RID: 12774
		AlphabeticAsc,
		/// <summary>
		/// The TagCloud items are sorted alphabetically in descending order.
		/// </summary>
		// Token: 0x040031E7 RID: 12775
		AlphabeticDsc,
		/// <summary>
		/// The TagCloud items are sorted based on their Weight in ascending order.
		/// </summary>
		// Token: 0x040031E8 RID: 12776
		WeightedAsc,
		/// <summary>
		/// The TagCloud items are sorted based on their Weight in descending order.
		/// </summary>
		// Token: 0x040031E9 RID: 12777
		WeightedDsc
	}
}
