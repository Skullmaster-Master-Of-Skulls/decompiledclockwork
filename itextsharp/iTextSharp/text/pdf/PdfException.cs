using System;

namespace iTextSharp.text.pdf
{
	/// Signals that an unspecified problem while constructing a PDF document.
	///
	/// @see        BadPdfFormatException
	// Token: 0x02000215 RID: 533
	public class PdfException : DocumentException
	{
		// Token: 0x060014BB RID: 5307 RVA: 0x00075606 File Offset: 0x00074606
		public PdfException()
		{
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0007560E File Offset: 0x0007460E
		public PdfException(string message)
			: base(message)
		{
		}
	}
}
