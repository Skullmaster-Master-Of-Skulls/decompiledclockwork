using System;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Specifies the quality at which text is rendered.
	/// </summary>
	// Token: 0x020017CB RID: 6091
	public enum TextQuality
	{
		/// <summary>
		/// Specifies that each character is drawn using its glyph bitmap, with the system default rendering hint. The text will be drawn using whatever font smoothing settings the user has selected for the system.
		/// </summary>
		// Token: 0x04004499 RID: 17561
		SystemDefault,
		/// <summary>
		/// Specifies that each character is drawn using its glyph bitmap. Hinting is not used.
		/// </summary>
		// Token: 0x0400449A RID: 17562
		SingleBitPerPixel,
		/// <summary>
		/// Specifies that each character is drawn using its glyph bitmap. Hinting is used to improve character appearance on stems and curvature.
		/// </summary>
		// Token: 0x0400449B RID: 17563
		SingleBitPerPixelGridFit,
		/// <summary>
		/// Specifies that each character is drawn using its anti aliased glyph bitmap without hinting. Better quality due to anti aliasing. Stem width differences may be noticeable because hinting is turned off.
		/// </summary>
		// Token: 0x0400449C RID: 17564
		AntiAlias,
		/// <summary>
		/// Specifies that each character is drawn using its anti aliased glyph bitmap with hinting. Much better quality due to anti aliasing, but at a higher performance cost.
		/// </summary>
		// Token: 0x0400449D RID: 17565
		AntiAliasGridFit,
		/// <summary>
		/// Specifies that each character is drawn using its glyph CT bitmap with hinting. The highest quality setting. Used to take advantage of ClearType font features.
		/// </summary>
		// Token: 0x0400449E RID: 17566
		ClearTypeGridFit
	}
}
