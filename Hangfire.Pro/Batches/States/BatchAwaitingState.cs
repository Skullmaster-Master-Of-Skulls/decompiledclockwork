using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001C RID: 28
	public sealed class BatchAwaitingState : IBatchState
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x00004D3F File Offset: 0x00002F3F
		public BatchAwaitingState([NotNull] string parentBatchId, BatchContinuationOptions options)
		{
			if (parentBatchId == null)
			{
				throw new ArgumentNullException("parentBatchId");
			}
			this.ParentBatchId = parentBatchId;
			this.Options = options;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004D63 File Offset: 0x00002F63
		[NotNull]
		public string ParentBatchId { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004D6B File Offset: 0x00002F6B
		public BatchContinuationOptions Options { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004D73 File Offset: 0x00002F73
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchAwaitingState.StateName;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004D7A File Offset: 0x00002F7A
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00004D82 File Offset: 0x00002F82
		public string Reason { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00004D8B File Offset: 0x00002F8B
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.None;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004D8E File Offset: 0x00002F8E
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004D91 File Offset: 0x00002F91
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00004D99 File Offset: 0x00002F99
		public DateTime CreatedAt { get; set; }

		// Token: 0x04000045 RID: 69
		public static readonly string StateName = "Awaiting";

		// Token: 0x0200004B RID: 75
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001B0 RID: 432 RVA: 0x0000BAC8 File Offset: 0x00009CC8
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.NewState is BatchAwaitingState)
				{
					context.Transaction.AddToSet("batches:awaiting", context.BatchId, (double)JobHelper.ToTimestamp(DateTime.UtcNow));
					return;
				}
				if (context.OldState is BatchAwaitingState)
				{
					context.Transaction.RemoveFromSet("batches:awaiting", context.BatchId);
				}
			}
		}
	}
}
