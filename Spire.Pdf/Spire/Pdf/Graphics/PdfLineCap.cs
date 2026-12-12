using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	///             Specifies the line cap style to be used at the ends of the lines.
	/// </summary>
	// Token: 0x02000F17 RID: 3863
	public enum PdfLineCap
	{
		/// <summary>
		/// The stroke is squared off at the endpoint of the path. There is no
		/// projection beyond the end of the path.
		/// </summary>
		// Token: 0x04005E89 RID: 24201
		Flat,
		/// <summary>
		/// A semicircular arc with a diameter equal to the line width is
		/// drawn around the endpoint and filled in.
		/// </summary>
		// Token: 0x04005E8A RID: 24202
		Round,
		/// <summary>
		///  The stroke continues beyond the endpoint of the path
		/// for a distance equal to half the line width and is squared off.
		/// </summary>
		// Token: 0x04005E8B RID: 24203
		Square
	}
}
