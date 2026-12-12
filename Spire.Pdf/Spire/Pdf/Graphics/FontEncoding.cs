using System;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000F03 RID: 3843
	internal enum FontEncoding
	{
		/// <summary>
		/// Unknown encoding
		/// </summary>
		// Token: 0x04005E19 RID: 24089
		Unknown,
		/// <summary>
		/// Adobe standard Latin-text encoding
		/// </summary>
		// Token: 0x04005E1A RID: 24090
		StandardEncoding,
		/// <summary>
		/// Mac OS standard encoding
		/// </summary>
		// Token: 0x04005E1B RID: 24091
		MacRomanEncoding,
		/// <summary>
		/// An encoding for use with expert fonts
		/// </summary>
		// Token: 0x04005E1C RID: 24092
		MacExpertEncoding,
		/// <summary>
		/// Windows Code Page 1252
		/// </summary>
		// Token: 0x04005E1D RID: 24093
		WinAnsiEncoding,
		/// <summary>
		/// Encoding for text strings in a PDF document outside the document's content streams.
		/// </summary>
		// Token: 0x04005E1E RID: 24094
		PDFDocEncoding,
		/// <summary>
		/// The horizontal identity mapping for 2-byte CIDs; may be used with CIDFonts using any
		/// Registry, Ordering, and Supplement values. It maps 2-byte character codes ranging from
		/// 0 to 65,535 to the same 2-byte CID value, interpreted high-order byte first.
		/// </summary>
		// Token: 0x04005E1F RID: 24095
		IdentityH
	}
}
