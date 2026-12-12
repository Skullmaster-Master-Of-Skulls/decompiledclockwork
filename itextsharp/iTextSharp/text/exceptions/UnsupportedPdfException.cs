using System;

namespace iTextSharp.text.exceptions
{
	/// Typed exception used when opening an existing PDF document.
	/// Gets thrown when the document isn't a valid PDF document according to iText,
	/// but it's different from the InvalidPdfException in the sense that it may
	/// be an iText limitation (most of the times it isn't but you might have
	/// bumped into something that has been added to the PDF specs, but that isn't
	/// supported in iText yet).
	/// @since 2.1.5
	// Token: 0x020004AC RID: 1196
	public class UnsupportedPdfException : InvalidPdfException
	{
		/// Creates an instance of an UnsupportedPdfException.
		/// @param	message	the reason why the document isn't a PDF document according to iText.
		// Token: 0x0600286E RID: 10350 RVA: 0x000F60FB File Offset: 0x000F50FB
		public UnsupportedPdfException(string message)
			: base(message)
		{
		}
	}
}
