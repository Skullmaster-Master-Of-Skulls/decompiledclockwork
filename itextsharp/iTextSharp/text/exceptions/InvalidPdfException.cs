using System;
using System.IO;

namespace iTextSharp.text.exceptions
{
	/// Typed exception used when opening an existing PDF document.
	/// Gets thrown when the document isn't a valid PDF document.
	/// @since 2.1.5
	// Token: 0x02000291 RID: 657
	public class InvalidPdfException : IOException
	{
		/// Creates an instance of a NoPdfException.
		/// @param	message	the reason why the document isn't a PDF document according to iText.
		// Token: 0x060018E6 RID: 6374 RVA: 0x00092BC7 File Offset: 0x00091BC7
		public InvalidPdfException(string message)
			: base(message)
		{
		}
	}
}
