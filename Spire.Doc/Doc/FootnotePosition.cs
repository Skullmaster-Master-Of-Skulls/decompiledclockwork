using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies FootnotePosition.
	/// </summary>
	// Token: 0x020000BE RID: 190
	public enum FootnotePosition
	{
		/// <summary>
		/// Footnotes are output at the bottom of each end notes. 
		/// </summary>
		// Token: 0x04000ADF RID: 2783
		PrintAsEndnotes,
		/// <summary>
		/// Footnotes are output at the bottom of each page. 
		/// </summary>
		// Token: 0x04000AE0 RID: 2784
		PrintAtBottomOfPage,
		/// <summary>
		/// Footnotes are output beneath text on each page. 
		/// </summary>
		// Token: 0x04000AE1 RID: 2785
		PrintImmediatelyBeneathText,
		/// <summary>
		/// Endnotes are output at the end of the document. Valid for endnotes only.
		/// </summary>
		// Token: 0x04000AE2 RID: 2786
		PrintAsEndOfDocument
	}
}
