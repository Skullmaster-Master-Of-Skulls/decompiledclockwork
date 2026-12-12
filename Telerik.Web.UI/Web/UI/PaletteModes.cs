using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the visible modes of the RadColorPicker's palette.
	/// </summary>
	// Token: 0x0200180C RID: 6156
	[Flags]
	[Serializable]
	public enum PaletteModes
	{
		/// <summary>
		/// A palete with a set of predefined colors.
		/// </summary>
		/// <value>1</value>
		// Token: 0x04004525 RID: 17701
		WebPalette = 1,
		/// <summary>
		/// RGB RadSliders which define a point in the RGB color space.
		/// </summary>
		/// <value>2</value>
		// Token: 0x04004526 RID: 17702
		RGBSliders = 2,
		/// <summary>
		/// HSB (hue, saturation, lightness) representation of points in an RGB color space.
		/// </summary>
		/// <value>4</value>
		// Token: 0x04004527 RID: 17703
		HSB = 4,
		/// <summary>
		/// HSV (hue, saturation, brightness) representation of points in an RGB color space.
		/// </summary>
		/// <value>8</value>
		// Token: 0x04004528 RID: 17704
		HSV = 8,
		/// <summary>
		/// Default object behavior: all together.
		/// </summary>
		/// <value>(WebPalette | RGBSliders | HSB | HSV)</value>
		// Token: 0x04004529 RID: 17705
		All = 15
	}
}
