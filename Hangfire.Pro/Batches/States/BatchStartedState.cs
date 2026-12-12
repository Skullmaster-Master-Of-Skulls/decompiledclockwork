using System;
using Hangfire.Common;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x02000020 RID: 32
	public sealed class BatchStartedState : IBatchState
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004E69 File Offset: 0x00003069
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchStartedState.StateName;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004E70 File Offset: 0x00003070
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00004E78 File Offset: 0x00003078
		public string Reason { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00004E81 File Offset: 0x00003081
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.Start;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00004E84 File Offset: 0x00003084
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004E87 File Offset: 0x00003087
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00004E8F File Offset: 0x0000308F
		public DateTime CreatedAt { get; set; }

		// Token: 0x04000052 RID: 82
		public static readonly string StateName = "Started";

		// Token: 0x0200004E RID: 78
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001B6 RID: 438 RVA: 0x0000BC50 File Offset: 0x00009E50
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.NewState is BatchStartedState)
				{
					context.Transaction.AddToSet("batches:started", context.BatchId, (double)JobHelper.ToTimestamp(DateTime.UtcNow));
					return;
				}
				if (context.OldState is BatchStartedState)
				{
					context.Transaction.RemoveFromSet("batches:started", context.BatchId);
				}
			}
		}
	}
}
