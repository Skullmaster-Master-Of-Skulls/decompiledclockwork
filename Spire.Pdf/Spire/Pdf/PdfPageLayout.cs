using System;

namespace Spire.Pdf
{
	/// <summary>
	/// A name object specifying the page layout to be used when the
	/// document is opened.
	/// </summary>
	// Token: 0x02000DD7 RID: 3543
	public enum PdfPageLayout
	{
		/// <summary>
		/// Default Value. Display one page at a time.
		/// </summary>
		// Token: 0x0400536E RID: 21358
		SinglePage,
		/// <summary>
		/// Display the pages in one column.
		/// </summary>
		// Token: 0x0400536F RID: 21359
		OneColumn,
		/// <summary>
		/// Display the pages in two columns, with odd numbered
		/// pages on the left.
		/// </summary>
		// Token: 0x04005370 RID: 21360
		TwoColumnLeft,
		/// <summary>
		/// Display the pages in two columns, with odd numbered
		/// pages on the right.
		/// </summary>
		// Token: 0x04005371 RID: 21361
		TwoColumnRight,
		/// <summary>
		/// Display the pages two at a time, with odd-numbered pages on the left
		/// </summary>
		// Token: 0x04005372 RID: 21362
		TwoPageLeft,
		/// <summary>
		/// Display the pages two at a time, with odd-numbered pages on the right
		/// </summary>
		// Token: 0x04005373 RID: 21363
		TwoPageRight
	}
}
