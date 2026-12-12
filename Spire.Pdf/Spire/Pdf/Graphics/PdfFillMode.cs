using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies how the shapes are filled. 
	/// </summary>
	// Token: 0x02000F19 RID: 3865
	public enum PdfFillMode
	{
		/// <summary>
		/// Nonzero winding number rule of determining "insideness"
		/// of point.
		/// </summary>
		// Token: 0x04005E94 RID: 24212
		Winding,
		/// <summary>
		/// Even odd rule of determining "insideness" of point.
		/// </summary>
		// Token: 0x04005E95 RID: 24213
		Alternate
	}
}
