using System;

namespace Spire.Pdf.Native
{
	// Token: 0x0200013F RID: 319
	internal enum StringInfoCtype1 : ushort
	{
		/// <summary>
		/// Uppercase
		/// </summary>
		// Token: 0x04000973 RID: 2419
		C1_UPPER = 1,
		/// <summary>
		/// Lowercase
		/// </summary>
		// Token: 0x04000974 RID: 2420
		C1_LOWER,
		/// <summary>
		/// Decimal digits
		/// </summary>
		// Token: 0x04000975 RID: 2421
		C1_DIGIT = 4,
		/// <summary>
		/// Space characters
		/// </summary>
		// Token: 0x04000976 RID: 2422
		C1_SPACE = 8,
		/// <summary>
		/// Punctuation
		/// </summary>
		// Token: 0x04000977 RID: 2423
		C1_PUNCT = 16,
		/// <summary>
		/// Control characters
		/// </summary>
		// Token: 0x04000978 RID: 2424
		C1_CNTRL = 32,
		/// <summary>
		/// Blank characters
		/// </summary>
		// Token: 0x04000979 RID: 2425
		C1_BLANK = 64,
		/// <summary>
		/// Hexadecimal digits
		/// </summary>
		// Token: 0x0400097A RID: 2426
		C1_XDIGIT = 128,
		/// <summary>
		/// Any linguistic character: alphabetic, syllabary, or ideographic
		/// </summary>
		// Token: 0x0400097B RID: 2427
		C1_ALPHA = 256
	}
}
