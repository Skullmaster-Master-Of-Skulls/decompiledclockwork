using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Specifies the visibility and position of scrollbars in a <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control.
	/// </summary>
	// Token: 0x02001ACD RID: 6861
	public enum MultiPageScrollBars
	{
		/// <summary>
		/// No scroll bars are displayed. Overflowing content will be visible.
		/// </summary>
		// Token: 0x04004A46 RID: 19014
		None,
		/// <summary>
		/// 	Displays only a horizontal scroll bar. The scroll bar is always visible.
		/// </summary>
		// Token: 0x04004A47 RID: 19015
		Horizontal,
		/// <summary>
		/// 	Displays only a vertical scroll bar. The scroll bar is always visible.
		/// </summary>
		// Token: 0x04004A48 RID: 19016
		Vertical,
		/// <summary>
		/// 	Displays both a horizontal and a vertical scroll bar. The scroll bars are always visible.
		/// </summary>
		// Token: 0x04004A49 RID: 19017
		Both,
		/// <summary>
		/// 	Displays, horizontal, vertical, or both scroll bars as necessary (the content overflows the RadMultiPage boundaries). 
		/// 	Otherwise, no scroll bars are shown.
		/// </summary>
		// Token: 0x04004A4A RID: 19018
		Auto,
		/// <summary>
		/// 	No scroll bars are displayed. Overflowing content is clippet at RadMultiPage boundaries.
		/// </summary>
		// Token: 0x04004A4B RID: 19019
		Hidden
	}
}
