using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the constant values specifying whether to extend the shading
	/// beyond the starting and ending points of the axis.
	/// </summary>
	// Token: 0x02000F33 RID: 3891
	[Flags]
	public enum PdfExtend
	{
		/// <summary>
		/// Do not extend any point.
		/// </summary>
		// Token: 0x04005F33 RID: 24371
		None = 0,
		/// <summary>
		/// Extend start point.
		/// </summary>
		// Token: 0x04005F34 RID: 24372
		Start = 1,
		/// <summary>
		/// Extend end point.
		/// </summary>
		// Token: 0x04005F35 RID: 24373
		End = 2,
		/// <summary>
		/// Extend both start and end points.
		/// </summary>
		// Token: 0x04005F36 RID: 24374
		Both = 3
	}
}
