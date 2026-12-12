using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x02000333 RID: 819
	internal static class ActivityCorrelator
	{
		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06003374 RID: 13172 RVA: 0x0013D768 File Offset: 0x0013CB68
		internal static ActivityCorrelator.ActivityId Current
		{
			get
			{
				if (ActivityCorrelator.tlsActivity == null)
				{
					ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
				}
				return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
			}
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x0013D790 File Offset: 0x0013CB90
		internal static ActivityCorrelator.ActivityId Next()
		{
			if (ActivityCorrelator.tlsActivity == null)
			{
				ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
			}
			ActivityCorrelator.tlsActivity.Increment();
			return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
		}

		// Token: 0x04001E10 RID: 7696
		internal const Bid.ApiGroup CorrelationTracePoints = Bid.ApiGroup.Correlation;

		// Token: 0x04001E11 RID: 7697
		[ThreadStatic]
		private static ActivityCorrelator.ActivityId tlsActivity;

		// Token: 0x02000460 RID: 1120
		internal class ActivityId
		{
			// Token: 0x1700087F RID: 2175
			// (get) Token: 0x060036EB RID: 14059 RVA: 0x00149B98 File Offset: 0x00148F98
			// (set) Token: 0x060036EC RID: 14060 RVA: 0x00149BAC File Offset: 0x00148FAC
			internal Guid Id { get; private set; }

			// Token: 0x17000880 RID: 2176
			// (get) Token: 0x060036ED RID: 14061 RVA: 0x00149BC0 File Offset: 0x00148FC0
			// (set) Token: 0x060036EE RID: 14062 RVA: 0x00149BD4 File Offset: 0x00148FD4
			internal uint Sequence { get; private set; }

			// Token: 0x060036EF RID: 14063 RVA: 0x00149BE8 File Offset: 0x00148FE8
			internal ActivityId()
			{
				this.Id = Guid.NewGuid();
				this.Sequence = 0U;
			}

			// Token: 0x060036F0 RID: 14064 RVA: 0x00149C10 File Offset: 0x00149010
			internal ActivityId(ActivityCorrelator.ActivityId activity)
			{
				this.Id = activity.Id;
				this.Sequence = activity.Sequence;
			}

			// Token: 0x060036F1 RID: 14065 RVA: 0x00149C3C File Offset: 0x0014903C
			internal void Increment()
			{
				uint num = this.Sequence + 1U;
				this.Sequence = num;
			}

			// Token: 0x060036F2 RID: 14066 RVA: 0x00149C5C File Offset: 0x0014905C
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { this.Id, this.Sequence });
			}
		}
	}
}
