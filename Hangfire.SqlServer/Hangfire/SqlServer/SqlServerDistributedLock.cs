using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Threading;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x02000028 RID: 40
	public class SqlServerDistributedLock : IDisposable
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00005770 File Offset: 0x00003970
		[Obsolete("Don't use this class directly, use SqlServerConnection.AcquireDistributedLock instead as it provides better safety. Will be removed in 2.0.0.")]
		public SqlServerDistributedLock([NotNull] SqlServerStorage storage, [NotNull] string resource, TimeSpan timeout)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (string.IsNullOrEmpty(resource))
			{
				throw new ArgumentNullException("resource");
			}
			this._storage = storage;
			this._resource = resource;
			if (!SqlServerDistributedLock.AcquiredLocks.Value.ContainsKey(this._resource) || SqlServerDistributedLock.AcquiredLocks.Value[this._resource] == 0)
			{
				this._connection = storage.CreateAndOpenConnection();
				try
				{
					SqlServerDistributedLock.Acquire(this._connection, this._resource, timeout);
				}
				catch (Exception)
				{
					storage.ReleaseConnection(this._connection);
					throw;
				}
				if (!this._storage.IsExistingConnection(this._connection))
				{
					this._timer = new Timer(new TimerCallback(this.ExecuteKeepAliveQuery), null, SqlServerDistributedLock.KeepAliveInterval, SqlServerDistributedLock.KeepAliveInterval);
				}
				SqlServerDistributedLock.AcquiredLocks.Value[this._resource] = 1;
				return;
			}
			Dictionary<string, int> value = SqlServerDistributedLock.AcquiredLocks.Value;
			string resource2 = this._resource;
			int num = value[resource2];
			value[resource2] = num + 1;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000058AC File Offset: 0x00003AAC
		public void Dispose()
		{
			if (this._completed)
			{
				return;
			}
			this._completed = true;
			if (!SqlServerDistributedLock.AcquiredLocks.Value.ContainsKey(this._resource))
			{
				return;
			}
			Dictionary<string, int> value = SqlServerDistributedLock.AcquiredLocks.Value;
			string resource = this._resource;
			int num = value[resource];
			value[resource] = num - 1;
			if (SqlServerDistributedLock.AcquiredLocks.Value[this._resource] != 0)
			{
				return;
			}
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				try
				{
					SqlServerDistributedLock.AcquiredLocks.Value.Remove(this._resource);
					Timer timer = this._timer;
					if (timer != null)
					{
						timer.Dispose();
					}
					if (this._connection.State == ConnectionState.Open)
					{
						SqlServerDistributedLock.Release(this._connection, this._resource);
					}
				}
				finally
				{
					this._storage.ReleaseConnection(this._connection);
					this._connection = null;
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000059CC File Offset: 0x00003BCC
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
						connection.Execute("SELECT 1;", null, null, null, null);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005A50 File Offset: 0x00003C50
		internal static void Acquire(IDbConnection connection, string resource, TimeSpan timeout)
		{
			if (connection.State != ConnectionState.Open)
			{
				throw new InvalidOperationException("Connection must be open before acquiring a distributed lock.");
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			long num = (long)Math.Min(SqlServerDistributedLock.LockTimeout.TotalMilliseconds, timeout.TotalMilliseconds);
			int num2;
			for (;;)
			{
				DynamicParameters dynamicParameters = new DynamicParameters();
				dynamicParameters.Add("@Resource", resource, null, null, null, null, null);
				dynamicParameters.Add("@DbPrincipal", "public", null, null, null, null, null);
				dynamicParameters.Add("@LockMode", "Exclusive", null, null, null, null, null);
				dynamicParameters.Add("@LockOwner", "Session", null, null, null, null, null);
				dynamicParameters.Add("@LockTimeout", num, null, null, null, null, null);
				dynamicParameters.Add("@Result", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.ReturnValue), null, null, null);
				connection.Execute("sp_getapplock", dynamicParameters, null, new int?((int)(num / 1000L) + 5), new CommandType?(CommandType.StoredProcedure));
				num2 = dynamicParameters.Get<int>("@Result");
				if (num2 >= 0)
				{
					break;
				}
				if (num2 == -999)
				{
					goto Block_3;
				}
				if (!(stopwatch.Elapsed < timeout))
				{
					goto Block_5;
				}
			}
			return;
			Block_3:
			throw new SqlServerDistributedLockException(string.Format("Could not place a lock on the resource '{0}': {1}.", resource, SqlServerDistributedLock.LockErrorMessages.ContainsKey(num2) ? SqlServerDistributedLock.LockErrorMessages[num2] : string.Format("Server returned the '{0}' error.", num2)));
			Block_5:
			throw new DistributedLockTimeoutException(resource);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005CC0 File Offset: 0x00003EC0
		internal static void Release(IDbConnection connection, string resource)
		{
			DynamicParameters dynamicParameters = new DynamicParameters();
			dynamicParameters.Add("@Resource", resource, null, null, null, null, null);
			dynamicParameters.Add("@LockOwner", "Session", null, null, null, null, null);
			dynamicParameters.Add("@Result", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.ReturnValue), null, null, null);
			connection.Execute("sp_releaseapplock", dynamicParameters, null, null, new CommandType?(CommandType.StoredProcedure));
			int num = dynamicParameters.Get<int>("@Result");
			if (num < 0)
			{
				throw new SqlServerDistributedLockException(string.Format("Could not release a lock on the resource '{0}': Server returned the '{1}' error.", resource, num));
			}
		}

		// Token: 0x04000069 RID: 105
		private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(5.0);

		// Token: 0x0400006A RID: 106
		private const string LockMode = "Exclusive";

		// Token: 0x0400006B RID: 107
		private const string LockOwner = "Session";

		// Token: 0x0400006C RID: 108
		private static readonly TimeSpan KeepAliveInterval = TimeSpan.FromMinutes(1.0);

		// Token: 0x0400006D RID: 109
		private static readonly IDictionary<int, string> LockErrorMessages = new Dictionary<int, string>
		{
			{ -1, "The lock request timed out" },
			{ -2, "The lock request was canceled" },
			{ -3, "The lock request was chosen as a deadlock victim" },
			{ -999, "Indicates a parameter validation or other call error" }
		};

		// Token: 0x0400006E RID: 110
		private static readonly ThreadLocal<Dictionary<string, int>> AcquiredLocks = new ThreadLocal<Dictionary<string, int>>(() => new Dictionary<string, int>());

		// Token: 0x0400006F RID: 111
		private IDbConnection _connection;

		// Token: 0x04000070 RID: 112
		private readonly SqlServerStorage _storage;

		// Token: 0x04000071 RID: 113
		private readonly string _resource;

		// Token: 0x04000072 RID: 114
		private readonly Timer _timer;

		// Token: 0x04000073 RID: 115
		private readonly object _lockObject = new object();

		// Token: 0x04000074 RID: 116
		private bool _completed;
	}
}
