using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the blend mode for transparency.
	/// </summary>
	// Token: 0x02000F1C RID: 3868
	public enum PdfBlendMode
	{
		/// <summary>
		/// Selects the source color, ignoring the backdrop.
		/// </summary>
		// Token: 0x04005EA1 RID: 24225
		Normal,
		/// <summary>
		/// Multiplies the backdrop and source color values.
		/// The result color is always at least as dark as either
		/// of the two constituent colors. Multiplying
		/// any color with black produces black; multiplying
		/// with white leaves the original color unchanged.
		/// Painting successive overlapping objects with a color
		/// other than black or white produces progressively darker colors.
		/// </summary>
		// Token: 0x04005EA2 RID: 24226
		Multiply,
		/// <summary>
		/// Multiplies the complements of the backdrop and source
		/// color values, then complements the result. The result
		/// color is always at least as light as either of the two
		/// constituent colors. Screening any color with white
		/// produces white; screening with black leaves the original
		/// color unchanged. The effect is similar to projecting
		/// multiple photographic slides simultaneously onto a single screen.
		/// </summary>
		// Token: 0x04005EA3 RID: 24227
		Screen,
		/// <summary>
		/// Multiplies or screens the colors, depending on
		/// the backdrop color value. Source colors overlay
		/// the backdrop while preserving its highlights and
		/// shadows. The backdrop color is not replaced but
		/// is mixed with the source color to reflect the
		/// lightness or darkness of the backdrop.
		/// </summary>
		// Token: 0x04005EA4 RID: 24228
		Overlay,
		/// <summary>
		/// Selects the darker of the backdrop and source colors.
		/// The backdrop is replaced with the source where the source
		/// is darker; otherwise, it is left unchanged.
		/// </summary>
		// Token: 0x04005EA5 RID: 24229
		Darken,
		/// <summary>
		/// Selects the lighter of the backdrop and source colors.
		/// The backdrop is replaced with the source where the source
		/// is lighter; otherwise, it is left unchanged.
		/// </summary>
		// Token: 0x04005EA6 RID: 24230
		Lighten,
		/// <summary>
		/// Brightens the backdrop color to reflect the source color.
		/// Painting with black produces no changes.
		/// </summary>
		// Token: 0x04005EA7 RID: 24231
		ColorDodge,
		/// <summary>
		/// Darkens the backdrop color to reflect the source color.
		/// Painting with white produces no change.
		/// </summary>
		// Token: 0x04005EA8 RID: 24232
		ColorBurn,
		/// <summary>
		/// Multiplies or screens the colors, depending on the source color value.
		/// The effect is similar to shining a harsh spotlight on the backdrop.
		/// </summary>
		// Token: 0x04005EA9 RID: 24233
		HardLight,
		/// <summary>
		/// Darkens or lightens the colors, depending on the source color value.
		/// The effect is similar to shining a diffused spotlight on the backdrop.
		/// </summary>
		// Token: 0x04005EAA RID: 24234
		SoftLight,
		/// <summary>
		/// Subtracts the darker of the two constituent colors from the lighter color.
		/// Painting with white inverts the backdrop color; painting with black produces no change.
		/// </summary>
		// Token: 0x04005EAB RID: 24235
		Difference,
		/// <summary>
		/// Produces an effect similar to that of the Difference mode
		/// but lower in contrast. Painting with white inverts 
		/// the backdrop color; painting with black produces no change.
		/// </summary>
		// Token: 0x04005EAC RID: 24236
		Exclusion,
		/// <summary>
		/// Creates a color with the hue of the source color and 
		/// the saturation and luminosity of the backdrop color.
		/// </summary>
		// Token: 0x04005EAD RID: 24237
		Hue,
		/// <summary>
		/// Creates a color with the saturation of the source color
		/// and the hue and luminosity of the backdrop color. Painting
		/// with this mode in an area of the backdrop that is a pure
		/// gray (no saturation) produces no change.
		/// </summary>
		// Token: 0x04005EAE RID: 24238
		Saturation,
		/// <summary>
		/// Creates a color with the hue and saturation of
		/// the source color and the luminosity of the backdrop
		/// color. This preserves the gray levels of the backdrop
		/// and is useful for coloring monochrome images or tinting color images.
		/// </summary>
		// Token: 0x04005EAF RID: 24239
		Color,
		/// <summary>
		/// Creates a color with the luminosity of the source color
		/// and the hue and saturation of the backdrop color. This
		/// produces an inverse effect to that of the Color mode.
		/// </summary>
		// Token: 0x04005EB0 RID: 24240
		Luminosity
	}
}
