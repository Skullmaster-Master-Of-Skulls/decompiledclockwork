using System;
using Hangfire.Annotations;
using Hangfire.Batches.States;

namespace Hangfire.Batches.Client
{
	// Token: 0x02000040 RID: 64
	public sealed class BatchFactory : IBatchFactory
	{
		// Token: 0x0600017B RID: 379 RVA: 0x0000B4F3 File Offset: 0x000096F3
		public BatchFactory()
			: this(new BatchStateMachine())
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000B500 File Offset: 0x00009700
		internal BatchFactory([NotNull] IBatchStateMachine stateMachine)
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			this._stateMachine = stateMachine;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000B520 File Offset: 0x00009720
		public void Create(BatchCreateContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (context.BatchedBatches != null)
			{
				foreach (BatchedBatch batchedBatch in context.BatchedBatches)
				{
					this.Create(new BatchCreateContext(context.Storage, context.Connection, context.Transaction, batchedBatch.BatchId, batchedBatch.Batch, batchedBatch.BatchedJobs, batchedBatch.BatchedBatches, batchedBatch.InitialState, context.JobStates, context.BatchStates));
				}
			}
			context.Transaction.SetRangeInHash(string.Format("batch:{0}", context.BatchId), context.Batch);
			if (!context.Batch.ContainsKey("ParentId"))
			{
				this._stateMachine.ApplyState(new ApplyBatchStateContext(context, new CachedStateConnection(context.Connection, context.JobStates, context.BatchStates)));
			}
		}

		// Token: 0x0400008E RID: 142
		private readonly IBatchStateMachine _stateMachine;
	}
}
