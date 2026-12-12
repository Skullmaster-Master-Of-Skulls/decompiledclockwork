using System;
using System.Data.Common;
using System.Threading;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Logging;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000025 RID: 37
	internal class SqlServerTimeoutJob : IFetchedJob, IDisposable
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00004D9C File Offset: 0x00002F9C
		public SqlServerTimeoutJob([NotNull] SqlServerStorage storage, long id, [NotNull] string jobId, [NotNull] string queue)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			this._storage = storage;
			this.Id = id;
			this.JobId = jobId;
			this.Queue = queue;
			if (storage.SlidingInvisibilityTimeout != null)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(storage.SlidingInvisibilityTimeout.Value.TotalSeconds / 5.0);
				this._timer = new Timer(new TimerCallback(this.ExecuteKeepAliveQuery), null, timeSpan, timeSpan);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004E64 File Offset: 0x00003064
		public long Id { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00004E6C File Offset: 0x0000306C
		public string JobId { get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004E74 File Offset: 0x00003074
		public string Queue { get; }

		// Token: 0x060000CF RID: 207 RVA: 0x00004E7C File Offset: 0x0000307C
		public void RemoveFromQueue()
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this._storage.UseConnection(null, delegate(DbConnection connection)
				{
					connection.Execute(string.Format("delete from {0}.JobQueue where Id = @id", this._storage.SchemaName), new
					{
						id = this.Id
					}, null, this._storage.CommandTimeout, null);
				});
				this._removedFromQueue = true;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004EDC File Offset: 0x000030DC
		public void Requeue()
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this._storage.UseConnection(null, delegate(DbConnection connection)
				{
					connection.Execute(string.Format("update {0}.JobQueue set FetchedAt = null where Id = @id", this._storage.SchemaName), new
					{
						id = this.Id
					}, null, this._storage.CommandTimeout, null);
				});
				this._requeued = true;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004F3C File Offset: 0x0000313C
		public void Dispose()
		{
			if (this._disposed)
			{
				return;
			}
			this._disposed = true;
			Timer timer = this._timer;
			if (timer != null)
			{
				timer.Dispose();
			}
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				if (!this._removedFromQueue && !this._requeued)
				{
					this.Requeue();
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004FC4 File Offset: 0x000031C4
		private void ExecuteKeepAliveQuery(object obj)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				if (!this._requeued && !this._removedFromQueue)
				{
					try
					{
						this._storage.UseConnection(null, delegate(DbConnection connection)
						{
							connection.Execute(string.Format("update {0}.JobQueue set FetchedAt = getutcdate() where Id = @id", this._storage.SchemaName), new
							{
								id = this.Id
							}, null, this._storage.CommandTimeout, null);
						});
						SqlServerTimeoutJob.Logger.Trace(string.Format("Keep-alive query for message {0} sent", this.Id));
					}
					catch (Exception ex)
					{
						SqlServerTimeoutJob.Logger.DebugException(string.Format("Unable to execute keep-alive query for message {0}", this.Id), ex);
					}
				}
			}
		}

		// Token: 0x04000054 RID: 84
		private static readonly ILog Logger = LogProvider.GetLogger(typeof(SqlServerTimeoutJob));

		// Token: 0x04000055 RID: 85
		private readonly object _syncRoot = new object();

		// Token: 0x04000056 RID: 86
		private readonly SqlServerStorage _storage;

		// Token: 0x04000057 RID: 87
		private readonly Timer _timer;

		// Token: 0x04000058 RID: 88
		private bool _disposed;

		// Token: 0x04000059 RID: 89
		private bool _removedFromQueue;

		// Token: 0x0400005A RID: 90
		private bool _requeued;
	}
}
