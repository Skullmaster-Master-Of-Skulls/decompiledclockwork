using System;
using System.Collections;
using System.Linq;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x02000621 RID: 1569
	internal static class Upper
	{
		// Token: 0x06004E81 RID: 20097 RVA: 0x001117FA File Offset: 0x0010F9FA
		public static bool IsFlagSet(UpperCodeCharts flags, UpperCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > UpperCodeCharts.None;
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x00111802 File Offset: 0x0010FA02
		public static IEnumerable DevanagariExtended()
		{
			return CodeChartHelper.GetRange(43232, 43259);
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x00111813 File Offset: 0x0010FA13
		public static IEnumerable KayahLi()
		{
			return CodeChartHelper.GetRange(43264, 43311);
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x00111824 File Offset: 0x0010FA24
		public static IEnumerable Rejang()
		{
			return CodeChartHelper.GetRange(43312, 43347).Concat<int>(new int[] { 43359 });
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x00111848 File Offset: 0x0010FA48
		public static IEnumerable HangulJamoExtendedA()
		{
			return CodeChartHelper.GetRange(43360, 43388);
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x00111859 File Offset: 0x0010FA59
		public static IEnumerable Javanese()
		{
			return CodeChartHelper.GetRange(43392, 43487, (int i) => i == 43470 || (i >= 43482 && i <= 43485));
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x00111889 File Offset: 0x0010FA89
		public static IEnumerable Cham()
		{
			return CodeChartHelper.GetRange(43520, 43615, (int i) => (i >= 43575 && i <= 43583) || i == 43598 || i == 43599 || i == 43610 || i == 43611);
		}

		// Token: 0x06004E88 RID: 20104 RVA: 0x001118B9 File Offset: 0x0010FAB9
		public static IEnumerable MyanmarExtendedA()
		{
			return CodeChartHelper.GetRange(43616, 43643);
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x001118CA File Offset: 0x0010FACA
		public static IEnumerable TaiViet()
		{
			return CodeChartHelper.GetRange(43648, 43714).Concat<int>(CodeChartHelper.GetRange(43739, 43743));
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x001118EF File Offset: 0x0010FAEF
		public static IEnumerable MeeteiMayek()
		{
			return CodeChartHelper.GetRange(43968, 44025, (int i) => i == 44014 || i == 44015);
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x0011191F File Offset: 0x0010FB1F
		public static IEnumerable HangulSyllables()
		{
			return CodeChartHelper.GetRange(44032, 55203);
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x00111930 File Offset: 0x0010FB30
		public static IEnumerable HangulJamoExtendedB()
		{
			return CodeChartHelper.GetRange(55216, 55291, (int i) => i == 55239 || i == 55240 || i == 55241 || i == 55242);
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x00111960 File Offset: 0x0010FB60
		public static IEnumerable CjkCompatibilityIdeographs()
		{
			return CodeChartHelper.GetRange(63744, 64217, (int i) => i == 64046 || i == 64047 || i == 64110 || i == 64111);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x00111990 File Offset: 0x0010FB90
		public static IEnumerable AlphabeticPresentationForms()
		{
			return CodeChartHelper.GetRange(64256, 64335, (int i) => (i >= 64263 && i <= 64274) || (i >= 64280 && i <= 64284) || i == 64311 || i == 64317 || i == 64319 || i == 64322 || i == 64325);
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x001119C0 File Offset: 0x0010FBC0
		public static IEnumerable ArabicPresentationFormsA()
		{
			return CodeChartHelper.GetRange(64336, 65021, (int i) => (i >= 64434 && i <= 64466) || (i >= 64832 && i <= 64847) || i == 64912 || i == 64913 || (i >= 64968 && i <= 65007));
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x001119F0 File Offset: 0x0010FBF0
		public static IEnumerable VariationSelectors()
		{
			return CodeChartHelper.GetRange(65024, 65039);
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x00111A01 File Offset: 0x0010FC01
		public static IEnumerable VerticalForms()
		{
			return CodeChartHelper.GetRange(65040, 65049);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x00111A12 File Offset: 0x0010FC12
		public static IEnumerable CombiningHalfMarks()
		{
			return CodeChartHelper.GetRange(65056, 65062);
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x00111A23 File Offset: 0x0010FC23
		public static IEnumerable CjkCompatibilityForms()
		{
			return CodeChartHelper.GetRange(65072, 65103);
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x00111A34 File Offset: 0x0010FC34
		public static IEnumerable SmallFormVariants()
		{
			return CodeChartHelper.GetRange(65104, 65131, (int i) => i == 65107 || i == 65127);
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x00111A64 File Offset: 0x0010FC64
		public static IEnumerable ArabicPresentationFormsB()
		{
			return CodeChartHelper.GetRange(65136, 65276, (int i) => i == 65141);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x00111A94 File Offset: 0x0010FC94
		public static IEnumerable HalfWidthAndFullWidthForms()
		{
			return CodeChartHelper.GetRange(65281, 65518, (int i) => i == 65471 || i == 65472 || i == 65473 || i == 65480 || i == 65481 || i == 65488 || i == 65489 || i == 65496 || i == 65497 || i == 65501 || i == 65502 || i == 65503 || i == 65511);
		}

		// Token: 0x06004E97 RID: 20119 RVA: 0x00111AC4 File Offset: 0x0010FCC4
		public static IEnumerable Specials()
		{
			return CodeChartHelper.GetRange(65529, 65533);
		}
	}
}
