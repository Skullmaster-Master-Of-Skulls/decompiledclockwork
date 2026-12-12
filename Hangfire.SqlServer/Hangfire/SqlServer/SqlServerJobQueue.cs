using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Threading;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000026 RID: 38
	internal class SqlServerJobQueue : IPersistentJobQueue
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00005194 File Offset: 0x00003394
		public SqlServerJobQueue([NotNull] SqlServerStorage storage, SqlServerStorageOptions options)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._storage = storage;
			this._options = options;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000051CC File Offset: 0x000033CC
		[NotNull]
		public IFetchedJob Dequeue(string[] queues, CancellationToken cancellationToken)
		{
			if (queues == null)
			{
				throw new ArgumentNullException("queues");
			}
			if (queues.Length == 0)
			{
				throw new ArgumentException("Queue array must be non-empty.", "queues");
			}
			if (this._options.SlidingInvisibilityTimeout != null)
			{
				return this.DequeueUsingSlidingInvisibilityTimeout(queues, cancellationToken);
			}
			return this.DequeueUsingTransaction(queues, cancellationToken);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005230 File Offset: 0x00003430
		public void Enqueue(IDbConnection connection, string queue, string jobId)
		{
			string text = string.Format("insert into [{0}].JobQueue (JobId, Queue) values (@jobId, @queue)", this._storage.SchemaName);
			connection.Execute(text, new
			{
				jobId = long.Parse(jobId),
				queue = queue
			}, null, this._storage.CommandTimeout, null);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005280 File Offset: 0x00003480
		private SqlServerTimeoutJob DequeueUsingSlidingInvisibilityTimeout(string[] queues, CancellationToken cancellationToken)
		{
			if (queues == null)
			{
				throw new ArgumentNullException("queues");
			}
			if (queues.Length == 0)
			{
				throw new ArgumentException("Queue array must be non-empty.", "queues");
			}
			SqlServerJobQueue.FetchedJob fetchedJob = null;
			string fetchJobSqlTemplate = string.Format("\nset transaction isolation level read committed\nupdate top (1) JQ\nset FetchedAt = GETUTCDATE()\noutput INSERTED.Id, INSERTED.JobId, INSERTED.Queue\nfrom [{0}].JobQueue JQ with (readpast, updlock, rowlock, forceseek)\nwhere Queue in @queues and\n(FetchedAt is null or FetchedAt < DATEADD(second, @timeout, GETUTCDATE()))", this._storage.SchemaName);
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				this._storage.UseConnection(null, delegate(DbConnection connection)
				{
					fetchedJob = connection.Query<SqlServerJobQueue.FetchedJob>(fetchJobSqlTemplate, new
					{
						queues = queues,
						timeout = this._options.SlidingInvisibilityTimeout.Value.Negate().TotalSeconds
					}, null, true, null, null).SingleOrDefault<SqlServerJobQueue.FetchedJob>();
				});
				if (fetchedJob != null)
				{
					break;
				}
				WaitHandle.WaitAny(new WaitHandle[]
				{
					cancellationToken.WaitHandle,
					SqlServerJobQueue.NewItemInQueueEvent
				}, this._options.QueuePollInterval);
				cancellationToken.ThrowIfCancellationRequested();
			}
			return new SqlServerTimeoutJob(this._storage, fetchedJob.Id, fetchedJob.JobId.ToString(CultureInfo.InvariantCulture), fetchedJob.Queue);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005394 File Offset: 0x00003594
		private SqlServerTransactionJob DequeueUsingTransaction(string[] queues, CancellationToken cancellationToken)
		{
			SqlServerJobQueue.FetchedJob fetchedJob = null;
			DbTransaction dbTransaction = null;
			string text = string.Format("delete top (1) JQ\noutput DELETED.Id, DELETED.JobId, DELETED.Queue\nfrom [{0}].JobQueue JQ with (readpast, updlock, rowlock, forceseek)\nwhere Queue in @queues and (FetchedAt is null or FetchedAt < DATEADD(second, @timeout, GETUTCDATE()))", this._storage.SchemaName);
			SqlServerTransactionJob sqlServerTransactionJob;
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				DbConnection dbConnection = this._storage.CreateAndOpenConnection();
				try
				{
					dbTransaction = dbConnection.BeginTransaction(IsolationLevel.ReadCommitted);
					fetchedJob = dbConnection.Query<SqlServerJobQueue.FetchedJob>(text, new
					{
						queues = queues,
						timeout = this._options.InvisibilityTimeout.Negate().TotalSeconds
					}, dbTransaction, true, this._storage.CommandTimeout, null).SingleOrDefault<SqlServerJobQueue.FetchedJob>();
					if (fetchedJob != null)
					{
						sqlServerTransactionJob = new SqlServerTransactionJob(this._storage, dbConnection, dbTransaction, fetchedJob.JobId.ToString(CultureInfo.InvariantCulture), fetchedJob.Queue);
						break;
					}
				}
				finally
				{
					if (fetchedJob == null)
					{
						if (dbTransaction != null)
						{
							dbTransaction.Dispose();
						}
						dbTransaction = null;
						this._storage.ReleaseConnection(dbConnection);
					}
				}
				WaitHandle.WaitAny(new WaitHandle[]
				{
					cancellationToken.WaitHandle,
					SqlServerJobQueue.NewItemInQueueEvent
				}, this._options.QueuePollInterval);
				cancellationToken.ThrowIfCancellationRequested();
			}
			return sqlServerTransactionJob;
		}

		// Token: 0x0400005E RID: 94
		internal static readonly AutoResetEvent NewItemInQueueEvent = new AutoResetEvent(true);

		// Token: 0x0400005F RID: 95
		private readonly SqlServerStorage _storage;

		// Token: 0x04000060 RID: 96
		private readonly SqlServerStorageOptions _options;

		// Token: 0x02000053 RID: 83
		[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
		private class FetchedJob
		{
			// Token: 0x17000091 RID: 145
			// (get) Token: 0x06000337 RID: 823 RVA: 0x00011EF0 File Offset: 0x000100F0
			// (set) Token: 0x06000338 RID: 824 RVA: 0x00011EF8 File Offset: 0x000100F8
			public long Id { get; set; }

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000339 RID: 825 RVA: 0x00011F04 File Offset: 0x00010104
			// (set) Token: 0x0600033A RID: 826 RVA: 0x00011F0C File Offset: 0x0001010C
			public long JobId { get; set; }

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x0600033B RID: 827 RVA: 0x00011F18 File Offset: 0x00010118
			// (set) Token: 0x0600033C RID: 828 RVA: 0x00011F20 File Offset: 0x00010120
			public string Queue { get; set; }
		}
	}
}
