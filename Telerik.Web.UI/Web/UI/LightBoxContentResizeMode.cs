using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines the way the image resizing works in full screen (maximized) mode
	/// </summary>
	// Token: 0x02000569 RID: 1385
	public enum LightBoxContentResizeMode
	{
		/// <summary>
		/// Fits the image/iframe content to the available space but keeping the proportions at the same time
		/// </summary>
		// Token: 0x04000D7D RID: 3453
		Fit,
		/// <summary>
		/// Stretches the image/iframe to fill the available space
		/// </summary>
		// Token: 0x04000D7E RID: 3454
		Fill,
		/// <summary>
		/// If autoresize is enabled, RadLightBox will not resize the image if it is smaller than the available space yet it will make it fit proportionally if it is larger
		/// </summary>
		// Token: 0x04000D7F RID: 3455
		None
	}
}
