using System;
using System.Collections;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x0200061F RID: 1567
	internal static class LowerMiddle
	{
		// Token: 0x06004E41 RID: 20033 RVA: 0x00110C38 File Offset: 0x0010EE38
		public static bool IsFlagSet(LowerMidCodeCharts flags, LowerMidCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > LowerMidCodeCharts.None;
		}

		// Token: 0x06004E42 RID: 20034 RVA: 0x001110B6 File Offset: 0x0010F2B6
		public static IEnumerable Myanmar()
		{
			return CodeChartHelper.GetRange(4096, 4255);
		}

		// Token: 0x06004E43 RID: 20035 RVA: 0x001110C7 File Offset: 0x0010F2C7
		public static IEnumerable Georgian()
		{
			return CodeChartHelper.GetRange(4256, 4348, (int i) => i >= 4294 && i <= 4303);
		}

		// Token: 0x06004E44 RID: 20036 RVA: 0x001110F7 File Offset: 0x0010F2F7
		public static IEnumerable HangulJamo()
		{
			return CodeChartHelper.GetRange(4352, 4607);
		}

		// Token: 0x06004E45 RID: 20037 RVA: 0x00111108 File Offset: 0x0010F308
		public static IEnumerable Ethiopic()
		{
			return CodeChartHelper.GetRange(4608, 4988, (int i) => i == 4681 || i == 4686 || i == 4687 || i == 4695 || i == 4697 || i == 4702 || i == 4703 || i == 4745 || i == 4750 || i == 4751 || i == 4785 || i == 4790 || i == 4791 || i == 4799 || i == 4801 || i == 4806 || i == 4807 || i == 4823 || i == 4881 || i == 4886 || i == 4887 || (i >= 4955 && i <= 4958));
		}

		// Token: 0x06004E46 RID: 20038 RVA: 0x00111138 File Offset: 0x0010F338
		public static IEnumerable EthiopicSupplement()
		{
			return CodeChartHelper.GetRange(4992, 5017);
		}

		// Token: 0x06004E47 RID: 20039 RVA: 0x00111149 File Offset: 0x0010F349
		public static IEnumerable Cherokee()
		{
			return CodeChartHelper.GetRange(5024, 5108);
		}

		// Token: 0x06004E48 RID: 20040 RVA: 0x0011115A File Offset: 0x0010F35A
		public static IEnumerable UnifiedCanadianAboriginalSyllabics()
		{
			return CodeChartHelper.GetRange(5120, 5759);
		}

		// Token: 0x06004E49 RID: 20041 RVA: 0x0011116B File Offset: 0x0010F36B
		public static IEnumerable Ogham()
		{
			return CodeChartHelper.GetRange(5760, 5788);
		}

		// Token: 0x06004E4A RID: 20042 RVA: 0x0011117C File Offset: 0x0010F37C
		public static IEnumerable Runic()
		{
			return CodeChartHelper.GetRange(5792, 5872);
		}

		// Token: 0x06004E4B RID: 20043 RVA: 0x0011118D File Offset: 0x0010F38D
		public static IEnumerable Tagalog()
		{
			return CodeChartHelper.GetRange(5888, 5908, (int i) => i == 5901);
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x001111BD File Offset: 0x0010F3BD
		public static IEnumerable Hanunoo()
		{
			return CodeChartHelper.GetRange(5920, 5942);
		}

		// Token: 0x06004E4D RID: 20045 RVA: 0x001111CE File Offset: 0x0010F3CE
		public static IEnumerable Buhid()
		{
			return CodeChartHelper.GetRange(5952, 5971);
		}

		// Token: 0x06004E4E RID: 20046 RVA: 0x001111DF File Offset: 0x0010F3DF
		public static IEnumerable Tagbanwa()
		{
			return CodeChartHelper.GetRange(5984, 6003, (int i) => i == 5997 || i == 6001);
		}

		// Token: 0x06004E4F RID: 20047 RVA: 0x0011120F File Offset: 0x0010F40F
		public static IEnumerable Khmer()
		{
			return CodeChartHelper.GetRange(6016, 6137, (int i) => i == 6110 || i == 6111 || (i >= 6122 && i <= 6127));
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x0011123F File Offset: 0x0010F43F
		public static IEnumerable Mongolian()
		{
			return CodeChartHelper.GetRange(6144, 6314, (int i) => i == 6159 || (i >= 6170 && i <= 6175) || (i >= 6264 && i <= 6271));
		}

		// Token: 0x06004E51 RID: 20049 RVA: 0x0011126F File Offset: 0x0010F46F
		public static IEnumerable UnifiedCanadianAboriginalSyllabicsExtended()
		{
			return CodeChartHelper.GetRange(6320, 6389);
		}

		// Token: 0x06004E52 RID: 20050 RVA: 0x00111280 File Offset: 0x0010F480
		public static IEnumerable Limbu()
		{
			return CodeChartHelper.GetRange(6400, 6479, (int i) => i == 6429 || i == 6430 || i == 6431 || (i >= 6444 && i <= 6447) || (i >= 6460 && i <= 6463) || i == 6465 || i == 6466 || i == 6467);
		}

		// Token: 0x06004E53 RID: 20051 RVA: 0x001112B0 File Offset: 0x0010F4B0
		public static IEnumerable TaiLe()
		{
			return CodeChartHelper.GetRange(6480, 6516, (int i) => i == 6510 || i == 6511);
		}

		// Token: 0x06004E54 RID: 20052 RVA: 0x001112E0 File Offset: 0x0010F4E0
		public static IEnumerable NewTaiLue()
		{
			return CodeChartHelper.GetRange(6528, 6623, (int i) => (i >= 6572 && i <= 6575) || (i >= 6602 && i <= 6607) || (i >= 6619 && i <= 6621));
		}

		// Token: 0x06004E55 RID: 20053 RVA: 0x00111310 File Offset: 0x0010F510
		public static IEnumerable KhmerSymbols()
		{
			return CodeChartHelper.GetRange(6624, 6655);
		}

		// Token: 0x06004E56 RID: 20054 RVA: 0x00111321 File Offset: 0x0010F521
		public static IEnumerable Buginese()
		{
			return CodeChartHelper.GetRange(6656, 6687, (int i) => i == 6684 || i == 6685);
		}

		// Token: 0x06004E57 RID: 20055 RVA: 0x00111351 File Offset: 0x0010F551
		public static IEnumerable TaiTham()
		{
			return CodeChartHelper.GetRange(6688, 6829, (int i) => i == 6751 || i == 6781 || i == 6782 || (i >= 6794 && i <= 6799) || (i >= 6810 && i <= 6815));
		}

		// Token: 0x06004E58 RID: 20056 RVA: 0x00111381 File Offset: 0x0010F581
		public static IEnumerable Balinese()
		{
			return CodeChartHelper.GetRange(6912, 7036, (int i) => i >= 6988 && i <= 6991);
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x001113B1 File Offset: 0x0010F5B1
		public static IEnumerable Sudanese()
		{
			return CodeChartHelper.GetRange(7040, 7097, (int i) => i >= 7083 && i <= 7085);
		}

		// Token: 0x06004E5A RID: 20058 RVA: 0x001113E1 File Offset: 0x0010F5E1
		public static IEnumerable Lepcha()
		{
			return CodeChartHelper.GetRange(7168, 7247, (int i) => (i >= 7224 && i <= 7226) || (i >= 7242 && i <= 7244));
		}

		// Token: 0x06004E5B RID: 20059 RVA: 0x00111411 File Offset: 0x0010F611
		public static IEnumerable OlChiki()
		{
			return CodeChartHelper.GetRange(7248, 7295);
		}

		// Token: 0x06004E5C RID: 20060 RVA: 0x00111422 File Offset: 0x0010F622
		public static IEnumerable VedicExtensions()
		{
			return CodeChartHelper.GetRange(7376, 7410);
		}

		// Token: 0x06004E5D RID: 20061 RVA: 0x00111433 File Offset: 0x0010F633
		public static IEnumerable PhoneticExtensions()
		{
			return CodeChartHelper.GetRange(7424, 7551);
		}

		// Token: 0x06004E5E RID: 20062 RVA: 0x00111444 File Offset: 0x0010F644
		public static IEnumerable PhoneticExtensionsSupplement()
		{
			return CodeChartHelper.GetRange(7552, 7615);
		}

		// Token: 0x06004E5F RID: 20063 RVA: 0x00111455 File Offset: 0x0010F655
		public static IEnumerable CombiningDiacriticalMarksSupplement()
		{
			return CodeChartHelper.GetRange(7616, 7679, (int i) => i >= 7655 && i <= 7676);
		}

		// Token: 0x06004E60 RID: 20064 RVA: 0x00111485 File Offset: 0x0010F685
		public static IEnumerable LatinExtendedAdditional()
		{
			return CodeChartHelper.GetRange(7680, 7935);
		}
	}
}
