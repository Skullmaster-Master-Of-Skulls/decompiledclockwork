using System;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.Batches.States
{
	// Token: 0x02000021 RID: 33
	public sealed class BatchStateChangeContext
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00004EAC File Offset: 0x000030AC
		public BatchStateChangeContext([NotNull] JobStorage storage, [NotNull] JobStorageConnection connection, [NotNull] string batchId, [NotNull] IBatchState newState)
			: this(storage, connection, batchId, newState, new string[0])
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004EC0 File Offset: 0x000030C0
		public BatchStateChangeContext([NotNull] JobStorage storage, [NotNull] JobStorageConnection connection, [NotNull] string batchId, [NotNull] IBatchState newState, [CanBeNull] params string[] expectedStates)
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
			if (newState == null)
			{
				throw new ArgumentNullException("newState");
			}
			if (expectedStates == null)
			{
				throw new ArgumentNullException("expectedStates");
			}
			this.Storage = storage;
			this.Connection = connection;
			this.BatchId = batchId;
			this.NewState = newState;
			this.ExpectedStates = expectedStates;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00004F40 File Offset: 0x00003140
		[NotNull]
		public JobStorage Storage { get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004F48 File Offset: 0x00003148
		[NotNull]
		public JobStorageConnection Connection { get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00004F50 File Offset: 0x00003150
		[NotNull]
		public string BatchId { get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00004F58 File Offset: 0x00003158
		[NotNull]
		public IBatchState NewState { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00004F60 File Offset: 0x00003160
		[CanBeNull]
		public string[] ExpectedStates { get; }
	}
}
