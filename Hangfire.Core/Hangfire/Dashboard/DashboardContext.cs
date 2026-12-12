using System;
using System.Text.RegularExpressions;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A3 RID: 163
	public abstract class DashboardContext
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x0000B434 File Offset: 0x00009634
		protected DashboardContext([NotNull] JobStorage storage, [NotNull] DashboardOptions options)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.Storage = storage;
			this.Options = options;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000B46C File Offset: 0x0000966C
		public JobStorage Storage { get; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000B474 File Offset: 0x00009674
		public DashboardOptions Options { get; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000B47C File Offset: 0x0000967C
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0000B484 File Offset: 0x00009684
		public Match UriMatch { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000B490 File Offset: 0x00009690
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0000B498 File Offset: 0x00009698
		public DashboardRequest Request { get; protected set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000B4A4 File Offset: 0x000096A4
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0000B4AC File Offset: 0x000096AC
		public DashboardResponse Response { get; protected set; }

		// Token: 0x06000482 RID: 1154 RVA: 0x0000B4B8 File Offset: 0x000096B8
		public virtual IBackgroundJobClient GetBackgroundJobClient()
		{
			return new BackgroundJobClient(this.Storage);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000B4C8 File Offset: 0x000096C8
		public virtual IRecurringJobManager GetRecurringJobManager()
		{
			return new RecurringJobManager(this.Storage);
		}
	}
}
