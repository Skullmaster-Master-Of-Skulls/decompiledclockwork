using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Specifies the Pdf document's Conformance-level.
	/// </summary>
	// Token: 0x02000E00 RID: 3584
	public enum PdfConformanceLevel
	{
		/// <summary>
		/// Specifies Default / No Conformance.
		/// </summary>
		// Token: 0x040054B2 RID: 21682
		None,
		/// <summary>
		/// This PDF/A ISO standard [ISO 19005-1:2005] is based on Adobe PDF version 1.4
		/// and This Level B conformance indicates minimal compliance to ensure that the 
		/// rendered visual appearance of a conforming file is preservable over the long term.
		/// </summary>
		// Token: 0x040054B3 RID: 21683
		Pdf_A1B,
		/// <summary>
		/// This PDF/X-1a:2001 ISO standard [ISO 15930-1] is based on Adobe PDF version 1.3
		/// which uses only CMYK + Spot Color and this compliance to ensure that the 
		/// contents will be reliably reproduced in the repress environment.
		/// </summary>
		// Token: 0x040054B4 RID: 21684
		Pdf_X1A2001
	}
}
