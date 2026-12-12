using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Batches.States;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	// Token: 0x02000003 RID: 3
	internal class BatchAction : IBatchAction, IBackgroundJobClient, IBatchJobClient
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020C8 File Offset: 0x000002C8
		public BatchAction([NotNull] string batchId, [CanBeNull] IReadOnlyDictionary<string, string> batch, [CanBeNull] IBatchState initialState, [NotNull] JobStorage storage, [NotNull] IBackgroundJobFactory factory)
		{
			if (batchId == null)
			{
				throw new ArgumentNullException("batchId");
			}
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			this._batchId = batchId;
			this._storage = storage;
			this._factory = factory;
			this.Batch = batch;
			this.InitialState = initialState;
			this.BatchedJobs = new ConcurrentQueue<BatchedJob>();
			this.ChildClients = new ConcurrentQueue<BatchAction>();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002142 File Offset: 0x00000342
		[NotNull]
		public string BatchId
		{
			get
			{
				return this._batchId;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000214A File Offset: 0x0000034A
		[CanBeNull]
		public IReadOnlyDictionary<string, string> Batch { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002152 File Offset: 0x00000352
		[CanBeNull]
		public IBatchState InitialState { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000215A File Offset: 0x0000035A
		[NotNull]
		public ConcurrentQueue<BatchedJob> BatchedJobs { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002162 File Offset: 0x00000362
		[NotNull]
		public ConcurrentQueue<BatchAction> ChildClients { get; }

		// Token: 0x06000009 RID: 9 RVA: 0x0000216C File Offset: 0x0000036C
		public string Create(Job job, IState state)
		{
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			string id;
			using (IStorageConnection connection = this._storage.GetConnection())
			{
				CreateContext createContext = new CreateContext(this._storage, connection, job, null);
				createContext.Parameters.Add("BatchId", this._batchId);
				BackgroundJob backgroundJob = this._factory.Create(createContext);
				if (backgroundJob == null)
				{
					throw new InvalidOperationException(string.Format("Can not create a background job for batch '{0}', creation process returned `null`.", this._batchId));
				}
				this.BatchedJobs.Enqueue(new BatchedJob(backgroundJob, state));
				id = backgroundJob.Id;
			}
			return id;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002224 File Offset: 0x00000424
		public bool ChangeState(string jobId, IState state, string fromState)
		{
			throw new NotSupportedException("State change is not supported while creating a batch.");
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002230 File Offset: 0x00000430
		public string Create(Action<IBatchAction> createAction, IBatchState state, string description)
		{
			string text = Guid.NewGuid().ToString();
			Dictionary<string, string> dictionary = new Dictionary<string, string> { 
			{
				"CreatedAt",
				JobHelper.SerializeDateTime(DateTime.UtcNow)
			} };
			if (!string.IsNullOrWhiteSpace(description))
			{
				dictionary.Add("Description", description);
			}
			if (!string.IsNullOrWhiteSpace(this.BatchId))
			{
				dictionary.Add("ParentId", this.BatchId);
			}
			BatchAction batchAction = new BatchAction(text, dictionary, state, this._storage, this._factory);
			createAction(batchAction);
			this.ChildClients.Enqueue(batchAction);
			return text;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022C5 File Offset: 0x000004C5
		public bool Attach(string batchId, Action<IBatchAction> attachAction)
		{
			throw new NotSupportedException("You can't attach background jobs or child batches, while creating a batch.");
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022D1 File Offset: 0x000004D1
		public bool Cancel(string batchId)
		{
			throw new NotSupportedException("Batch cancelling is not supported while creating a batch.");
		}

		// Token: 0x04000001 RID: 1
		private readonly string _batchId;

		// Token: 0x04000002 RID: 2
		private readonly JobStorage _storage;

		// Token: 0x04000003 RID: 3
		private readonly IBackgroundJobFactory _factory;
	}
}
