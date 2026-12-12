using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls the initial position of the tooltip regarding its target element (or the browser viewport).
	/// It may be recalculated dynamically depending on the position of the target element and the size of the tooltip.
	/// </summary>
	// Token: 0x02001339 RID: 4921
	public enum ToolTipPosition
	{
		/// <summary>
		/// The tooltip is positioned above and on the left from the target element.
		/// </summary>
		/// <value>The numeric value is 11</value>
		// Token: 0x040036C4 RID: 14020
		TopLeft = 11,
		/// <summary>
		/// The tooltip is positioned above and in the horizontal middle of the target element.
		/// </summary>
		/// <value>The numeric value is 12</value>
		// Token: 0x040036C5 RID: 14021
		TopCenter,
		/// <summary>
		/// The tooltip is above and on the right from the target element.
		/// </summary>
		/// <value>The numeric value is 13</value>
		// Token: 0x040036C6 RID: 14022
		TopRight,
		/// <summary>
		/// The tooltip is on the left of the target pointing to its vertical middle.
		/// </summary>
		/// <value>The numeric value is 21</value>
		// Token: 0x040036C7 RID: 14023
		MiddleLeft = 21,
		/// <summary>
		/// The tooltip is centered above the target.
		/// </summary>
		/// <value>The numeric value is 22</value>
		// Token: 0x040036C8 RID: 14024
		Center,
		/// <summary>
		/// The tooltip is on the right of the target pointing to its vertical middle.
		/// </summary>
		/// <value>The numeric value is 23</value>
		// Token: 0x040036C9 RID: 14025
		MiddleRight,
		/// <summary>
		/// The tooltip is below and on the left of the target element.
		/// </summary>
		/// <value>The numeric value is 31</value>
		// Token: 0x040036CA RID: 14026
		BottomLeft = 31,
		/// <summary>
		/// The tooltip is below and in the horizontal middle of the target element.
		/// </summary>
		/// <value>The numeric value is 32</value>
		// Token: 0x040036CB RID: 14027
		BottomCenter,
		/// <summary>
		/// The tooltip is below and on the right of the target element.
		/// </summary>
		/// <value>The numeric value is 33</value>
		// Token: 0x040036CC RID: 14028
		BottomRight
	}
}
