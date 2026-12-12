using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.Batches.States
{
	// Token: 0x0200001A RID: 26
	public sealed class BatchAttachContext
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00004C28 File Offset: 0x00002E28
		public BatchAttachContext([NotNull] JobStorage storage, [NotNull] JobStorageConnection connection, [NotNull] string batchId, [NotNull] IReadOnlyCollection<BatchedJob> batchedJobs, [NotNull] IReadOnlyCollection<BatchedBatch> batchedBatches)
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
			if (batchedJobs == null)
			{
				throw new ArgumentNullException("batchedJobs");
			}
			if (batchedBatches == null)
			{
				throw new ArgumentNullException("batchedBatches");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.BatchId = batchId;
			this.BatchedJobs = batchedJobs;
			this.BatchedBatches = batchedBatches;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004CA8 File Offset: 0x00002EA8
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[NotNull]
		public JobStorageConnection Connection { get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004CB8 File Offset: 0x00002EB8
		[NotNull]
		public string BatchId { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004CC0 File Offset: 0x00002EC0
		[NotNull]
		public IReadOnlyCollection<BatchedJob> BatchedJobs { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[NotNull]
		public IReadOnlyCollection<BatchedBatch> BatchedBatches { get; }
	}
}
