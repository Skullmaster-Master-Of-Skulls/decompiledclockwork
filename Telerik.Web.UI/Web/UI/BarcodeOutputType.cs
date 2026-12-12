using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration of the supported Barcode rendering types
	/// </summary>
	// Token: 0x020009C3 RID: 2499
	public enum BarcodeOutputType
	{
		/// <summary>
		/// Render the Barcode as SVG or VML (for older browsers)
		/// </summary>
		// Token: 0x04001717 RID: 5911
		SVG_VML,
		/// <summary>
		/// Render the Barcode as PNG embedded into Data URI in img tag.
		/// </summary>
		// Token: 0x04001718 RID: 5912
		EmbeddedPNG
	}
}
