using System;

namespace Spire.Pdf.Native
{
	// Token: 0x02000141 RID: 321
	internal enum StringInfoCtype3 : ushort
	{
		/// <summary>
		/// Diacritic nonspacing mark
		/// </summary>
		// Token: 0x0400098A RID: 2442
		C3_DIACRITIC = 2,
		/// <summary>
		/// Vowel nonspacing mark
		/// </summary>
		// Token: 0x0400098B RID: 2443
		C3_VOWELMARK = 4,
		/// <summary>
		/// Symbol
		/// </summary>
		// Token: 0x0400098C RID: 2444
		C3_SYMBOL = 8,
		/// <summary>
		/// Katakana character
		/// </summary>
		// Token: 0x0400098D RID: 2445
		C3_KATAKANA = 16,
		/// <summary>
		/// Hiragana character
		/// </summary>
		// Token: 0x0400098E RID: 2446
		C3_HIRAGANA = 32,
		/// <summary>
		/// Half-width (narrow) character
		/// </summary>
		// Token: 0x0400098F RID: 2447
		C3_HALFWIDTH = 64,
		/// <summary>
		/// Full-width (wide) character
		/// </summary>
		// Token: 0x04000990 RID: 2448
		C3_FULLWIDTH = 128,
		/// <summary>
		/// Ideographic character
		/// </summary>
		// Token: 0x04000991 RID: 2449
		C3_IDEOGRAPH = 256,
		/// <summary>
		/// Arabic Kashida character
		/// </summary>
		// Token: 0x04000992 RID: 2450
		C3_KASHIDA = 512,
		/// <summary>
		/// Punctuation which is counted as part of the word
		/// (Kashida, hyphen, feminine/masculine ordinal indicators, equal sign, and so forth)
		/// </summary>
		// Token: 0x04000993 RID: 2451
		C3_LEXICAL = 1024,
		/// <summary>
		/// All linguistic characters (alphabetical, syllabary, and ideographic)
		/// </summary>
		// Token: 0x04000994 RID: 2452
		C3_ALPHA = 32768,
		/// <summary>
		/// Not applicable
		/// </summary>
		// Token: 0x04000995 RID: 2453
		C3_NOTAPPLICABLE = 0
	}
}
