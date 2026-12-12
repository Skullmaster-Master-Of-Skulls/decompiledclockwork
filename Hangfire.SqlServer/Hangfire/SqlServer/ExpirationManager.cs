using System;
using System.Data.Common;
using System.Data.SqlClient;
using System.Threading;
using Hangfire.Logging;
using Hangfire.Server;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x0200001E RID: 30
	internal class ExpirationManager : IServerComponent, IServerProcess
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00004390 File Offset: 0x00002590
		public ExpirationManager(SqlServerStorage storage, TimeSpan checkInterval)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			this._storage = storage;
			this._checkInterval = checkInterval;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000043B8 File Offset: 0x000025B8
		public void Execute(CancellationToken cancellationToken)
		{
			string[] processedTables = ExpirationManager.ProcessedTables;
			for (int i = 0; i < processedTables.Length; i++)
			{
				string table = processedTables[i];
				ExpirationManager.Logger.Debug(string.Format("Removing outdated records from the '{0}' table...", table));
				this.UseConnectionDistributedLock(this._storage, delegate(DbConnection connection)
				{
					int num;
					do
					{
						num = ExpirationManager.ExecuteNonQuery(connection, ExpirationManager.GetQuery(this._storage.SchemaName, table), cancellationToken, new SqlParameter[]
						{
							new SqlParameter("@count", 1000),
							new SqlParameter("@now", DateTime.UtcNow)
						});
					}
					while (num == 1000);
				});
				ExpirationManager.Logger.Trace(string.Format("Outdated records removed from the '{0}' table.", table));
			}
			cancellationToken.WaitHandle.WaitOne(this._checkInterval);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004474 File Offset: 0x00002674
		public override string ToString()
		{
			return base.GetType().ToString();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004484 File Offset: 0x00002684
		private void UseConnectionDistributedLock(SqlServerStorage storage, Action<DbConnection> action)
		{
			try
			{
				storage.UseConnection(null, delegate(DbConnection connection)
				{
					SqlServerDistributedLock.Acquire(connection, "locks:expirationmanager", ExpirationManager.DefaultLockTimeout);
					try
					{
						action(connection);
					}
					finally
					{
						SqlServerDistributedLock.Release(connection, "locks:expirationmanager");
					}
				});
			}
			catch (DistributedLockTimeoutException ex) when (ex.Resource == "locks:expirationmanager")
			{
				ExpirationManager.Logger.Log(LogLevel.Debug, () => string.Format("An exception was thrown during acquiring distributed lock on the {0} resource within {1} seconds. Outdated records were not removed.\nIt will be retried in {2} seconds.", "locks:expirationmanager", ExpirationManager.DefaultLockTimeout.TotalSeconds, this._checkInterval.TotalSeconds), ex);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004510 File Offset: 0x00002710
		private static string GetQuery(string schemaName, string table)
		{
			return string.Format("set transaction isolation level read committed;\ndelete top (@count) from [{0}].[{1}] with (readpast) \nwhere ExpireAt < @now\noption (loop join, optimize for (@count = 20000));", schemaName, table);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004520 File Offset: 0x00002720
		private static int ExecuteNonQuery(DbConnection connection, string commandText, CancellationToken cancellationToken, params SqlParameter[] parameters)
		{
			int num;
			using (DbCommand dbCommand = connection.CreateCommand())
			{
				dbCommand.CommandText = commandText;
				dbCommand.Parameters.AddRange(parameters);
				dbCommand.CommandTimeout = 0;
				using (cancellationToken.Register(delegate(object state)
				{
					((SqlCommand)state).Cancel();
				}, dbCommand))
				{
					try
					{
						num = dbCommand.ExecuteNonQuery();
					}
					catch (SqlException obj) when (cancellationToken.IsCancellationRequested)
					{
						num = 0;
					}
				}
			}
			return num;
		}

		// Token: 0x04000039 RID: 57
		private static readonly ILog Logger = LogProvider.For<ExpirationManager>();

		// Token: 0x0400003A RID: 58
		private const string DistributedLockKey = "locks:expirationmanager";

		// Token: 0x0400003B RID: 59
		private static readonly TimeSpan DefaultLockTimeout = TimeSpan.FromMinutes(5.0);

		// Token: 0x0400003C RID: 60
		private const int NumberOfRecordsInSinglePass = 1000;

		// Token: 0x0400003D RID: 61
		private static readonly string[] ProcessedTables = new string[] { "AggregatedCounter", "Job", "List", "Set", "Hash" };

		// Token: 0x0400003E RID: 62
		private readonly SqlServerStorage _storage;

		// Token: 0x0400003F RID: 63
		private readonly TimeSpan _checkInterval;
	}
}
