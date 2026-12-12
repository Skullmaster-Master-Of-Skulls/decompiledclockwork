using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001B RID: 27
	public sealed class BatchAwaitingJobState : IBatchState
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x00004CD0 File Offset: 0x00002ED0
		public BatchAwaitingJobState([NotNull] string antecedentId, BatchContinuationOptions options)
		{
			if (antecedentId == null)
			{
				throw new ArgumentNullException("antecedentId");
			}
			this.AntecedentId = antecedentId;
			this.Options = options;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004CF4 File Offset: 0x00002EF4
		[NotNull]
		public string AntecedentId { get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004CFC File Offset: 0x00002EFC
		public BatchContinuationOptions Options { get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004D04 File Offset: 0x00002F04
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchAwaitingJobState.StateName;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00004D0B File Offset: 0x00002F0B
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00004D13 File Offset: 0x00002F13
		public string Reason { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00004D1C File Offset: 0x00002F1C
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.None;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004D1F File Offset: 0x00002F1F
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004D22 File Offset: 0x00002F22
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00004D2A File Offset: 0x00002F2A
		public DateTime CreatedAt { get; set; }

		// Token: 0x04000040 RID: 64
		public static readonly string StateName = "AwaitingJob";

		// Token: 0x0200004A RID: 74
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001AE RID: 430 RVA: 0x0000BA60 File Offset: 0x00009C60
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.NewState is BatchAwaitingJobState)
				{
					context.Transaction.AddToSet("batches:awaiting-job", context.BatchId, (double)JobHelper.ToTimestamp(DateTime.UtcNow));
					return;
				}
				if (context.OldState is BatchAwaitingJobState)
				{
					context.Transaction.RemoveFromSet("batches:awaiting-job", context.BatchId);
				}
			}
		}
	}
}
