using System;

namespace System.Web.Security.AntiXss
{
	/// <summary>Specifies values for the lower-middle region of the UTF-8 Unicode code charts, from U1000 to U1EFF.</summary>
	// Token: 0x02000613 RID: 1555
	[Flags]
	public enum LowerMidCodeCharts : long
	{
		/// <summary>None of the UTF-8 Unicode code charts from the lower-middle region are marked as safe.</summary>
		// Token: 0x040029BB RID: 10683
		None = 0L,
		/// <summary>The Myanmar code chart.</summary>
		// Token: 0x040029BC RID: 10684
		Myanmar = 1L,
		/// <summary>The Georgian code chart.</summary>
		// Token: 0x040029BD RID: 10685
		Georgian = 2L,
		/// <summary>The Hangul Jamo code chart</summary>
		// Token: 0x040029BE RID: 10686
		HangulJamo = 4L,
		/// <summary>The Ethiopic code chart.</summary>
		// Token: 0x040029BF RID: 10687
		Ethiopic = 8L,
		/// <summary>The Ethiopic Supplement code chart.</summary>
		// Token: 0x040029C0 RID: 10688
		EthiopicSupplement = 16L,
		/// <summary>The Cherokee code chart.</summary>
		// Token: 0x040029C1 RID: 10689
		Cherokee = 32L,
		/// <summary>The Unified Canadian Aboriginal Syllabics code chart.</summary>
		// Token: 0x040029C2 RID: 10690
		UnifiedCanadianAboriginalSyllabics = 64L,
		/// <summary>The Ogham code chart.</summary>
		// Token: 0x040029C3 RID: 10691
		Ogham = 128L,
		/// <summary>The Runic code chart.</summary>
		// Token: 0x040029C4 RID: 10692
		Runic = 256L,
		/// <summary>The Tagalog code chart.</summary>
		// Token: 0x040029C5 RID: 10693
		Tagalog = 512L,
		/// <summary>The Hanunoo code chart.</summary>
		// Token: 0x040029C6 RID: 10694
		Hanunoo = 1024L,
		/// <summary>The Buhid code chart</summary>
		// Token: 0x040029C7 RID: 10695
		Buhid = 2048L,
		/// <summary>The Tagbanwa code chart.</summary>
		// Token: 0x040029C8 RID: 10696
		Tagbanwa = 4096L,
		/// <summary>The Khmer code chart.</summary>
		// Token: 0x040029C9 RID: 10697
		Khmer = 8192L,
		/// <summary>The Mongolian code chart.</summary>
		// Token: 0x040029CA RID: 10698
		Mongolian = 16384L,
		/// <summary>The Unified Canadian Aboriginal Syllabics Extended code chart.</summary>
		// Token: 0x040029CB RID: 10699
		UnifiedCanadianAboriginalSyllabicsExtended = 32768L,
		/// <summary>The Limbu code chart.</summary>
		// Token: 0x040029CC RID: 10700
		Limbu = 65536L,
		/// <summary>The Tai Le code chart.</summary>
		// Token: 0x040029CD RID: 10701
		TaiLe = 131072L,
		/// <summary>The New Tai Lue code chart.</summary>
		// Token: 0x040029CE RID: 10702
		NewTaiLue = 262144L,
		/// <summary>The Khmer Symbols code chart.</summary>
		// Token: 0x040029CF RID: 10703
		KhmerSymbols = 524288L,
		/// <summary>The Buginese code chart</summary>
		// Token: 0x040029D0 RID: 10704
		Buginese = 1048576L,
		/// <summary>The Tai Tham code chart.</summary>
		// Token: 0x040029D1 RID: 10705
		TaiTham = 2097152L,
		/// <summary>The Balinese code chart.</summary>
		// Token: 0x040029D2 RID: 10706
		Balinese = 4194304L,
		/// <summary>The Sudanese code chart.</summary>
		// Token: 0x040029D3 RID: 10707
		Sudanese = 8388608L,
		/// <summary>The Lepcha code chart.</summary>
		// Token: 0x040029D4 RID: 10708
		Lepcha = 16777216L,
		/// <summary>The Ol Chiki code chart.</summary>
		// Token: 0x040029D5 RID: 10709
		OlChiki = 33554432L,
		/// <summary>The Vedic Extensions code chart.</summary>
		// Token: 0x040029D6 RID: 10710
		VedicExtensions = 67108864L,
		/// <summary>The Phonetic Extensions code chart.</summary>
		// Token: 0x040029D7 RID: 10711
		PhoneticExtensions = 134217728L,
		/// <summary>The Phonetic Extensions Supplement code chart.</summary>
		// Token: 0x040029D8 RID: 10712
		PhoneticExtensionsSupplement = 268435456L,
		/// <summary>The Combining Diacritical Marks Supplement code chart.</summary>
		// Token: 0x040029D9 RID: 10713
		CombiningDiacriticalMarksSupplement = 536870912L,
		/// <summary>The Latin Extended Additional code chart.</summary>
		// Token: 0x040029DA RID: 10714
		LatinExtendedAdditional = 1073741824L
	}
}
