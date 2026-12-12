using System;

namespace System.Web.Util
{
	// Token: 0x0200075B RID: 1883
	internal sealed class DateTimeUtil
	{
		// Token: 0x06005BB1 RID: 23473 RVA: 0x00170505 File Offset: 0x0016F505
		private DateTimeUtil()
		{
		}

		// Token: 0x06005BB2 RID: 23474 RVA: 0x00170510 File Offset: 0x0016F510
		internal static DateTime FromFileTimeToUtc(long filetime)
		{
			long num = filetime + 504911232000000000L;
			return new DateTime(num);
		}

		// Token: 0x06005BB3 RID: 23475 RVA: 0x0017052F File Offset: 0x0016F52F
		internal static DateTime ConvertToUniversalTime(DateTime localTime)
		{
			if (localTime < DateTimeUtil.MinValuePlusOneDay)
			{
				return DateTime.MinValue;
			}
			if (localTime > DateTimeUtil.MaxValueMinusOneDay)
			{
				return DateTime.MaxValue;
			}
			return localTime.ToUniversalTime();
		}

		// Token: 0x06005BB4 RID: 23476 RVA: 0x0017055E File Offset: 0x0016F55E
		internal static DateTime ConvertToLocalTime(DateTime utcTime)
		{
			if (utcTime < DateTimeUtil.MinValuePlusOneDay)
			{
				return DateTime.MinValue;
			}
			if (utcTime > DateTimeUtil.MaxValueMinusOneDay)
			{
				return DateTime.MaxValue;
			}
			return utcTime.ToLocalTime();
		}

		// Token: 0x04003117 RID: 12567
		private const long FileTimeOffset = 504911232000000000L;

		// Token: 0x04003118 RID: 12568
		private static readonly DateTime MinValuePlusOneDay = DateTime.MinValue.AddDays(1.0);

		// Token: 0x04003119 RID: 12569
		private static readonly DateTime MaxValueMinusOneDay = DateTime.MaxValue.AddDays(-1.0);
	}
}
