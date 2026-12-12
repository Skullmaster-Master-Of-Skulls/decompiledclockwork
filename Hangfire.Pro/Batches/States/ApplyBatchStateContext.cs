using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Batches.Client;
using Hangfire.Storage;

namespace Hangfire.Batches.States
{
	// Token: 0x02000019 RID: 25
	public sealed class ApplyBatchStateContext
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00004A90 File Offset: 0x00002C90
		internal ApplyBatchStateContext([NotNull] BatchCreateContext context, [NotNull] CachedStateConnection connection)
			: this(context.Storage, connection, context.Transaction, context.BatchId, context.Batch, null, context.InitialState, context.BatchedJobs, context.BatchedBatches)
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004AD0 File Offset: 0x00002CD0
		internal ApplyBatchStateContext([NotNull] BatchStateChangeContext context, [NotNull] CachedStateConnection connection, [NotNull] JobStorageTransaction transaction, [NotNull] IReadOnlyDictionary<string, string> batch, [NotNull] IBatchState currentState)
			: this(context.Storage, connection, transaction, context.BatchId, batch, currentState, context.NewState, null, null)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004B00 File Offset: 0x00002D00
		internal ApplyBatchStateContext([NotNull] JobStorage storage, [NotNull] CachedStateConnection connection, [NotNull] JobStorageTransaction transaction, [NotNull] string batchId, [NotNull] IReadOnlyDictionary<string, string> batch, [CanBeNull] IBatchState oldState, [NotNull] IBatchState newState, [CanBeNull] IReadOnlyCollection<BatchedJob> batchedJobs, [CanBeNull] IReadOnlyCollection<BatchedBatch> batchedBatches)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (transaction == null)
			{
				throw new ArgumentNullException("transaction");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (batch == null)
			{
				throw new ArgumentNullException("batch");
			}
			if (newState == null)
			{
				throw new ArgumentNullException("newState");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.Transaction = transaction;
			this.BatchId = batchId;
			this.Batch = batch;
			this.OldState = oldState;
			this.NewState = newState;
			this.ExpirationTimeout = ApplyBatchStateContext.DefaultBatchExpirationTime;
			this.BatchedJobs = batchedJobs;
			this.BatchedBatches = batchedBatches;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004BBA File Offset: 0x00002DBA
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004BC2 File Offset: 0x00002DC2
		[NotNull]
		internal CachedStateConnection Connection { get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004BCA File Offset: 0x00002DCA
		[NotNull]
		public JobStorageTransaction Transaction { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004BD2 File Offset: 0x00002DD2
		[NotNull]
		public string BatchId { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004BDA File Offset: 0x00002DDA
		[NotNull]
		public IReadOnlyDictionary<string, string> Batch { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004BE2 File Offset: 0x00002DE2
		[CanBeNull]
		public IBatchState OldState { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004BEA File Offset: 0x00002DEA
		[NotNull]
		public IBatchState NewState { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004BF2 File Offset: 0x00002DF2
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00004BFA File Offset: 0x00002DFA
		public TimeSpan ExpirationTimeout { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00004C03 File Offset: 0x00002E03
		[CanBeNull]
		public IReadOnlyCollection<BatchedJob> BatchedJobs { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004C0B File Offset: 0x00002E0B
		[CanBeNull]
		public IReadOnlyCollection<BatchedBatch> BatchedBatches { get; }

		// Token: 0x04000030 RID: 48
		internal static TimeSpan DefaultBatchExpirationTime = TimeSpan.FromDays(7.0);
	}
}
