using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration to be used for FilterType property of RadGrid
	/// It determinates the filter type that to be rendered in the filter menu
	/// </summary>
	// Token: 0x020004C2 RID: 1218
	public enum GridFilterType
	{
		/// <summary>
		/// Use the classic filtering of RadGrid
		/// </summary>
		// Token: 0x04000B69 RID: 2921
		Classic,
		/// <summary>
		/// Use CheckList filtering, like the filter in Excel
		/// </summary>
		// Token: 0x04000B6A RID: 2922
		CheckList,
		/// <summary>
		/// Use both CheckList and Classic filtering at the same time
		/// </summary>
		// Token: 0x04000B6B RID: 2923
		Combined,
		/// <summary>
		/// Show Header context filter menu and hide the filter item
		/// </summary>
		// Token: 0x04000B6C RID: 2924
		HeaderContext
	}
}
