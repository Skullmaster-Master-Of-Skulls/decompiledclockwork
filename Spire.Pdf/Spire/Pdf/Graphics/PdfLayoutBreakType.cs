using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies how the element should be contained on the page.
	/// </summary>
	// Token: 0x02000EE3 RID: 3811
	public enum PdfLayoutBreakType
	{
		/// <summary>
		/// Fit the element according to the bounds specified or the page bounds.
		/// </summary>
		// Token: 0x04005D2E RID: 23854
		FitPage,
		/// <summary>
		/// If the element doesn't fit at the first page, don't draw it on this page.
		/// </summary>
		// Token: 0x04005D2F RID: 23855
		FitElement
	}
}
