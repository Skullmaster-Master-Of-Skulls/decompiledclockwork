using System;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Specifies the highlight mode for a field.
	/// </summary>
	/// <remarks>Defaule value is Invert.</remarks>
	// Token: 0x020000A2 RID: 162
	public enum PdfHighlightMode
	{
		/// <summary>
		/// No highlighting.
		/// </summary>
		// Token: 0x040005BA RID: 1466
		NoHighlighting,
		/// <summary>
		/// Invert the contents of the field rectangle.
		/// </summary>
		// Token: 0x040005BB RID: 1467
		Invert,
		/// <summary>
		/// Invert the field's border.
		/// </summary>
		// Token: 0x040005BC RID: 1468
		Outline,
		/// <summary>
		/// Pushed highlighting.
		/// </summary>
		// Token: 0x040005BD RID: 1469
		Push
	}
}
