using System;

namespace System.Web.Security.AntiXss
{
	/// <summary>Specifies values for the lower region of the UTF-8 Unicode code charts, from U0000 to U0FFF.</summary>
	// Token: 0x02000612 RID: 1554
	[Flags]
	public enum LowerCodeCharts : long
	{
		/// <summary>None of the UTF-8 Unicode code charts from the lower region are marked as safe.</summary>
		// Token: 0x04002999 RID: 10649
		None = 0L,
		/// <summary>The Basic Latin code chart.</summary>
		// Token: 0x0400299A RID: 10650
		BasicLatin = 1L,
		/// <summary>The C1 Controls and Latin-1 Supplement code chart.</summary>
		// Token: 0x0400299B RID: 10651
		C1ControlsAndLatin1Supplement = 2L,
		/// <summary>The Latin Extended-A code chart.</summary>
		// Token: 0x0400299C RID: 10652
		LatinExtendedA = 4L,
		/// <summary>The Latin Extended-B code chart.</summary>
		// Token: 0x0400299D RID: 10653
		LatinExtendedB = 8L,
		/// <summary>The IPA Extensions code chart.</summary>
		// Token: 0x0400299E RID: 10654
		IpaExtensions = 16L,
		/// <summary>The Spacing Modifier Letters code chart.</summary>
		// Token: 0x0400299F RID: 10655
		SpacingModifierLetters = 32L,
		/// <summary>The Combining Diacritical Marks code chart.</summary>
		// Token: 0x040029A0 RID: 10656
		CombiningDiacriticalMarks = 64L,
		/// <summary>The Greek and Coptic code chart.</summary>
		// Token: 0x040029A1 RID: 10657
		GreekAndCoptic = 128L,
		/// <summary>The Cyrillic code chart.</summary>
		// Token: 0x040029A2 RID: 10658
		Cyrillic = 256L,
		/// <summary>The Cyrillic Supplement code chart.</summary>
		// Token: 0x040029A3 RID: 10659
		CyrillicSupplement = 512L,
		/// <summary>The Armenian code chart.</summary>
		// Token: 0x040029A4 RID: 10660
		Armenian = 1024L,
		/// <summary>The Hebrew code chart.</summary>
		// Token: 0x040029A5 RID: 10661
		Hebrew = 2048L,
		/// <summary>The Arabic code chart.</summary>
		// Token: 0x040029A6 RID: 10662
		Arabic = 4096L,
		/// <summary>The Syriac code chart.</summary>
		// Token: 0x040029A7 RID: 10663
		Syriac = 8192L,
		/// <summary>The Arabic Supplement code chart.</summary>
		// Token: 0x040029A8 RID: 10664
		ArabicSupplement = 16384L,
		/// <summary>The Thaana code chart.</summary>
		// Token: 0x040029A9 RID: 10665
		Thaana = 32768L,
		/// <summary>The N'ko code chart.</summary>
		// Token: 0x040029AA RID: 10666
		Nko = 65536L,
		/// <summary>The Samaritan code chart.</summary>
		// Token: 0x040029AB RID: 10667
		Samaritan = 131072L,
		/// <summary>The Devanagari code chart.</summary>
		// Token: 0x040029AC RID: 10668
		Devanagari = 262144L,
		/// <summary>The Bengali code chart.</summary>
		// Token: 0x040029AD RID: 10669
		Bengali = 524288L,
		/// <summary>The Gurmukhi code chart.</summary>
		// Token: 0x040029AE RID: 10670
		Gurmukhi = 1048576L,
		/// <summary>The Gujarati code chart.</summary>
		// Token: 0x040029AF RID: 10671
		Gujarati = 2097152L,
		/// <summary>The Oriya code chart.</summary>
		// Token: 0x040029B0 RID: 10672
		Oriya = 4194304L,
		/// <summary>The Tamil code chart.</summary>
		// Token: 0x040029B1 RID: 10673
		Tamil = 8388608L,
		/// <summary>The Telugu code chart.</summary>
		// Token: 0x040029B2 RID: 10674
		Telugu = 16777216L,
		/// <summary>The Kannada code chart.</summary>
		// Token: 0x040029B3 RID: 10675
		Kannada = 33554432L,
		/// <summary>The Malayalam code chart.</summary>
		// Token: 0x040029B4 RID: 10676
		Malayalam = 67108864L,
		/// <summary>The Sinhala code chart.</summary>
		// Token: 0x040029B5 RID: 10677
		Sinhala = 134217728L,
		/// <summary>The Thai code chart.</summary>
		// Token: 0x040029B6 RID: 10678
		Thai = 268435456L,
		/// <summary>The Lao code chart.</summary>
		// Token: 0x040029B7 RID: 10679
		Lao = 536870912L,
		/// <summary>The Tibetan code table.</summary>
		// Token: 0x040029B8 RID: 10680
		Tibetan = 1073741824L,
		/// <summary>The code charts that are marked as safe on initialization.</summary>
		// Token: 0x040029B9 RID: 10681
		Default = 127L
	}
}
