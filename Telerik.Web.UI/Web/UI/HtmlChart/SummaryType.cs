using System;

namespace Telerik.Web.UI.HtmlChart
{
	/// <summary>
	/// The enumerator that defines the summary type of WaterfallSeriesItem
	/// </summary>
	// Token: 0x020003B6 RID: 950
	public enum SummaryType
	{
		/// <summary>
		/// Displays the default item.
		/// </summary>
		// Token: 0x04000943 RID: 2371
		Default,
		/// <summary>
		/// Displays the sum of all items since the last "runningTotal" point.
		/// </summary>
		// Token: 0x04000944 RID: 2372
		RunningTotal,
		/// <summary>
		/// Displays the sum of all previous items.
		/// </summary>
		// Token: 0x04000945 RID: 2373
		Total
	}
}
