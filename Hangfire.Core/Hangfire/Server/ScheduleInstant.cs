using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using NCrontab;

namespace Hangfire.Server
{
	// Token: 0x0200007D RID: 125
	internal class ScheduleInstant : IScheduleInstant
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0000A008 File Offset: 0x00008208
		public ScheduleInstant(DateTime nowInstant, TimeZoneInfo timeZone, [NotNull] CrontabSchedule schedule)
		{
			if (schedule == null)
			{
				throw new ArgumentNullException("schedule");
			}
			if (nowInstant.Kind != DateTimeKind.Utc)
			{
				throw new ArgumentException("Only DateTime values in UTC should be passed.", "nowInstant");
			}
			this._timeZone = timeZone;
			this._schedule = schedule;
			this.NowInstant = nowInstant.AddSeconds((double)(-(double)nowInstant.Second));
			foreach (DateTime dateTime in this._schedule.GetNextOccurrences(TimeZoneInfo.ConvertTime(this.NowInstant, TimeZoneInfo.Utc, this._timeZone), DateTime.MaxValue))
			{
				if (!this._timeZone.IsInvalidTime(dateTime))
				{
					this.NextInstant = new DateTime?(TimeZoneInfo.ConvertTime(dateTime, this._timeZone, TimeZoneInfo.Utc));
					break;
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000A104 File Offset: 0x00008304
		public DateTime NowInstant { get; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000A10C File Offset: 0x0000830C
		public DateTime? NextInstant { get; }

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000A114 File Offset: 0x00008314
		public IEnumerable<DateTime> GetNextInstants(DateTime lastInstant)
		{
			if (lastInstant.Kind != DateTimeKind.Utc)
			{
				throw new ArgumentException("Only DateTime values in UTC should be passed.", "lastInstant");
			}
			return (from x in this._schedule.GetNextOccurrences(TimeZoneInfo.ConvertTime(lastInstant, TimeZoneInfo.Utc, this._timeZone), TimeZoneInfo.ConvertTime(this.NowInstant.AddSeconds(1.0), TimeZoneInfo.Utc, this._timeZone))
				where !this._timeZone.IsInvalidTime(x)
				select TimeZoneInfo.ConvertTime(x, this._timeZone, TimeZoneInfo.Utc)).ToList<DateTime>();
		}

		// Token: 0x0400012A RID: 298
		private readonly TimeZoneInfo _timeZone;

		// Token: 0x0400012B RID: 299
		private readonly CrontabSchedule _schedule;

		// Token: 0x0400012C RID: 300
		public static Func<CrontabSchedule, TimeZoneInfo, IScheduleInstant> Factory = (CrontabSchedule schedule, TimeZoneInfo timeZone) => new ScheduleInstant(DateTime.UtcNow, timeZone, schedule);
	}
}
