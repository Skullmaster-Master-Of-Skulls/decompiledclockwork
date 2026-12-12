using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the types of the page's logical units.
	/// </summary>
	// Token: 0x02000F1E RID: 3870
	public enum PdfGraphicsUnit
	{
		/// <summary>
		/// Specifies the Measurement is in centimeters.
		/// </summary>
		// Token: 0x04005EB5 RID: 24245
		Centimeter,
		/// <summary>
		/// Specifies the Measurement is in picas. A pica represents 12 points.
		/// </summary>
		// Token: 0x04005EB6 RID: 24246
		Pica,
		/// <summary>
		/// Specifies the unit of measurement is 1 pixel.
		/// </summary>
		/// <remarks>Pixel unit is device dependent unit. The result depends on the default Dpi on the machine.</remarks>
		// Token: 0x04005EB7 RID: 24247
		Pixel,
		/// <summary>
		/// Specifies a printer's point (1/72 inch) as the unit of measure. 
		/// </summary>
		// Token: 0x04005EB8 RID: 24248
		Point,
		/// <summary>
		/// Specifies the inch as the unit of measure. 
		/// </summary>
		// Token: 0x04005EB9 RID: 24249
		Inch,
		/// <summary>
		/// Specifies the document unit (1/300 inch) as the unit of measure.
		/// </summary>
		// Token: 0x04005EBA RID: 24250
		Document,
		/// <summary>
		/// Specifies the Measurement is in millimeters.
		/// </summary>
		// Token: 0x04005EBB RID: 24251
		Millimeter
	}
}
