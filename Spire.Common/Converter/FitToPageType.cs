using System;

namespace Spire.Xls.Converter
{
	/// <summary>
	/// Options of resize worksheet to fit PDF page.
	/// </summary>
	// Token: 0x02000026 RID: 38
	public enum FitToPageType
	{
		/// <summary>
		/// Does not resize the worksheet, split it by the PDF page size.
		/// </summary>
		// Token: 0x04000089 RID: 137
		None,
		/// <summary>
		/// Keeps the original size of the worksheet,
		/// even if it is large than the PDF page size.
		/// </summary>
		// Token: 0x0400008A RID: 138
		NoScale,
		/// <summary>
		/// If there is one or more worksheets large than the PDF page,
		/// resize all worksheet with the same factor to fit PDF page.
		/// </summary>
		// Token: 0x0400008B RID: 139
		ScaleWithSameFactor,
		/// <summary>
		/// If there is one worksheet large than the PDF page,
		/// resize it to fit PDF page.
		/// </summary>
		// Token: 0x0400008C RID: 140
		ScaleWidthDifferentFactor
	}
}
