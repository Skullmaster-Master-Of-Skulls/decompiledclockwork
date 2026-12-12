using System;

namespace iTextSharp.text.pdf.interfaces
{
	// Token: 0x020000D9 RID: 217
	public interface IPdfAnnotations
	{
		/// Use this methods to get the AcroForm object.
		/// Use this method only if you know what you're doing
		/// @return the PdfAcroform object of the PdfDocument
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600076C RID: 1900
		PdfAcroForm AcroForm { get; }

		/// Use this methods to add a <CODE>PdfAnnotation</CODE> or a <CODE>PdfFormField</CODE>
		/// to the document. Only the top parent of a <CODE>PdfFormField</CODE>
		/// needs to be added.
		/// @param annot the <CODE>PdfAnnotation</CODE> or the <CODE>PdfFormField</CODE> to add
		// Token: 0x0600076D RID: 1901
		void AddAnnotation(PdfAnnotation annot);

		/// Use this method to adds the <CODE>PdfAnnotation</CODE>
		/// to the calculation order array.
		/// @param annot the <CODE>PdfAnnotation</CODE> to be added
		// Token: 0x0600076E RID: 1902
		void AddCalculationOrder(PdfFormField annot);

		/// Use this method to set the signature flags.
		/// @param f the flags. This flags are ORed with current ones
		// Token: 0x17000188 RID: 392
		// (set) Token: 0x0600076F RID: 1903
		int SigFlags { set; }
	}
}
