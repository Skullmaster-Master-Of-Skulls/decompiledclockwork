using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	Specifies the way tabs can be oriented
	/// </summary>
	// Token: 0x02001AD5 RID: 6869
	public enum TabStripOrientation
	{
		/// <summary>
		/// 	RadTabStrip is above the content (e.g. RadMultiPage). 
		/// 	Child tabs (if any) are shown below parent tabs.
		/// </summary>
		// Token: 0x04004A56 RID: 19030
		HorizontalTop,
		/// <summary>
		/// 	RadTabStrip is below the content (e.g. RadMultiPage). 
		/// 	Child tabs (if any) are shown above parent tabs.
		/// </summary>
		// Token: 0x04004A57 RID: 19031
		HorizontalBottom,
		/// <summary>
		/// 	RadTabStrip is on the right side of the content (e.g. RadMultiPage). 
		/// 	Child tabs (if any) are shown on the left side of parent tabs.
		/// </summary>
		// Token: 0x04004A58 RID: 19032
		VerticalRight,
		/// <summary>
		/// 	RadTabStrip is on the left side of the content (e.g. RadMultiPage). 
		/// 	Child tabs (if any) are shown on the right side of parent tabs.
		/// </summary>
		// Token: 0x04004A59 RID: 19033
		VerticalLeft
	}
}
