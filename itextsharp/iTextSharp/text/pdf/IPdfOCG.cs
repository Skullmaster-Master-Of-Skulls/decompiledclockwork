using System;

namespace iTextSharp.text.pdf
{
	/// The interface common to all layer types.
	///
	/// @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x020000C9 RID: 201
	public interface IPdfOCG
	{
		/// Gets the <CODE>PdfIndirectReference</CODE> that represents this layer.
		/// @return the <CODE>PdfIndirectReference</CODE> that represents this layer
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600070A RID: 1802
		PdfIndirectReference Ref { get; }

		/// Gets the object representing the layer.
		/// @return the object representing the layer
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600070B RID: 1803
		PdfObject PdfObject { get; }
	}
}
