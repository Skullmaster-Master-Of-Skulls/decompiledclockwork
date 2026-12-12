using System;
using Hangfire.Annotations;
using Hangfire.States;

namespace Hangfire
{
	// Token: 0x0200001D RID: 29
	public class RecurringJobOptions
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00004688 File Offset: 0x00002888
		public RecurringJobOptions()
		{
			this.TimeZone = TimeZoneInfo.Utc;
			this.QueueName = "default";
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000046A8 File Offset: 0x000028A8
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000046B0 File Offset: 0x000028B0
		[NotNull]
		public TimeZoneInfo TimeZone
		{
			get
			{
				return this._timeZone;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._timeZone = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000046CC File Offset: 0x000028CC
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000046D4 File Offset: 0x000028D4
		[NotNull]
		public string QueueName
		{
			get
			{
				return this._queueName;
			}
			set
			{
				EnqueuedState.ValidateQueueName("value", value);
				this._queueName = value;
			}
		}

		// Token: 0x0400004C RID: 76
		private TimeZoneInfo _timeZone;

		// Token: 0x0400004D RID: 77
		private string _queueName;
	}
}
