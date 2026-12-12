using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the types of text wrapping.
	/// </summary>
	// Token: 0x02000EFA RID: 3834
	public enum PdfWordWrapType
	{
		/// <summary>
		/// Text wrapping between lines when formatting within a rectangle is disabled.
		/// </summary>
		// Token: 0x04005DE7 RID: 24039
		None,
		/// <summary>
		/// Text is wrapped by words. If there is a word that is longer than bounds' width, this word is wrapped by characters.
		/// </summary>
		// Token: 0x04005DE8 RID: 24040
		Word,
		/// <summary>
		/// Text is wrapped by words. If there is a word that is longer than bounds' width, it won't be wrapped at all
		/// and the process will be finished.
		/// </summary>
		// Token: 0x04005DE9 RID: 24041
		WordOnly,
		/// <summary>
		/// Text is wrapped by characters. In this case the word at the end of the text line can be split.
		/// </summary>
		// Token: 0x04005DEA RID: 24042
		Character
	}
}
