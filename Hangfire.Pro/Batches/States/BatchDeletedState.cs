using System;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001F RID: 31
	internal class BatchDeletedState : IBatchState
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004E26 File Offset: 0x00003026
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchDeletedState.StateName;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004E2D File Offset: 0x0000302D
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00004E35 File Offset: 0x00003035
		public string Reason { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00004E3E File Offset: 0x0000303E
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.Expire;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00004E41 File Offset: 0x00003041
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004E44 File Offset: 0x00003044
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00004E4C File Offset: 0x0000304C
		public DateTime CreatedAt { get; set; }

		// Token: 0x0400004F RID: 79
		public static readonly string StateName = "Deleted";

		// Token: 0x0200004D RID: 77
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001B4 RID: 436 RVA: 0x0000BBC0 File Offset: 0x00009DC0
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.OldState is BatchDeletedState)
				{
					context.Transaction.RemoveFromList("batches:deleted", context.BatchId);
					context.Transaction.DecrementCounter("batches:total:deleted");
				}
				if (context.NewState is BatchDeletedState)
				{
					context.Transaction.InsertToList("batches:deleted", context.BatchId);
					context.Transaction.TrimList("batches:deleted", 0, 99);
					context.Transaction.IncrementCounter("batches:total:deleted");
				}
			}
		}
	}
}
