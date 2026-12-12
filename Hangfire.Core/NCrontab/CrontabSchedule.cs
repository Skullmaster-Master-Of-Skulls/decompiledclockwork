using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace NCrontab
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	internal sealed class CrontabSchedule
	{
		// Token: 0x060007C6 RID: 1990 RVA: 0x000196C8 File Offset: 0x000178C8
		public static CrontabSchedule Parse(string expression)
		{
			return CrontabSchedule.Parse(expression, null);
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000196D4 File Offset: 0x000178D4
		public static CrontabSchedule Parse(string expression, CrontabSchedule.ParseOptions options)
		{
			return CrontabSchedule.TryParse<CrontabSchedule>(expression, options, (CrontabSchedule v) => v, delegate(ExceptionProvider e)
			{
				throw e();
			});
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00019730 File Offset: 0x00017930
		public static CrontabSchedule TryParse(string expression)
		{
			return CrontabSchedule.TryParse(expression, null);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001973C File Offset: 0x0001793C
		public static CrontabSchedule TryParse(string expression, CrontabSchedule.ParseOptions options)
		{
			return CrontabSchedule.TryParse<CrontabSchedule>(expression, options, (CrontabSchedule v) => v, (ExceptionProvider _) => null);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00019798 File Offset: 0x00017998
		public static T TryParse<T>(string expression, Func<CrontabSchedule, T> valueSelector, Func<ExceptionProvider, T> errorSelector)
		{
			return CrontabSchedule.TryParse<T>(expression, null, valueSelector, errorSelector);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x000197A4 File Offset: 0x000179A4
		public static T TryParse<T>(string expression, CrontabSchedule.ParseOptions options, Func<CrontabSchedule, T> valueSelector, Func<ExceptionProvider, T> errorSelector)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			string[] array = expression.Split(StringSeparatorStock.Space, StringSplitOptions.RemoveEmptyEntries);
			bool includingSeconds = options != null && options.IncludingSeconds;
			int num = (includingSeconds ? 6 : 5);
			if (array.Length < num || array.Length > num)
			{
				return errorSelector(delegate
				{
					string text = (includingSeconds ? "6 components of a schedule in the sequence of seconds, minutes, hours, days, months, and days of week" : "5 components of a schedule in the sequence of minutes, hours, days, months, and days of week");
					return new CrontabException(string.Format("'{0}' is an invalid crontab expression. It must contain {1}.", expression, text));
				});
			}
			CrontabField[] array2 = new CrontabField[6];
			int num2 = (includingSeconds ? 0 : 1);
			for (int i = 0; i < array.Length; i++)
			{
				CrontabFieldKind crontabFieldKind = (CrontabFieldKind)(i + num2);
				var anon = CrontabField.TryParse(crontabFieldKind, array[i], (CrontabField v) => new
				{
					ErrorProvider = null,
					Value = v
				}, (ExceptionProvider e) => new
				{
					ErrorProvider = e,
					Value = null
				});
				if (anon.ErrorProvider != null)
				{
					return errorSelector(anon.ErrorProvider);
				}
				array2[i + num2] = anon.Value;
			}
			return valueSelector(new CrontabSchedule(array2[0], array2[1], array2[2], array2[3], array2[4], array2[5]));
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001992C File Offset: 0x00017B2C
		private CrontabSchedule(CrontabField seconds, CrontabField minutes, CrontabField hours, CrontabField days, CrontabField months, CrontabField daysOfWeek)
		{
			this._seconds = seconds;
			this._minutes = minutes;
			this._hours = hours;
			this._days = days;
			this._months = months;
			this._daysOfWeek = daysOfWeek;
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00019964 File Offset: 0x00017B64
		public IEnumerable<DateTime> GetNextOccurrences(DateTime baseTime, DateTime endTime)
		{
			DateTime occurrence = this.GetNextOccurrence(baseTime, endTime);
			while (occurrence < endTime)
			{
				yield return occurrence;
				occurrence = this.GetNextOccurrence(occurrence, endTime);
			}
			yield break;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00019984 File Offset: 0x00017B84
		public DateTime GetNextOccurrence(DateTime baseTime)
		{
			return this.GetNextOccurrence(baseTime, DateTime.MaxValue);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00019994 File Offset: 0x00017B94
		public DateTime GetNextOccurrence(DateTime baseTime, DateTime endTime)
		{
			int year = baseTime.Year;
			int month = baseTime.Month;
			int day = baseTime.Day;
			int hour = baseTime.Hour;
			int minute = baseTime.Minute;
			int second = baseTime.Second;
			int year2 = endTime.Year;
			int month2 = endTime.Month;
			int day2 = endTime.Day;
			int num = year;
			int num2 = month;
			int num3 = day;
			int num4 = hour;
			int num5 = minute;
			int num6 = second + 1;
			CrontabField crontabField = this._seconds ?? CrontabSchedule.SecondZero;
			num6 = crontabField.Next(num6);
			if (num6 == -1)
			{
				num6 = crontabField.GetFirst();
				num5++;
			}
			num5 = this._minutes.Next(num5);
			if (num5 == -1)
			{
				num5 = this._minutes.GetFirst();
				num4++;
			}
			num4 = this._hours.Next(num4);
			if (num4 == -1)
			{
				num5 = this._minutes.GetFirst();
				num4 = this._hours.GetFirst();
				num3++;
			}
			else if (num4 > hour)
			{
				num5 = this._minutes.GetFirst();
			}
			num3 = this._days.Next(num3);
			for (;;)
			{
				if (num3 == -1)
				{
					num6 = crontabField.GetFirst();
					num5 = this._minutes.GetFirst();
					num4 = this._hours.GetFirst();
					num3 = this._days.GetFirst();
					num2++;
				}
				else if (num3 > day)
				{
					num6 = crontabField.GetFirst();
					num5 = this._minutes.GetFirst();
					num4 = this._hours.GetFirst();
				}
				num2 = this._months.Next(num2);
				if (num2 == -1)
				{
					num6 = crontabField.GetFirst();
					num5 = this._minutes.GetFirst();
					num4 = this._hours.GetFirst();
					num3 = this._days.GetFirst();
					num2 = this._months.GetFirst();
					num++;
				}
				else if (num2 > month)
				{
					num6 = crontabField.GetFirst();
					num5 = this._minutes.GetFirst();
					num4 = this._hours.GetFirst();
					num3 = this._days.GetFirst();
				}
				bool flag = num3 != day || num2 != month || num != year;
				if (num3 <= 28 || !flag || num3 <= CrontabSchedule.Calendar.GetDaysInMonth(num, num2))
				{
					goto IL_0290;
				}
				if (num >= year2 && num2 >= month2 && num3 >= day2)
				{
					break;
				}
				num3 = -1;
			}
			return endTime;
			IL_0290:
			DateTime dateTime = new DateTime(num, num2, num3, num4, num5, num6, 0, baseTime.Kind);
			if (dateTime >= endTime)
			{
				return endTime;
			}
			if (this._daysOfWeek.Contains((int)dateTime.DayOfWeek))
			{
				return dateTime;
			}
			return this.GetNextOccurrence(new DateTime(num, num2, num3, 23, 59, 59, 0, baseTime.Kind), endTime);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00019C9C File Offset: 0x00017E9C
		public override string ToString()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			if (this._seconds != null)
			{
				this._seconds.Format(stringWriter, true);
				stringWriter.Write(' ');
			}
			this._minutes.Format(stringWriter, true);
			stringWriter.Write(' ');
			this._hours.Format(stringWriter, true);
			stringWriter.Write(' ');
			this._days.Format(stringWriter, true);
			stringWriter.Write(' ');
			this._months.Format(stringWriter, true);
			stringWriter.Write(' ');
			this._daysOfWeek.Format(stringWriter, true);
			return stringWriter.ToString();
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00019D40 File Offset: 0x00017F40
		private static Calendar Calendar
		{
			get
			{
				return CultureInfo.InvariantCulture.Calendar;
			}
		}

		// Token: 0x04000270 RID: 624
		private readonly CrontabField _seconds;

		// Token: 0x04000271 RID: 625
		private readonly CrontabField _minutes;

		// Token: 0x04000272 RID: 626
		private readonly CrontabField _hours;

		// Token: 0x04000273 RID: 627
		private readonly CrontabField _days;

		// Token: 0x04000274 RID: 628
		private readonly CrontabField _months;

		// Token: 0x04000275 RID: 629
		private readonly CrontabField _daysOfWeek;

		// Token: 0x04000276 RID: 630
		private static readonly CrontabField SecondZero = CrontabField.Seconds("0");

		// Token: 0x020001F3 RID: 499
		[Serializable]
		public sealed class ParseOptions
		{
			// Token: 0x17000346 RID: 838
			// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00028788 File Offset: 0x00026988
			// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x00028790 File Offset: 0x00026990
			public bool IncludingSeconds { get; set; }
		}
	}
}
