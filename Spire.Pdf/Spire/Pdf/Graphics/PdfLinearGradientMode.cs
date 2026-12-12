using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the gradient direction of the linear gradient brush.
	/// </summary>
	// Token: 0x02000F32 RID: 3890
	public enum PdfLinearGradientMode
	{
		/// <summary>
		/// Specifies a gradient from upper right to lower left.
		/// </summary>
		// Token: 0x04005F2E RID: 24366
		BackwardDiagonal,
		/// <summary>
		/// Specifies a gradient from upper left to lower right.
		/// </summary>
		// Token: 0x04005F2F RID: 24367
		ForwardDiagonal,
		/// <summary>
		/// Specifies a gradient from left to right.
		/// </summary>
		// Token: 0x04005F30 RID: 24368
		Horizontal,
		/// <summary>
		/// Specifies a gradient from top to bottom.
		/// </summary>
		// Token: 0x04005F31 RID: 24369
		Vertical
	}
}
