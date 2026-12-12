using System;

namespace System.Web.Security.AntiXss
{
	/// <summary>Specifies values for the upper-middle region of the UTF-8 Unicode code charts, from U2DE0 to UA8DF.</summary>
	// Token: 0x02000615 RID: 1557
	[Flags]
	public enum UpperMidCodeCharts : long
	{
		/// <summary>None of the UTF-8 Unicode code charts from the upper-middle region are marked as safe.</summary>
		// Token: 0x040029FD RID: 10749
		None = 0L,
		/// <summary>The Cyrillic Extended-A code chart.</summary>
		// Token: 0x040029FE RID: 10750
		CyrillicExtendedA = 1L,
		/// <summary>The Supplemental Punctuation code chart.</summary>
		// Token: 0x040029FF RID: 10751
		SupplementalPunctuation = 2L,
		/// <summary>The CJK Radicals Supplement code chart.</summary>
		// Token: 0x04002A00 RID: 10752
		CjkRadicalsSupplement = 4L,
		/// <summary>The Kangxi Radicals code chart.</summary>
		// Token: 0x04002A01 RID: 10753
		KangxiRadicals = 8L,
		/// <summary>The Ideographic Description Characters code chart.</summary>
		// Token: 0x04002A02 RID: 10754
		IdeographicDescriptionCharacters = 16L,
		/// <summary>The CJK Symbols and Punctuation code chart.</summary>
		// Token: 0x04002A03 RID: 10755
		CjkSymbolsAndPunctuation = 32L,
		/// <summary>The Hiragana code chart.</summary>
		// Token: 0x04002A04 RID: 10756
		Hiragana = 64L,
		/// <summary>The Katakana code chart.</summary>
		// Token: 0x04002A05 RID: 10757
		Katakana = 128L,
		/// <summary>The Bopomofo code chart.</summary>
		// Token: 0x04002A06 RID: 10758
		Bopomofo = 256L,
		/// <summary>The Hangul Compatibility Jamo code chart.</summary>
		// Token: 0x04002A07 RID: 10759
		HangulCompatibilityJamo = 512L,
		/// <summary>The Kanbun code chart.</summary>
		// Token: 0x04002A08 RID: 10760
		Kanbun = 1024L,
		/// <summary>The Bopomofo Extended code chart.</summary>
		// Token: 0x04002A09 RID: 10761
		BopomofoExtended = 2048L,
		/// <summary>The CJK Strokes code chart.</summary>
		// Token: 0x04002A0A RID: 10762
		CjkStrokes = 4096L,
		/// <summary>The Katakana Phonetic Extensions code chart.</summary>
		// Token: 0x04002A0B RID: 10763
		KatakanaPhoneticExtensions = 8192L,
		/// <summary>The Enclosed CJK Letters and Months code chart.</summary>
		// Token: 0x04002A0C RID: 10764
		EnclosedCjkLettersAndMonths = 16384L,
		/// <summary>The CJK Compatibility code chart.</summary>
		// Token: 0x04002A0D RID: 10765
		CjkCompatibility = 32768L,
		/// <summary>The CJK Unified Ideographs Extension-A code chart.</summary>
		// Token: 0x04002A0E RID: 10766
		CjkUnifiedIdeographsExtensionA = 65536L,
		/// <summary>The Yijing Hexagram Symbols code chart.</summary>
		// Token: 0x04002A0F RID: 10767
		YijingHexagramSymbols = 131072L,
		/// <summary>The CJK Unified Ideographs code chart.</summary>
		// Token: 0x04002A10 RID: 10768
		CjkUnifiedIdeographs = 262144L,
		/// <summary>The Yi Syllables code chart.</summary>
		// Token: 0x04002A11 RID: 10769
		YiSyllables = 524288L,
		/// <summary>The Yi Radicals code chart.</summary>
		// Token: 0x04002A12 RID: 10770
		YiRadicals = 1048576L,
		/// <summary>The Lisu code chart.</summary>
		// Token: 0x04002A13 RID: 10771
		Lisu = 2097152L,
		/// <summary>The Vai code chart.</summary>
		// Token: 0x04002A14 RID: 10772
		Vai = 4194304L,
		/// <summary>The Cyrillic Extended-B code chart.</summary>
		// Token: 0x04002A15 RID: 10773
		CyrillicExtendedB = 8388608L,
		/// <summary>The Bamum code chart.</summary>
		// Token: 0x04002A16 RID: 10774
		Bamum = 16777216L,
		/// <summary>The Modifier Tone Letters code chart.</summary>
		// Token: 0x04002A17 RID: 10775
		ModifierToneLetters = 33554432L,
		/// <summary>The Latin Extended-D code chart.</summary>
		// Token: 0x04002A18 RID: 10776
		LatinExtendedD = 67108864L,
		/// <summary>The Syloti Nagri code chart.</summary>
		// Token: 0x04002A19 RID: 10777
		SylotiNagri = 134217728L,
		/// <summary>The Common Indic Number Forms code chart.</summary>
		// Token: 0x04002A1A RID: 10778
		CommonIndicNumberForms = 268435456L,
		/// <summary>The Phags-Pa code chart.</summary>
		// Token: 0x04002A1B RID: 10779
		Phagspa = 536870912L,
		/// <summary>The Saurashtra code chart.</summary>
		// Token: 0x04002A1C RID: 10780
		Saurashtra = 1073741824L
	}
}
