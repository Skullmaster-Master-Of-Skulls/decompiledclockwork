using System;

namespace iTextSharp.text.pdf
{
	/// @author  psoares
	// Token: 0x0200004B RID: 75
	public class PdfXConformanceException : Exception
	{
		/// Creates a new instance of PdfXConformanceException. 
		// Token: 0x060001F4 RID: 500 RVA: 0x0000A62B File Offset: 0x0000962B
		public PdfXConformanceException()
		{
		}

		/// Creates a new instance of PdfXConformanceException.
		/// @param s
		// Token: 0x060001F5 RID: 501 RVA: 0x0000A633 File Offset: 0x00009633
		public PdfXConformanceException(string s)
			: base(s)
		{
		}
	}
}
