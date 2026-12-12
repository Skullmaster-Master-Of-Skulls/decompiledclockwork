using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration determining the way the popup will be displayed if it can not be 
	/// accommodated inside the visible viewport.
	/// </summary>
	// Token: 0x0200036C RID: 876
	public enum GridPopupPostion
	{
		/// <summary>
		/// Will position the popup in the center of the screen
		/// </summary>
		// Token: 0x04000773 RID: 1907
		Center,
		/// <summary>
		/// Will position the popup in the bottom right corner of the screen
		/// </summary>
		// Token: 0x04000774 RID: 1908
		BottomRight,
		/// <summary>
		/// Will position the popup in the bottom left corner of the screen
		/// </summary>
		// Token: 0x04000775 RID: 1909
		BottomLeft,
		/// <summary>
		/// Will position the popup in the upper right corner of the screen
		/// </summary>
		// Token: 0x04000776 RID: 1910
		UpperRight,
		/// <summary>
		/// Will position the popup in the bottom left corner of the screen
		/// </summary>
		// Token: 0x04000777 RID: 1911
		UpperLeft
	}
}
