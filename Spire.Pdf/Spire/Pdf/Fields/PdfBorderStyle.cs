using System;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Specifies the available styles for a field border.
	/// </summary>
	/// <remarks>Defaule value is Solid.</remarks>
	// Token: 0x020000A1 RID: 161
	public enum PdfBorderStyle
	{
		/// <summary>
		/// A solid rectangle surrounding the annotation.
		/// </summary>
		// Token: 0x040005B4 RID: 1460
		Solid,
		/// <summary>
		/// A dashed rectangle surrounding the annotation.
		/// </summary>
		// Token: 0x040005B5 RID: 1461
		Dashed,
		/// <summary>
		/// A simulated embossed rectangle that appears to be raised above the surface 
		/// of the page.
		/// </summary>
		// Token: 0x040005B6 RID: 1462
		Beveled,
		/// <summary>
		/// A simulated engraved rectangle that appears to be recessed below the surface 
		/// of the page.
		/// </summary>
		// Token: 0x040005B7 RID: 1463
		Inset,
		/// <summary>
		/// A single line along the bottom of the annotation rectangle.
		/// </summary>
		// Token: 0x040005B8 RID: 1464
		Underline
	}
}
