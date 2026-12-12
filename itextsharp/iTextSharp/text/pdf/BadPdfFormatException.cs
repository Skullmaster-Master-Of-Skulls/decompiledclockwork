using System;

namespace iTextSharp.text.pdf
{
	/// Signals that a bad PDF format has been used to construct a <CODE>PdfObject</CODE>.
	///
	/// @see        PdfException
	/// @see        PdfBoolean
	/// @see        PdfNumber
	/// @see        PdfString
	/// @see        PdfName
	/// @see        PdfDictionary
	/// @see        PdfFont
	// Token: 0x020004F0 RID: 1264
	public class BadPdfFormatException : Exception
	{
		// Token: 0x06002B39 RID: 11065 RVA: 0x00105EF7 File Offset: 0x00104EF7
		public BadPdfFormatException()
		{
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x00105EFF File Offset: 0x00104EFF
		public BadPdfFormatException(string message)
			: base(message)
		{
		}
	}
}
