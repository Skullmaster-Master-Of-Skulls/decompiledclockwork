using System;

namespace System.Web.Security.AntiXss
{
	/// <summary>Specifies values for the upper region of the UTF-8 Unicode code charts, from UA8E0 to UFFFD.</summary>
	// Token: 0x02000616 RID: 1558
	[Flags]
	public enum UpperCodeCharts
	{
		/// <summary>None of the UTF-8 Unicode code charts from the upper region are marked as safe.</summary>
		// Token: 0x04002A1E RID: 10782
		None = 0,
		/// <summary>The Devanagari Extended code chart.</summary>
		// Token: 0x04002A1F RID: 10783
		DevanagariExtended = 1,
		/// <summary>The Kayah Li code chart.</summary>
		// Token: 0x04002A20 RID: 10784
		KayahLi = 2,
		/// <summary>The Rejang code chart.</summary>
		// Token: 0x04002A21 RID: 10785
		Rejang = 4,
		/// <summary>The Hangul Jamo Extended-A code chart.</summary>
		// Token: 0x04002A22 RID: 10786
		HangulJamoExtendedA = 8,
		/// <summary>The Javanese code chart.</summary>
		// Token: 0x04002A23 RID: 10787
		Javanese = 16,
		/// <summary>The Cham code chart.</summary>
		// Token: 0x04002A24 RID: 10788
		Cham = 32,
		/// <summary>The Myanmar Extended-A code chart.</summary>
		// Token: 0x04002A25 RID: 10789
		MyanmarExtendedA = 64,
		/// <summary>The Tai Viet code chart.</summary>
		// Token: 0x04002A26 RID: 10790
		TaiViet = 128,
		/// <summary>The Meetei Mayek code chart.</summary>
		// Token: 0x04002A27 RID: 10791
		MeeteiMayek = 256,
		/// <summary>The Hangul Syllables code chart.</summary>
		// Token: 0x04002A28 RID: 10792
		HangulSyllables = 512,
		/// <summary>The Hangul Jamo Extended-B code chart.</summary>
		// Token: 0x04002A29 RID: 10793
		HangulJamoExtendedB = 1024,
		/// <summary>The CJK Compatibility Ideographs code chart.</summary>
		// Token: 0x04002A2A RID: 10794
		CjkCompatibilityIdeographs = 2048,
		/// <summary>The Alphabetic Presentation Forms code chart.</summary>
		// Token: 0x04002A2B RID: 10795
		AlphabeticPresentationForms = 4096,
		/// <summary>The Arabic Presentation Forms-A code chart.</summary>
		// Token: 0x04002A2C RID: 10796
		ArabicPresentationFormsA = 8192,
		/// <summary>The Variation Selectors code chart.</summary>
		// Token: 0x04002A2D RID: 10797
		VariationSelectors = 16384,
		/// <summary>The Vertical Forms code chart.</summary>
		// Token: 0x04002A2E RID: 10798
		VerticalForms = 32768,
		/// <summary>The Combining Half Marks code chart.</summary>
		// Token: 0x04002A2F RID: 10799
		CombiningHalfMarks = 65536,
		/// <summary>The CJK Compatibility Forms code chart.</summary>
		// Token: 0x04002A30 RID: 10800
		CjkCompatibilityForms = 131072,
		/// <summary>The Small Form Variants code chart.</summary>
		// Token: 0x04002A31 RID: 10801
		SmallFormVariants = 262144,
		/// <summary>The Arabic Presentation Forms-B code chart.</summary>
		// Token: 0x04002A32 RID: 10802
		ArabicPresentationFormsB = 524288,
		/// <summary>The Halfwidth and Fullwidth Forms code chart</summary>
		// Token: 0x04002A33 RID: 10803
		HalfWidthAndFullWidthForms = 1048576,
		/// <summary>The Specials code chart.</summary>
		// Token: 0x04002A34 RID: 10804
		Specials = 2097152
	}
}
