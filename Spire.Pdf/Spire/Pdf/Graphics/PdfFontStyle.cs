using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies style information applied to text.
	/// </summary>
	// Token: 0x02000EF6 RID: 3830
	[Flags]
	public enum PdfFontStyle
	{
		/// <summary>
		/// Normal text.
		/// </summary>
		// Token: 0x04005DCF RID: 24015
		Regular = 0,
		/// <summary>
		/// Bold text.
		/// </summary>
		// Token: 0x04005DD0 RID: 24016
		Bold = 1,
		/// <summary>
		/// Italic text.
		/// </summary>
		// Token: 0x04005DD1 RID: 24017
		Italic = 2,
		/// <summary>
		/// Represents the underline text.
		/// </summary>
		// Token: 0x04005DD2 RID: 24018
		Underline = 4,
		/// <summary>
		/// Strikeout text.
		/// </summary>
		// Token: 0x04005DD3 RID: 24019
		Strikeout = 8
	}
}
