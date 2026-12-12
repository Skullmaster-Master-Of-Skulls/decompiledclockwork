using System;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// Specifies which sibling values should be grouped.
	/// </summary>
	// Token: 0x02000C75 RID: 3189
	internal enum RunningTotalSubGroupVariation
	{
		/// <summary>
		/// Totals that have equal names for them and their parent groups are considered siblings.
		/// </summary>
		// Token: 0x040020CC RID: 8396
		ParentAndSelfNames,
		/// <summary>
		/// Totals that have equal names and are generated for the same <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupDescriptionBase" /> are considered siblings.
		/// </summary>
		// Token: 0x040020CD RID: 8397
		GroupDescriptionAndName
	}
}
