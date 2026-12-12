using System;
using System.Collections;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x02000620 RID: 1568
	internal static class Middle
	{
		// Token: 0x06004E61 RID: 20065 RVA: 0x00110C38 File Offset: 0x0010EE38
		public static bool IsFlagSet(MidCodeCharts flags, MidCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > MidCodeCharts.None;
		}

		// Token: 0x06004E62 RID: 20066 RVA: 0x00111496 File Offset: 0x0010F696
		public static IEnumerable GreekExtended()
		{
			return CodeChartHelper.GetRange(7936, 8190, (int i) => i == 7958 || i == 7959 || i == 7966 || i == 7967 || i == 8006 || i == 8007 || i == 8014 || i == 8015 || i == 8024 || i == 8026 || i == 8028 || i == 8030 || i == 8062 || i == 8063 || i == 8117 || i == 8133 || i == 8148 || i == 8149 || i == 8156 || i == 8176 || i == 8177 || i == 8181);
		}

		// Token: 0x06004E63 RID: 20067 RVA: 0x001114C6 File Offset: 0x0010F6C6
		public static IEnumerable GeneralPunctuation()
		{
			return CodeChartHelper.GetRange(8192, 8303, (int i) => i >= 8293 && i <= 8297);
		}

		// Token: 0x06004E64 RID: 20068 RVA: 0x001114F6 File Offset: 0x0010F6F6
		public static IEnumerable SuperscriptsAndSubscripts()
		{
			return CodeChartHelper.GetRange(8304, 8340, (int i) => i == 8306 || i == 8307 || i == 8335);
		}

		// Token: 0x06004E65 RID: 20069 RVA: 0x00111526 File Offset: 0x0010F726
		public static IEnumerable CurrencySymbols()
		{
			return CodeChartHelper.GetRange(8352, 8376);
		}

		// Token: 0x06004E66 RID: 20070 RVA: 0x00111537 File Offset: 0x0010F737
		public static IEnumerable CombiningDiacriticalMarksForSymbols()
		{
			return CodeChartHelper.GetRange(8400, 8432);
		}

		// Token: 0x06004E67 RID: 20071 RVA: 0x00111548 File Offset: 0x0010F748
		public static IEnumerable LetterlikeSymbols()
		{
			return CodeChartHelper.GetRange(8448, 8527);
		}

		// Token: 0x06004E68 RID: 20072 RVA: 0x00111559 File Offset: 0x0010F759
		public static IEnumerable NumberForms()
		{
			return CodeChartHelper.GetRange(8528, 8585);
		}

		// Token: 0x06004E69 RID: 20073 RVA: 0x0011156A File Offset: 0x0010F76A
		public static IEnumerable Arrows()
		{
			return CodeChartHelper.GetRange(8592, 8703);
		}

		// Token: 0x06004E6A RID: 20074 RVA: 0x0011157B File Offset: 0x0010F77B
		public static IEnumerable MathematicalOperators()
		{
			return CodeChartHelper.GetRange(8704, 8959);
		}

		// Token: 0x06004E6B RID: 20075 RVA: 0x0011158C File Offset: 0x0010F78C
		public static IEnumerable MiscellaneousTechnical()
		{
			return CodeChartHelper.GetRange(8960, 9192);
		}

		// Token: 0x06004E6C RID: 20076 RVA: 0x0011159D File Offset: 0x0010F79D
		public static IEnumerable ControlPictures()
		{
			return CodeChartHelper.GetRange(9216, 9254);
		}

		// Token: 0x06004E6D RID: 20077 RVA: 0x001115AE File Offset: 0x0010F7AE
		public static IEnumerable OpticalCharacterRecognition()
		{
			return CodeChartHelper.GetRange(9280, 9290);
		}

		// Token: 0x06004E6E RID: 20078 RVA: 0x001115BF File Offset: 0x0010F7BF
		public static IEnumerable EnclosedAlphanumerics()
		{
			return CodeChartHelper.GetRange(9312, 9471);
		}

		// Token: 0x06004E6F RID: 20079 RVA: 0x001115D0 File Offset: 0x0010F7D0
		public static IEnumerable BoxDrawing()
		{
			return CodeChartHelper.GetRange(9472, 9599);
		}

		// Token: 0x06004E70 RID: 20080 RVA: 0x001115E1 File Offset: 0x0010F7E1
		public static IEnumerable BlockElements()
		{
			return CodeChartHelper.GetRange(9600, 9631);
		}

		// Token: 0x06004E71 RID: 20081 RVA: 0x001115F2 File Offset: 0x0010F7F2
		public static IEnumerable GeometricShapes()
		{
			return CodeChartHelper.GetRange(9632, 9727);
		}

		// Token: 0x06004E72 RID: 20082 RVA: 0x00111603 File Offset: 0x0010F803
		public static IEnumerable MiscellaneousSymbols()
		{
			return CodeChartHelper.GetRange(9728, 9983, (int i) => i == 9934 || i == 9954 || (i >= 9956 && i <= 9959));
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x00111633 File Offset: 0x0010F833
		public static IEnumerable Dingbats()
		{
			return CodeChartHelper.GetRange(9985, 10174, (int i) => i == 9989 || i == 9994 || i == 9995 || i == 10024 || i == 10060 || i == 10062 || i == 10067 || i == 10068 || i == 10069 || i == 10079 || i == 10080 || i == 10133 || i == 10134 || i == 10135 || i == 10160);
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x00111663 File Offset: 0x0010F863
		public static IEnumerable MiscellaneousMathematicalSymbolsA()
		{
			return CodeChartHelper.GetRange(10176, 10223, (int i) => i == 10187 || i == 10189 || i == 10190 || i == 10191);
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x00111693 File Offset: 0x0010F893
		public static IEnumerable SupplementalArrowsA()
		{
			return CodeChartHelper.GetRange(10224, 10239);
		}

		// Token: 0x06004E76 RID: 20086 RVA: 0x001116A4 File Offset: 0x0010F8A4
		public static IEnumerable BraillePatterns()
		{
			return CodeChartHelper.GetRange(10240, 10495);
		}

		// Token: 0x06004E77 RID: 20087 RVA: 0x001116B5 File Offset: 0x0010F8B5
		public static IEnumerable SupplementalArrowsB()
		{
			return CodeChartHelper.GetRange(10496, 10623);
		}

		// Token: 0x06004E78 RID: 20088 RVA: 0x001116C6 File Offset: 0x0010F8C6
		public static IEnumerable MiscellaneousMathematicalSymbolsB()
		{
			return CodeChartHelper.GetRange(10624, 10751);
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x001116D7 File Offset: 0x0010F8D7
		public static IEnumerable SupplementalMathematicalOperators()
		{
			return CodeChartHelper.GetRange(10752, 11007);
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x001116E8 File Offset: 0x0010F8E8
		public static IEnumerable MiscellaneousSymbolsAndArrows()
		{
			return CodeChartHelper.GetRange(11008, 11097, (int i) => i == 11085 || i == 11086 || i == 11087);
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x00111718 File Offset: 0x0010F918
		public static IEnumerable Glagolitic()
		{
			return CodeChartHelper.GetRange(11264, 11358, (int i) => i == 11311);
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x00111748 File Offset: 0x0010F948
		public static IEnumerable LatinExtendedC()
		{
			return CodeChartHelper.GetRange(11360, 11391);
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x00111759 File Offset: 0x0010F959
		public static IEnumerable Coptic()
		{
			return CodeChartHelper.GetRange(11392, 11519, (int i) => i >= 11506 && i <= 11512);
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x00111789 File Offset: 0x0010F989
		public static IEnumerable GeorgianSupplement()
		{
			return CodeChartHelper.GetRange(11520, 11557);
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x0011179A File Offset: 0x0010F99A
		public static IEnumerable Tifinagh()
		{
			return CodeChartHelper.GetRange(11568, 11631, (int i) => i >= 11622 && i <= 11630);
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x001117CA File Offset: 0x0010F9CA
		public static IEnumerable EthiopicExtended()
		{
			return CodeChartHelper.GetRange(11648, 11742, (int i) => (i >= 11671 && i <= 11679) || i == 11687 || i == 11695 || i == 11703 || i == 11711 || i == 11719 || i == 11727 || i == 11735 || i == 11743);
		}
	}
}
