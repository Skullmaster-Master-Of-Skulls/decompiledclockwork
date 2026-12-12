using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumerates the crop positions that <see cref="T:Telerik.Web.UI.RadBinaryImage" /> can apply when cropping the binary image. 
	/// </summary>
	// Token: 0x020016B4 RID: 5812
	public enum BinaryImageCropPosition
	{
		/// <summary>
		/// The original image will be cropped from top when its height is greater than its width.
		/// </summary>
		// Token: 0x040040E7 RID: 16615
		Top,
		/// <summary>
		/// The original image will be cropped from all sides
		/// </summary>
		// Token: 0x040040E8 RID: 16616
		Center,
		/// <summary>
		/// The original image will be cropped from bottom when its height is greater than its width
		/// </summary>
		// Token: 0x040040E9 RID: 16617
		Bottom,
		/// <summary>
		/// The original image will be cropped from left when its width is greater than its height
		/// </summary>
		// Token: 0x040040EA RID: 16618
		Left,
		/// <summary>
		/// The original image will be cropped from right when its width is greater than its height
		/// </summary>
		// Token: 0x040040EB RID: 16619
		Right
	}
}
