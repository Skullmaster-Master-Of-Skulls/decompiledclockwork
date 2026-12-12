using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Force RadTreeList to extract values from editable columns that are ReadOnly.
	/// See also the RadTreeList.ExtractValuesFromItem method.
	/// </summary>
	// Token: 0x02001204 RID: 4612
	public enum TreeListForceExtractValues
	{
		/// <summary>
		/// No values would be extracted from a ReadOnly column
		/// </summary>
		// Token: 0x04003218 RID: 12824
		None,
		/// <summary>
		/// Values will be extracted only when an item is NOT in edit mode
		/// </summary>
		// Token: 0x04003219 RID: 12825
		InBrowseMode,
		/// <summary>
		/// Values will be extracted only when an item is in edit mode
		/// </summary>
		// Token: 0x0400321A RID: 12826
		InEditMode,
		/// <summary>
		/// Values will be extracted in all cases.
		/// </summary>
		// Token: 0x0400321B RID: 12827
		Always
	}
}
