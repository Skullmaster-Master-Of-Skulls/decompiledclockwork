using System;

namespace iTextSharp.text.pdf.interfaces
{
	// Token: 0x020000D7 RID: 215
	public interface IPdfXConformance
	{
		/// Sets the PDF/X conformance level.
		/// Allowed values are PDFX1A2001, PDFX32002, PDFA1A and PDFA1B.
		/// It must be called before opening the document.
		/// @param pdfxConformance the conformance level
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000768 RID: 1896
		// (set) Token: 0x06000767 RID: 1895
		int PDFXConformance { get; set; }

		/// Checks if the PDF/X Conformance is necessary.
		/// @return true if the PDF has to be in conformance with any of the PDF/X specifications
		// Token: 0x06000769 RID: 1897
		bool IsPdfX();
	}
}
