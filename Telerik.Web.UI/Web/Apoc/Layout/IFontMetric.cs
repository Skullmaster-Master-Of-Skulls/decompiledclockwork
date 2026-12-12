using System;

namespace Telerik.Web.Apoc.Layout
{
	/// <summary>
	///     Interface for font metric classes
	/// </summary>
	// Token: 0x020015EC RID: 5612
	internal interface IFontMetric
	{
		/// <summary>
		///     Specifies the maximum distance characters in this font extend 
		///     above the base line. This is the typographic ascent for the font. 
		/// </summary>
		// Token: 0x1700431E RID: 17182
		// (get) Token: 0x0600DAA1 RID: 55969
		int Ascender { get; }

		/// <summary>
		///     Specifies the maximum distance characters in this font extend 
		///     below the base line. This is the typographic descent for the font. 
		/// </summary>
		// Token: 0x1700431F RID: 17183
		// (get) Token: 0x0600DAA2 RID: 55970
		int Descender { get; }

		/// <summary>
		///     Gets the vertical coordinate of the top of flat captial letters.
		/// </summary>
		// Token: 0x17004320 RID: 17184
		// (get) Token: 0x0600DAA3 RID: 55971
		int CapHeight { get; }

		/// <summary>
		///     Gets the value of the first character used in the font
		/// </summary>
		// Token: 0x17004321 RID: 17185
		// (get) Token: 0x0600DAA4 RID: 55972
		int FirstChar { get; }

		/// <summary>
		///     Gets the value of the last character used in the font
		/// </summary>
		// Token: 0x17004322 RID: 17186
		// (get) Token: 0x0600DAA5 RID: 55973
		int LastChar { get; }

		/// <summary>
		///     Gets a reference to a font descriptor.  A descriptor is akin to 
		///     the PDF FontDescriptor object (see page 355 of PDF 1.4 spec).
		/// </summary>
		// Token: 0x17004323 RID: 17187
		// (get) Token: 0x0600DAA6 RID: 55974
		IFontDescriptor Descriptor { get; }

		/// <summary>
		///     Gets the width of a character in 1/1000ths of a point size 
		///     located at the supplied codepoint.
		/// </summary>
		/// <remarks>
		///     For a type 1 font a code point is an octal code obtained from a 
		///     character encoding scheme (WinAnsiEncoding, MacRomaonEncoding, etc).
		///     For example, the code point for the space character is 040 (octal).
		///     For a type 0 font a code point represents a GID (Glyph index).
		/// </remarks>
		/// <param name="charIndex">A character code point.</param>
		/// <returns></returns>
		// Token: 0x0600DAA7 RID: 55975
		int GetWidth(int charIndex);

		/// <summary>
		///     Gets the widths of all characters in 1/1000ths of a point size.
		/// </summary>
		/// <returns></returns>
		// Token: 0x17004324 RID: 17188
		// (get) Token: 0x0600DAA8 RID: 55976
		int[] Widths { get; }
	}
}
