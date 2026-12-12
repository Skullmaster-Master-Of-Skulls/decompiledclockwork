using System;
using System.Collections.Generic;
using Hangfire.Batches.States;

namespace Hangfire.Batches
{
	// Token: 0x02000011 RID: 17
	public class BatchedBatch
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003CFC File Offset: 0x00001EFC
		public BatchedBatch(string batchId, IReadOnlyDictionary<string, string> batch, IBatchState initialState, IReadOnlyCollection<BatchedJob> batchedJobs, IReadOnlyCollection<BatchedBatch> batchedBatches)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (batch == null)
			{
				throw new ArgumentNullException("batch");
			}
			if (initialState == null)
			{
				throw new ArgumentNullException("initialState");
			}
			this.BatchId = batchId;
			this.Batch = batch;
			this.InitialState = initialState;
			this.BatchedJobs = batchedJobs;
			this.BatchedBatches = batchedBatches;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003D5E File Offset: 0x00001F5E
		public string BatchId { get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003D66 File Offset: 0x00001F66
		public IReadOnlyDictionary<string, string> Batch { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003D6E File Offset: 0x00001F6E
		public IBatchState InitialState { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003D76 File Offset: 0x00001F76
		public IReadOnlyCollection<BatchedJob> BatchedJobs { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003D7E File Offset: 0x00001F7E
		public IReadOnlyCollection<BatchedBatch> BatchedBatches { get; }
	}
}
