using System;

namespace Spire.Xls
{
	/// <summary>
	/// Flags for expand/collapse settings.
	/// </summary>
	// Token: 0x020000F0 RID: 240
	[Flags]
	public enum ExpandCollapseFlags
	{
		/// <summary>
		/// Default options.
		/// </summary>
		// Token: 0x04000979 RID: 2425
		Default = 0,
		/// <summary>
		/// Indicates whether subgroups must be included into operation.
		/// </summary>
		// Token: 0x0400097A RID: 2426
		IncludeSubgroups = 1,
		/// <summary>
		/// Indicates whether we have to expand parent group when expanding child (to make it visible).
		/// </summary>
		// Token: 0x0400097B RID: 2427
		ExpandParent = 2
	}
}
