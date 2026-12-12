using System;
using System.Data;
using System.Threading;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000027 RID: 39
	internal class SqlServerTransactionJob : IFetchedJob, IDisposable
	{
		// Token: 0x060000DD RID: 221 RVA: 0x000054D4 File Offset: 0x000036D4
		public SqlServerTransactionJob([NotNull] SqlServerStorage storage, [NotNull] IDbConnection connection, [NotNull] IDbTransaction transaction, string jobId, string queue)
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
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			this._storage = storage;
			this._connection = connection;
			this._transaction = transaction;
			this.JobId = jobId;
			this.Queue = queue;
			if (!this._storage.IsExistingConnection(this._connection))
			{
				this._timer = new Timer(new TimerCallback(this.ExecuteKeepAliveQuery), null, SqlServerTransactionJob.KeepAliveInterval, SqlServerTransactionJob.KeepAliveInterval);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000055AC File Offset: 0x000037AC
		public string JobId { get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000055B4 File Offset: 0x000037B4
		public string Queue { get; }

		// Token: 0x060000E0 RID: 224 RVA: 0x000055BC File Offset: 0x000037BC
		public void RemoveFromQueue()
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				this._transaction.Commit();
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005608 File Offset: 0x00003808
		public void Requeue()
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				this._transaction.Rollback();
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005654 File Offset: 0x00003854
		public void Dispose()
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				Timer timer = this._timer;
				if (timer != null)
				{
					timer.Dispose();
				}
				this._transaction.Dispose();
				this._storage.ReleaseConnection(this._connection);
				this._connection = null;
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000056D0 File Offset: 0x000038D0
		private void ExecuteKeepAliveQuery(object obj)
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				try
				{
					IDbConnection connection = this._connection;
					if (connection != null)
					{
						connection.Execute("SELECT 1;", null, this._transaction, null, null);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x04000061 RID: 97
		private static readonly TimeSpan KeepAliveInterval = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000062 RID: 98
		private readonly SqlServerStorage _storage;

		// Token: 0x04000063 RID: 99
		private IDbConnection _connection;

		// Token: 0x04000064 RID: 100
		private readonly IDbTransaction _transaction;

		// Token: 0x04000065 RID: 101
		private readonly Timer _timer;

		// Token: 0x04000066 RID: 102
		private readonly object _lockObject = new object();
	}
}
