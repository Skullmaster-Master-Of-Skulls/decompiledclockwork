using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Force RadGrid to extract values from EditableColumns that are ReadOnly.
	/// See also the <see cref="M:Telerik.Web.UI.GridTableView.ExtractValuesFromItem(System.Collections.IDictionary,Telerik.Web.UI.GridEditableItem)" /> method.
	/// </summary>
	// Token: 0x020010B7 RID: 4279
	public enum GridForceExtractValues
	{
		/// <summary>
		/// No values would be extracted from ReadOnly column
		/// </summary>
		// Token: 0x04002E12 RID: 11794
		None,
		/// <summary>
		/// Values will be extracted only when an item is NOT in edit mode
		/// </summary>        
		// Token: 0x04002E13 RID: 11795
		InBrowseMode,
		/// <summary>
		/// Values will be extracted only when an item is in edit mode
		/// </summary>
		// Token: 0x04002E14 RID: 11796
		InEditMode,
		/// <summary>
		/// Values will be extracted in all cases.
		/// </summary>
		// Token: 0x04002E15 RID: 11797
		Always
	}
}
