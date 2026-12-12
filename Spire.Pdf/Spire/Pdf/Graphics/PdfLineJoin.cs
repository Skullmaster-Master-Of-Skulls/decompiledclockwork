using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the corner style of the shapes.
	/// </summary>
	// Token: 0x02000F16 RID: 3862
	public enum PdfLineJoin
	{
		/// <summary>
		/// The outer edges for the two segments are extended
		/// until they meet at an angle.
		/// </summary>
		// Token: 0x04005E85 RID: 24197
		Miter,
		/// <summary>
		/// An arc of a circle with a diameter equal to the line width is drawn
		/// around the point where the two segments meet, connecting the outer edges for the two segments.
		/// </summary>
		// Token: 0x04005E86 RID: 24198
		Round,
		/// <summary>
		/// The two segments are finished with caps
		/// and the resulting notch beyond the ends of the segments is filled
		/// with a triangle.
		/// </summary>
		// Token: 0x04005E87 RID: 24199
		Bevel
	}
}
