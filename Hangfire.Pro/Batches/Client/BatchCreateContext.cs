using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Batches.States;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Batches.Client
{
	// Token: 0x0200003F RID: 63
	public class BatchCreateContext
	{
		// Token: 0x06000170 RID: 368 RVA: 0x0000B3DC File Offset: 0x000095DC
		public BatchCreateContext([NotNull] JobStorage storage, [NotNull] JobStorageConnection connection, [NotNull] JobStorageTransaction transaction, [NotNull] string batchId, [NotNull] IReadOnlyDictionary<string, string> batch, [NotNull] IReadOnlyCollection<BatchedJob> batchedJobs, [NotNull] IReadOnlyCollection<BatchedBatch> batchedBatches, [NotNull] IBatchState initialState, [NotNull] IDictionary<string, IState> jobStates, [NotNull] IDictionary<string, IBatchState> batchStates)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (batch == null)
			{
				throw new ArgumentNullException("batch");
			}
			if (batchedJobs == null)
			{
				throw new ArgumentNullException("batchedJobs");
			}
			if (batchedBatches == null)
			{
				throw new ArgumentNullException("batchedBatches");
			}
			if (initialState == null)
			{
				throw new ArgumentNullException("initialState");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.Transaction = transaction;
			this.BatchId = batchId;
			this.Batch = batch;
			this.BatchedJobs = batchedJobs;
			this.BatchedBatches = batchedBatches;
			this.InitialState = initialState;
			this.JobStates = jobStates;
			this.BatchStates = batchStates;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000B4A3 File Offset: 0x000096A3
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000B4AB File Offset: 0x000096AB
		[NotNull]
		public JobStorageConnection Connection { get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000B4B3 File Offset: 0x000096B3
		[NotNull]
		public JobStorageTransaction Transaction { get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000B4BB File Offset: 0x000096BB
		[NotNull]
		public string BatchId { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000B4C3 File Offset: 0x000096C3
		[NotNull]
		public IReadOnlyDictionary<string, string> Batch { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000B4CB File Offset: 0x000096CB
		[NotNull]
		public IReadOnlyCollection<BatchedJob> BatchedJobs { get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000B4D3 File Offset: 0x000096D3
		[NotNull]
		public IReadOnlyCollection<BatchedBatch> BatchedBatches { get; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000B4DB File Offset: 0x000096DB
		[NotNull]
		public IBatchState InitialState { get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000B4E3 File Offset: 0x000096E3
		[NotNull]
		public IDictionary<string, IState> JobStates { get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000B4EB File Offset: 0x000096EB
		[NotNull]
		public IDictionary<string, IBatchState> BatchStates { get; }
	}
}
