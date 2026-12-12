using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies type of paginating.
	/// </summary>
	// Token: 0x02000EE2 RID: 3810
	public enum PdfLayoutType
	{
		/// <summary>
		/// If the element exceeds the page, proceed it on the next page.
		/// </summary>
		// Token: 0x04005D2B RID: 23851
		Paginate,
		/// <summary>
		/// Draw the element on the one page only.
		/// </summary>
		// Token: 0x04005D2C RID: 23852
		OnePage
	}
}
