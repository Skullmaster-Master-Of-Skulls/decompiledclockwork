using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration determining how the ThumbnailsArea will look and function.
	/// See the <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/imagegallery/functionality/modes">Modes</a> topic for more information.
	/// </summary>
	// Token: 0x0200052D RID: 1325
	public enum ImageGalleryThumbnailsAreaMode
	{
		/// <summary>
		/// This is the default ThumbnailsArea Mode which is also presented in the image above.
		/// </summary>
		// Token: 0x04000C9C RID: 3228
		Thumbnails = 1,
		/// <summary>
		/// Available only for DisplayArea Mode set to Image. In this case the Thumbnails are presented as dots which could be selected to open the image.
		/// </summary>
		// Token: 0x04000C9D RID: 3229
		ImageSlider,
		/// <summary>
		/// Available only for DisplayArea Mode set to Image. In this case the Thumbnails are presented as dots which could be previewed on hover.
		/// </summary>
		// Token: 0x04000C9E RID: 3230
		ImageSliderPreview
	}
}
