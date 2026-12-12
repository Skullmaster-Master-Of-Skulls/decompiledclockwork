using System;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x02000024 RID: 36
	internal sealed class BatchSucceededState : IBatchState
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000068AE File Offset: 0x00004AAE
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchSucceededState.StateName;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000068B5 File Offset: 0x00004AB5
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000068BD File Offset: 0x00004ABD
		public string Reason { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000068C6 File Offset: 0x00004AC6
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.None;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000068C9 File Offset: 0x00004AC9
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000068CC File Offset: 0x00004ACC
		// (set) Token: 0x06000119 RID: 281 RVA: 0x000068D4 File Offset: 0x00004AD4
		public DateTime CreatedAt { get; set; }

		// Token: 0x04000061 RID: 97
		public static readonly string StateName = "Succeeded";

		// Token: 0x02000050 RID: 80
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x0000BCB8 File Offset: 0x00009EB8
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.OldState is BatchSucceededState)
				{
					context.Transaction.RemoveFromList("batches:succeeded", context.BatchId);
					context.Transaction.DecrementCounter("batches:total:succeeded");
				}
				if (context.NewState is BatchSucceededState)
				{
					context.Transaction.InsertToList("batches:succeeded", context.BatchId);
					context.Transaction.TrimList("batches:succeeded", 0, 99);
					context.Transaction.IncrementCounter("batches:total:succeeded");
				}
			}
		}
	}
}
