using System;

namespace System.Web.Util
{
	// Token: 0x020001F1 RID: 497
	internal sealed class DateTimeUtil
	{
		// Token: 0x060018B4 RID: 6324 RVA: 0x000030B5 File Offset: 0x000012B5
		private DateTimeUtil()
		{
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0004C810 File Offset: 0x0004AA10
		internal static DateTime FromFileTimeToUtc(long filetime)
		{
			long num = filetime + 504911232000000000L;
			return new DateTime(num, DateTimeKind.Utc);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0004C830 File Offset: 0x0004AA30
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

		// Token: 0x060018B7 RID: 6327 RVA: 0x0004C85F File Offset: 0x0004AA5F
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

		// Token: 0x060018B8 RID: 6328 RVA: 0x0004C890 File Offset: 0x0004AA90
		internal static TimeSpan GetTimeoutFromTimeUnit(int timeoutValue, TimeUnit timeoutUnit)
		{
			switch (timeoutUnit)
			{
			case TimeUnit.Days:
				return new TimeSpan(timeoutValue, 0, 0, 0);
			case TimeUnit.Hours:
				return new TimeSpan(timeoutValue, 0, 0);
			case TimeUnit.Minutes:
				return new TimeSpan(0, timeoutValue, 0);
			case TimeUnit.Seconds:
				return new TimeSpan(0, 0, timeoutValue);
			case TimeUnit.Milliseconds:
				return new TimeSpan(0, 0, 0, 0, timeoutValue);
			}
			throw new ArgumentException(SR.GetString("InvalidArgumentValue", new object[] { "timeoutUnit" }));
		}

		// Token: 0x04001786 RID: 6022
		private const long FileTimeOffset = 504911232000000000L;

		// Token: 0x04001787 RID: 6023
		private static readonly DateTime MinValuePlusOneDay = DateTime.MinValue.AddDays(1.0);

		// Token: 0x04001788 RID: 6024
		private static readonly DateTime MaxValueMinusOneDay = DateTime.MaxValue.AddDays(-1.0);
	}
}
