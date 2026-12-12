using System;

namespace System.Web.Security.AntiXss
{
	/// <summary>Specifies values for the middle region of the UTF-8 Unicode code charts, from U1F00 to U2DDF.</summary>
	// Token: 0x02000614 RID: 1556
	[Flags]
	public enum MidCodeCharts : long
	{
		/// <summary>None of the UTF-8 Unicode code charts from the middle region are marked as safe.</summary>
		// Token: 0x040029DC RID: 10716
		None = 0L,
		/// <summary>The Greek Extended code chart.</summary>
		// Token: 0x040029DD RID: 10717
		GreekExtended = 1L,
		/// <summary>The General Punctuation code chart.</summary>
		// Token: 0x040029DE RID: 10718
		GeneralPunctuation = 2L,
		/// <summary>The Superscripts and Subscripts code chart.</summary>
		// Token: 0x040029DF RID: 10719
		SuperscriptsAndSubscripts = 4L,
		/// <summary>The Currency Symbols code chart.</summary>
		// Token: 0x040029E0 RID: 10720
		CurrencySymbols = 8L,
		/// <summary>The Combining Diacritical Marks for Symbols code chart.</summary>
		// Token: 0x040029E1 RID: 10721
		CombiningDiacriticalMarksForSymbols = 16L,
		/// <summary>The Letterlike Symbols code chart.</summary>
		// Token: 0x040029E2 RID: 10722
		LetterlikeSymbols = 32L,
		/// <summary>The Number Forms code chart.</summary>
		// Token: 0x040029E3 RID: 10723
		NumberForms = 64L,
		/// <summary>The Arrows code chart.</summary>
		// Token: 0x040029E4 RID: 10724
		Arrows = 128L,
		/// <summary>The Mathematical Operators code chart.</summary>
		// Token: 0x040029E5 RID: 10725
		MathematicalOperators = 256L,
		/// <summary>The Miscellaneous Technical code chart.</summary>
		// Token: 0x040029E6 RID: 10726
		MiscellaneousTechnical = 512L,
		/// <summary>The Control Pictures code chart.</summary>
		// Token: 0x040029E7 RID: 10727
		ControlPictures = 1024L,
		/// <summary>The Optical Character Recognition code chart.</summary>
		// Token: 0x040029E8 RID: 10728
		OpticalCharacterRecognition = 2048L,
		/// <summary>The Enclosed Alphanumerics code chart.</summary>
		// Token: 0x040029E9 RID: 10729
		EnclosedAlphanumerics = 4096L,
		/// <summary>The Box Drawing code chart.</summary>
		// Token: 0x040029EA RID: 10730
		BoxDrawing = 8192L,
		/// <summary>The Block Elements code chart.</summary>
		// Token: 0x040029EB RID: 10731
		BlockElements = 16384L,
		/// <summary>The Geometric Shapes code chart.</summary>
		// Token: 0x040029EC RID: 10732
		GeometricShapes = 32768L,
		/// <summary>The Miscellaneous Symbols code chart.</summary>
		// Token: 0x040029ED RID: 10733
		MiscellaneousSymbols = 65536L,
		/// <summary>The Dingbats code chart.</summary>
		// Token: 0x040029EE RID: 10734
		Dingbats = 131072L,
		/// <summary>The Miscellaneous Mathematical Symbols-A code chart.</summary>
		// Token: 0x040029EF RID: 10735
		MiscellaneousMathematicalSymbolsA = 262144L,
		/// <summary>The Supplemental Arrows-A code chart.</summary>
		// Token: 0x040029F0 RID: 10736
		SupplementalArrowsA = 524288L,
		/// <summary>The Braille Patterns code chart.</summary>
		// Token: 0x040029F1 RID: 10737
		BraillePatterns = 1048576L,
		/// <summary>The Supplemental Arrows-B code chart.</summary>
		// Token: 0x040029F2 RID: 10738
		SupplementalArrowsB = 2097152L,
		/// <summary>The Miscellaneous Mathematical Symbols-B code chart.</summary>
		// Token: 0x040029F3 RID: 10739
		MiscellaneousMathematicalSymbolsB = 4194304L,
		/// <summary>The Supplemental Mathematical Operators code chart.</summary>
		// Token: 0x040029F4 RID: 10740
		SupplementalMathematicalOperators = 8388608L,
		/// <summary>The Miscellaneous Symbols and Arrows code chart.</summary>
		// Token: 0x040029F5 RID: 10741
		MiscellaneousSymbolsAndArrows = 16777216L,
		/// <summary>The Glagolitic code chart.</summary>
		// Token: 0x040029F6 RID: 10742
		Glagolitic = 33554432L,
		/// <summary>The Latin Extended-C code chart.</summary>
		// Token: 0x040029F7 RID: 10743
		LatinExtendedC = 67108864L,
		/// <summary>The Coptic code chart.</summary>
		// Token: 0x040029F8 RID: 10744
		Coptic = 134217728L,
		/// <summary>The Georgian Supplement code chart.</summary>
		// Token: 0x040029F9 RID: 10745
		GeorgianSupplement = 268435456L,
		/// <summary>The Tifinagh code chart.</summary>
		// Token: 0x040029FA RID: 10746
		Tifinagh = 536870912L,
		/// <summary>The Ethiopic Extended code chart.</summary>
		// Token: 0x040029FB RID: 10747
		EthiopicExtended = 16384L
	}
}
