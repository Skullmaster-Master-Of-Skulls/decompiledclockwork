using System;
using CronExpressionDescriptor;

namespace Hangfire
{
	/// <summary>
	/// Helper class that provides common values for the cron expressions.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public static class Cron
	{
		/// <summary>
		/// Returns cron expression that fires every minute.
		/// </summary>
		// Token: 0x060000EC RID: 236 RVA: 0x00004CDC File Offset: 0x00002EDC
		public static string Minutely()
		{
			return "* * * * *";
		}

		/// <summary>
		/// Returns cron expression that fires every hour at the first minute.
		/// </summary>
		// Token: 0x060000ED RID: 237 RVA: 0x00004CE4 File Offset: 0x00002EE4
		public static string Hourly()
		{
			return Cron.Hourly(0);
		}

		/// <summary>
		/// Returns cron expression that fires every hour at the specified minute.
		/// </summary>
		/// <param name="minute">The minute in which the schedule will be activated (0-59).</param>
		// Token: 0x060000EE RID: 238 RVA: 0x00004CEC File Offset: 0x00002EEC
		public static string Hourly(int minute)
		{
			return string.Format("{0} * * * *", minute);
		}

		/// <summary>
		/// Returns cron expression that fires every day at 00:00 UTC.
		/// </summary>
		// Token: 0x060000EF RID: 239 RVA: 0x00004D00 File Offset: 0x00002F00
		public static string Daily()
		{
			return Cron.Daily(0);
		}

		/// <summary>
		/// Returns cron expression that fires every day at the first minute of
		/// the specified hour in UTC.
		/// </summary>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		// Token: 0x060000F0 RID: 240 RVA: 0x00004D08 File Offset: 0x00002F08
		public static string Daily(int hour)
		{
			return Cron.Daily(hour, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every day at the specified hour and minute
		/// in UTC.
		/// </summary>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		/// <param name="minute">The minute in which the schedule will be activated (0-59).</param>
		// Token: 0x060000F1 RID: 241 RVA: 0x00004D14 File Offset: 0x00002F14
		public static string Daily(int hour, int minute)
		{
			return string.Format("{0} {1} * * *", minute, hour);
		}

		/// <summary>
		/// Returns cron expression that fires every week at Monday, 00:00 UTC.
		/// </summary>
		// Token: 0x060000F2 RID: 242 RVA: 0x00004D2C File Offset: 0x00002F2C
		public static string Weekly()
		{
			return Cron.Weekly(DayOfWeek.Monday);
		}

		/// <summary>
		/// Returns cron expression that fires every week at 00:00 UTC of the specified
		/// day of the week.
		/// </summary>
		/// <param name="dayOfWeek">The day of week in which the schedule will be activated.</param>
		// Token: 0x060000F3 RID: 243 RVA: 0x00004D34 File Offset: 0x00002F34
		public static string Weekly(DayOfWeek dayOfWeek)
		{
			return Cron.Weekly(dayOfWeek, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every week at the first minute
		/// of the specified day of week and hour in UTC.
		/// </summary>
		/// <param name="dayOfWeek">The day of week in which the schedule will be activated.</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		// Token: 0x060000F4 RID: 244 RVA: 0x00004D40 File Offset: 0x00002F40
		public static string Weekly(DayOfWeek dayOfWeek, int hour)
		{
			return Cron.Weekly(dayOfWeek, hour, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every week at the specified day
		/// of week, hour and minute in UTC.
		/// </summary>
		/// <param name="dayOfWeek">The day of week in which the schedule will be activated.</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		/// <param name="minute">The minute in which the schedule will be activated (0-59).</param>
		// Token: 0x060000F5 RID: 245 RVA: 0x00004D4C File Offset: 0x00002F4C
		public static string Weekly(DayOfWeek dayOfWeek, int hour, int minute)
		{
			return string.Format("{0} {1} * * {2}", minute, hour, (int)dayOfWeek);
		}

		/// <summary>
		/// Returns cron expression that fires every month at 00:00 UTC of the first
		/// day of month.
		/// </summary>
		// Token: 0x060000F6 RID: 246 RVA: 0x00004D6C File Offset: 0x00002F6C
		public static string Monthly()
		{
			return Cron.Monthly(1);
		}

		/// <summary>
		/// Returns cron expression that fires every month at 00:00 UTC of the specified
		/// day of month.
		/// </summary>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		// Token: 0x060000F7 RID: 247 RVA: 0x00004D74 File Offset: 0x00002F74
		public static string Monthly(int day)
		{
			return Cron.Monthly(day, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every month at the first minute of the
		/// specified day of month and hour in UTC.
		/// </summary>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		// Token: 0x060000F8 RID: 248 RVA: 0x00004D80 File Offset: 0x00002F80
		public static string Monthly(int day, int hour)
		{
			return Cron.Monthly(day, hour, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every month at the specified day of month,
		/// hour and minute in UTC.
		/// </summary>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		/// <param name="minute">The minute in which the schedule will be activated (0-59).</param>
		// Token: 0x060000F9 RID: 249 RVA: 0x00004D8C File Offset: 0x00002F8C
		public static string Monthly(int day, int hour, int minute)
		{
			return string.Format("{0} {1} {2} * *", minute, hour, day);
		}

		/// <summary>
		/// Returns cron expression that fires every year on Jan, 1st at 00:00 UTC.
		/// </summary>
		// Token: 0x060000FA RID: 250 RVA: 0x00004DAC File Offset: 0x00002FAC
		public static string Yearly()
		{
			return Cron.Yearly(1);
		}

		/// <summary>
		/// Returns cron expression that fires every year in the first day at 00:00 UTC
		/// of the specified month.
		/// </summary>
		/// <param name="month">The month in which the schedule will be activated (1-12).</param>
		// Token: 0x060000FB RID: 251 RVA: 0x00004DB4 File Offset: 0x00002FB4
		public static string Yearly(int month)
		{
			return Cron.Yearly(month, 1);
		}

		/// <summary>
		/// Returns cron expression that fires every year at 00:00 UTC of the specified
		/// month and day of month.
		/// </summary>
		/// <param name="month">The month in which the schedule will be activated (1-12).</param>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		// Token: 0x060000FC RID: 252 RVA: 0x00004DC0 File Offset: 0x00002FC0
		public static string Yearly(int month, int day)
		{
			return Cron.Yearly(month, day, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every year at the first minute of the
		/// specified month, day and hour in UTC.
		/// </summary>
		/// <param name="month">The month in which the schedule will be activated (1-12).</param>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		// Token: 0x060000FD RID: 253 RVA: 0x00004DCC File Offset: 0x00002FCC
		public static string Yearly(int month, int day, int hour)
		{
			return Cron.Yearly(month, day, hour, 0);
		}

		/// <summary>
		/// Returns cron expression that fires every year at the specified month, day,
		/// hour and minute in UTC.
		/// </summary>
		/// <param name="month">The month in which the schedule will be activated (1-12).</param>
		/// <param name="day">The day of month in which the schedule will be activated (1-31).</param>
		/// <param name="hour">The hour in which the schedule will be activated (0-23).</param>
		/// <param name="minute">The minute in which the schedule will be activated (0-59).</param>
		// Token: 0x060000FE RID: 254 RVA: 0x00004DD8 File Offset: 0x00002FD8
		public static string Yearly(int month, int day, int hour, int minute)
		{
			return string.Format("{0} {1} {2} {3} *", new object[] { minute, hour, day, month });
		}

		/// <summary>
		/// Returns cron expression that fires every &lt;<paramref name="interval"></paramref>&gt; minutes.
		/// </summary>
		/// <param name="interval">The number of minutes to wait between every activation.</param>
		// Token: 0x060000FF RID: 255 RVA: 0x00004E10 File Offset: 0x00003010
		public static string MinuteInterval(int interval)
		{
			return string.Format("*/{0} * * * *", interval);
		}

		/// <summary>
		/// Returns cron expression that fires every &lt;<paramref name="interval"></paramref>&gt; hours.
		/// </summary>
		/// <param name="interval">The number of hours to wait between every activation.</param>
		// Token: 0x06000100 RID: 256 RVA: 0x00004E24 File Offset: 0x00003024
		public static string HourInterval(int interval)
		{
			return string.Format("0 */{0} * * *", interval);
		}

		/// <summary>
		/// Returns cron expression that fires every &lt;<paramref name="interval"></paramref>&gt; days.
		/// </summary>
		/// <param name="interval">The number of days to wait between every activation.</param>
		// Token: 0x06000101 RID: 257 RVA: 0x00004E38 File Offset: 0x00003038
		public static string DayInterval(int interval)
		{
			return string.Format("0 0 */{0} * *", interval);
		}

		/// <summary>
		/// Returns cron expression that fires every &lt;<paramref name="interval"></paramref>&gt; months.
		/// </summary>
		/// <param name="interval">The number of months to wait between every activation.</param>
		// Token: 0x06000102 RID: 258 RVA: 0x00004E4C File Offset: 0x0000304C
		public static string MonthInterval(int interval)
		{
			return string.Format("0 0 1 */{0} *", interval);
		}

		/// <summary>
		/// Converts a Cron expression string into a description.
		/// </summary>
		/// <param name="cronExpression">A Cron expression string.</param>
		/// <returns>English description.</returns>
		// Token: 0x06000103 RID: 259 RVA: 0x00004E60 File Offset: 0x00003060
		[Obsolete("Please install `CronExpressionDescriptor` package manually and use it.")]
		public static string GetDescription(string cronExpression)
		{
			string[] array = cronExpression.Split(new char[] { ' ' });
			if (array.Length != 5)
			{
				throw new InvalidCastException("Invalid Cron Expression");
			}
			foreach (string text in array)
			{
				int num;
				if (!int.TryParse(text, out num) && text != "*")
				{
					throw new InvalidCastException("Invalid Cron Expression");
				}
			}
			return ExpressionDescriptor.GetDescription(cronExpression);
		}
	}
}
