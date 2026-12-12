using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumerates the different resize modes the control supports
	/// </summary>
	// Token: 0x020016B3 RID: 5811
	public enum BinaryImageResizeMode
	{
		/// <summary>
		/// The original image will not be resized
		/// </summary>
		// Token: 0x040040E2 RID: 16610
		None,
		/// <summary>
		/// The image will be resized to fit to the specified control Width and Height, preserving the image's width/height ratio.
		/// </summary>
		// Token: 0x040040E3 RID: 16611
		Fit,
		/// <summary>
		/// The image will be cropped and centered if larger than the specified control Width and Height
		/// </summary>
		// Token: 0x040040E4 RID: 16612
		Crop,
		/// <summary>
		/// The image will be stretched or shrunk to exactly fit the specified control Width and Height
		/// </summary>
		// Token: 0x040040E5 RID: 16613
		Fill
	}
}
