using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// RadImageGallery DisplayArea mode
	/// See the <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/imagegallery/functionality/modes">Modes</a> topic for more information.
	/// </summary>
	// Token: 0x02000528 RID: 1320
	public enum ImageGalleryDisplayAreaMode
	{
		/// <summary>
		/// This is the default mode when the ThumbnailsArea and the ImageArea are simultaneously visible. The image below presents all areas and sections in this mode.
		/// </summary>
		// Token: 0x04000C6E RID: 3182
		Image = 1,
		/// <summary>
		/// The area initially shows only thumbnail images and upon click it hides the thumbnails and shows the ImageArea with close button on the top right in order to give the possibility to go back to the ThumbnailsArea.
		/// </summary>
		// Token: 0x04000C6F RID: 3183
		Thumbnails,
		/// <summary>
		/// The area initially shows only thumbnail images and on click opens a LightBox control with the image.
		/// </summary>
		// Token: 0x04000C70 RID: 3184
		LightBox,
		/// <summary>
		/// The area initially shows only thumbnail images and on click opens a ToolTip control with the image.
		/// </summary>
		// Token: 0x04000C71 RID: 3185
		ToolTip
	}
}
