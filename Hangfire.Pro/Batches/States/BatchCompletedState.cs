using System;
using Newtonsoft.Json;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001D RID: 29
	internal sealed class BatchCompletedState : IBatchState
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004DAE File Offset: 0x00002FAE
		[JsonIgnore]
		public string Name
		{
			get
			{
				return BatchCompletedState.StateName;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004DB5 File Offset: 0x00002FB5
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00004DBD File Offset: 0x00002FBD
		public string Reason { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004DC6 File Offset: 0x00002FC6
		[JsonIgnore]
		public CreatedJobAction Action
		{
			get
			{
				return CreatedJobAction.None;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004DC9 File Offset: 0x00002FC9
		[JsonIgnore]
		public bool IsFinal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004DCC File Offset: 0x00002FCC
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public DateTime CreatedAt { get; set; }

		// Token: 0x0400004A RID: 74
		public static readonly string StateName = "Completed";

		// Token: 0x0200004C RID: 76
		internal class Filter : IApplyBatchStateFilter
		{
			// Token: 0x060001B2 RID: 434 RVA: 0x0000BB30 File Offset: 0x00009D30
			public void OnStateApplied(ApplyBatchStateContext context)
			{
				if (context.OldState is BatchCompletedState)
				{
					context.Transaction.RemoveFromList("batches:completed", context.BatchId);
					context.Transaction.DecrementCounter("batches:total:completed");
				}
				if (context.NewState is BatchCompletedState)
				{
					context.Transaction.InsertToList("batches:completed", context.BatchId);
					context.Transaction.TrimList("batches:completed", 0, 99);
					context.Transaction.IncrementCounter("batches:total:completed");
				}
			}
		}
	}
}
