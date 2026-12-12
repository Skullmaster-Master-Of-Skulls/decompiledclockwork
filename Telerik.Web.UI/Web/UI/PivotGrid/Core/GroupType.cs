using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Possible IGroup types.
	/// </summary>
	// Token: 0x02000D38 RID: 3384
	public enum GroupType
	{
		/// <summary>
		/// The group has no children and usually an aggregate value is available for it.
		/// </summary>
		// Token: 0x04002299 RID: 8857
		BottomLevel,
		/// <summary>
		/// The group has aggregated values for all other groups.
		/// </summary>
		// Token: 0x0400229A RID: 8858
		GrandTotal,
		/// <summary>
		/// The group contains other groups. Aggregate values may or may not be available.
		/// </summary>
		// Token: 0x0400229B RID: 8859
		Subheading,
		/// <summary>
		/// The group contains no subgroups. The aggregate values for this groups parent could be retrieved using this group.
		/// </summary>
		// Token: 0x0400229C RID: 8860
		Subtotal
	}
}
