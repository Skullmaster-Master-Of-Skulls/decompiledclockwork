using System;
using System.Collections;
using System.Linq;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x02000622 RID: 1570
	internal static class UpperMiddle
	{
		// Token: 0x06004E98 RID: 20120 RVA: 0x00110C38 File Offset: 0x0010EE38
		public static bool IsFlagSet(UpperMidCodeCharts flags, UpperMidCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > UpperMidCodeCharts.None;
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x00111AD5 File Offset: 0x0010FCD5
		public static IEnumerable CyrillicExtendedA()
		{
			return CodeChartHelper.GetRange(11744, 11775);
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x00111AE6 File Offset: 0x0010FCE6
		public static IEnumerable SupplementalPunctuation()
		{
			return CodeChartHelper.GetRange(11776, 11825);
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x00111AF7 File Offset: 0x0010FCF7
		public static IEnumerable CjkRadicalsSupplement()
		{
			return CodeChartHelper.GetRange(11904, 12019, (int i) => i == 11930);
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x00111B27 File Offset: 0x0010FD27
		public static IEnumerable KangxiRadicals()
		{
			return CodeChartHelper.GetRange(12032, 12245);
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x00111B38 File Offset: 0x0010FD38
		public static IEnumerable IdeographicDescriptionCharacters()
		{
			return CodeChartHelper.GetRange(12272, 12283);
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x00111B49 File Offset: 0x0010FD49
		public static IEnumerable CjkSymbolsAndPunctuation()
		{
			return CodeChartHelper.GetRange(12288, 12351);
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x00111B5A File Offset: 0x0010FD5A
		public static IEnumerable Hiragana()
		{
			return CodeChartHelper.GetRange(12353, 12447, (int i) => i == 12439 || i == 12440);
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x00111B8A File Offset: 0x0010FD8A
		public static IEnumerable Katakana()
		{
			return CodeChartHelper.GetRange(12448, 12543);
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x00111B9B File Offset: 0x0010FD9B
		public static IEnumerable Bopomofo()
		{
			return CodeChartHelper.GetRange(12549, 12589);
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00111BAC File Offset: 0x0010FDAC
		public static IEnumerable HangulCompatibilityJamo()
		{
			return CodeChartHelper.GetRange(12593, 12686);
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00111BBD File Offset: 0x0010FDBD
		public static IEnumerable Kanbun()
		{
			return CodeChartHelper.GetRange(12688, 12703);
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x00111BCE File Offset: 0x0010FDCE
		public static IEnumerable BopomofoExtended()
		{
			return CodeChartHelper.GetRange(12704, 12727);
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x00111BDF File Offset: 0x0010FDDF
		public static IEnumerable CjkStrokes()
		{
			return CodeChartHelper.GetRange(12736, 12771);
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x00111BF0 File Offset: 0x0010FDF0
		public static IEnumerable KatakanaPhoneticExtensions()
		{
			return CodeChartHelper.GetRange(12784, 12799);
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x00111C01 File Offset: 0x0010FE01
		public static IEnumerable EnclosedCjkLettersAndMonths()
		{
			return CodeChartHelper.GetRange(12800, 13054, (int i) => i == 12831);
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x00111C31 File Offset: 0x0010FE31
		public static IEnumerable CjkCompatibility()
		{
			return CodeChartHelper.GetRange(13056, 13311);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x00111C42 File Offset: 0x0010FE42
		public static IEnumerable CjkUnifiedIdeographsExtensionA()
		{
			return CodeChartHelper.GetRange(13312, 19893);
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x00111C53 File Offset: 0x0010FE53
		public static IEnumerable YijingHexagramSymbols()
		{
			return CodeChartHelper.GetRange(19904, 19967);
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x00111C64 File Offset: 0x0010FE64
		public static IEnumerable CjkUnifiedIdeographs()
		{
			return CodeChartHelper.GetRange(19968, 40907);
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x00111C75 File Offset: 0x0010FE75
		public static IEnumerable YiSyllables()
		{
			return CodeChartHelper.GetRange(40960, 42124);
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x00111C86 File Offset: 0x0010FE86
		public static IEnumerable YiRadicals()
		{
			return CodeChartHelper.GetRange(42128, 42182);
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x00111C97 File Offset: 0x0010FE97
		public static IEnumerable Lisu()
		{
			return CodeChartHelper.GetRange(42192, 42239);
		}

		// Token: 0x06004EAF RID: 20143 RVA: 0x00111CA8 File Offset: 0x0010FEA8
		public static IEnumerable Vai()
		{
			return CodeChartHelper.GetRange(42240, 42539);
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x00111CB9 File Offset: 0x0010FEB9
		public static IEnumerable CyrillicExtendedB()
		{
			return CodeChartHelper.GetRange(42560, 42647, (int i) => i == 42592 || i == 42593 || (i >= 42612 && i <= 42619));
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x00111CE9 File Offset: 0x0010FEE9
		public static IEnumerable Bamum()
		{
			return CodeChartHelper.GetRange(42656, 42743);
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x00111CFA File Offset: 0x0010FEFA
		public static IEnumerable ModifierToneLetters()
		{
			return CodeChartHelper.GetRange(42752, 42783);
		}

		// Token: 0x06004EB3 RID: 20147 RVA: 0x00111D0B File Offset: 0x0010FF0B
		public static IEnumerable LatinExtendedD()
		{
			return CodeChartHelper.GetRange(42784, 42892).Concat<int>(CodeChartHelper.GetRange(43003, 43007));
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x00111D30 File Offset: 0x0010FF30
		public static IEnumerable SylotiNagri()
		{
			return CodeChartHelper.GetRange(43008, 43051);
		}

		// Token: 0x06004EB5 RID: 20149 RVA: 0x00111D41 File Offset: 0x0010FF41
		public static IEnumerable CommonIndicNumberForms()
		{
			return CodeChartHelper.GetRange(43056, 43065);
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x00111D52 File Offset: 0x0010FF52
		public static IEnumerable Phagspa()
		{
			return CodeChartHelper.GetRange(43072, 43127);
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x00111D63 File Offset: 0x0010FF63
		public static IEnumerable Saurashtra()
		{
			return CodeChartHelper.GetRange(43136, 43225, (int i) => i >= 43205 && i <= 43213);
		}
	}
}
