using System;

namespace Telerik.Web.UI.HtmlChart
{
	// Token: 0x020003AD RID: 941
	public enum AxisLabelPosition
	{
		/// <summary>
		/// The labels are placed next to the current axis (the default behavior).
		/// </summary>
		// Token: 0x0400091A RID: 2330
		OnAxis,
		/// <summary>
		/// The labels are placed at the start of the crossing axis - 
		/// typically, at the left or bottom end of the chart unless the crossing axis was reversed.
		/// </summary>
		// Token: 0x0400091B RID: 2331
		Start,
		/// <summary>
		/// The labels are placed at the end of the crossing axis - 
		/// typically, at the top or right end of the chart unless the crossing axis was reversed.
		/// </summary>
		// Token: 0x0400091C RID: 2332
		End
	}
}
