using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum is used to list the valid scrolling types provided in the TileList.
	/// </summary>
	// Token: 0x02000909 RID: 2313
	public enum TileListScrollingMode
	{
		/// <summary>
		/// Scrolling mode is automatically set to Native or Accelerated depending on the device touch capabilities.
		/// </summary>
		// Token: 0x04001559 RID: 5465
		Auto = 1,
		/// <summary>
		/// No scrollbar is displayed.
		/// </summary>
		// Token: 0x0400155A RID: 5466
		None,
		/// <summary>
		/// The displayed scrollbar is the one provided by the browser.
		/// </summary>
		// Token: 0x0400155B RID: 5467
		Native = 4,
		/// <summary>
		/// The displayed scrollbar is custom styled and accelerated. Best suitable for touch devices.
		/// </summary>
		// Token: 0x0400155C RID: 5468
		Accelerated = 8
	}
}
