using System;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using System.Web.Configuration;
using System.Web.DataAccess;

namespace System.Web.Caching
{
	// Token: 0x02000891 RID: 2193
	internal static class SqlCacheDependencyManager
	{
		// Token: 0x060066F9 RID: 26361 RVA: 0x0016ABE4 File Offset: 0x00168DE4
		internal static string GetMoniterKey(string database, string table)
		{
			if (database.IndexOf(':') != -1)
			{
				database = database.Replace(":", "\\:");
			}
			if (table.IndexOf(':') != -1)
			{
				table = table.Replace(":", "\\:");
			}
			return "b" + database + ":" + table;
		}

		// Token: 0x060066FA RID: 26362 RVA: 0x0016AC3C File Offset: 0x00168E3C
		internal static void Dispose(int waitTimeoutMs)
		{
			try
			{
				DateTime dateTime = DateTime.UtcNow.AddMilliseconds((double)waitTimeoutMs);
				SqlCacheDependencyManager.s_shutdown = true;
				if (SqlCacheDependencyManager.s_DatabaseNotifStates != null && SqlCacheDependencyManager.s_DatabaseNotifStates.Count > 0)
				{
					Hashtable hashtable = SqlCacheDependencyManager.s_DatabaseNotifStates;
					lock (hashtable)
					{
						foreach (object obj in SqlCacheDependencyManager.s_DatabaseNotifStates)
						{
							object value = ((DictionaryEntry)obj).Value;
							if (value != null)
							{
								((DatabaseNotifState)value).Dispose();
							}
						}
					}
					while (SqlCacheDependencyManager.s_activePolling != 0)
					{
						Thread.Sleep(250);
						if (!Debugger.IsAttached && DateTime.UtcNow > dateTime)
						{
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060066FB RID: 26363 RVA: 0x0016AD3C File Offset: 0x00168F3C
		internal static SqlCacheDependencyDatabase GetDatabaseConfig(string database)
		{
			SqlCacheDependencySection sqlCacheDependency = RuntimeConfig.GetAppConfig().SqlCacheDependency;
			object obj = sqlCacheDependency.Databases[database];
			if (obj == null)
			{
				throw new HttpException(SR.GetString("Database_not_found", new object[] { database }));
			}
			return (SqlCacheDependencyDatabase)obj;
		}

		// Token: 0x060066FC RID: 26364 RVA: 0x0016AD84 File Offset: 0x00168F84
		internal static void InitPolling(string database)
		{
			SqlCacheDependencySection sqlCacheDependency = RuntimeConfig.GetAppConfig().SqlCacheDependency;
			if (!sqlCacheDependency.Enabled)
			{
				throw new ConfigurationErrorsException(SR.GetString("Polling_not_enabled_for_sql_cache"), sqlCacheDependency.ElementInformation.Properties["enabled"].Source, sqlCacheDependency.ElementInformation.Properties["enabled"].LineNumber);
			}
			SqlCacheDependencyDatabase databaseConfig = SqlCacheDependencyManager.GetDatabaseConfig(database);
			if (databaseConfig.PollTime == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Polltime_zero_for_database_sql_cache", new object[] { database }), databaseConfig.ElementInformation.Properties["pollTime"].Source, databaseConfig.ElementInformation.Properties["pollTime"].LineNumber);
			}
			if (SqlCacheDependencyManager.s_DatabaseNotifStates.ContainsKey(database))
			{
				return;
			}
			string connectionString = SqlConnectionHelper.GetConnectionString(databaseConfig.ConnectionStringName, true, true);
			if (connectionString == null || connectionString.Length < 1)
			{
				throw new ConfigurationErrorsException(SR.GetString("Connection_string_not_found", new object[] { databaseConfig.ConnectionStringName }), databaseConfig.ElementInformation.Properties["connectionStringName"].Source, databaseConfig.ElementInformation.Properties["connectionStringName"].LineNumber);
			}
			Hashtable hashtable = SqlCacheDependencyManager.s_DatabaseNotifStates;
			lock (hashtable)
			{
				if (!SqlCacheDependencyManager.s_DatabaseNotifStates.ContainsKey(database))
				{
					DatabaseNotifState databaseNotifState = new DatabaseNotifState(database, connectionString, databaseConfig.PollTime);
					databaseNotifState._timer = new Timer(SqlCacheDependencyManager.s_timerCallback, databaseNotifState, 0, databaseConfig.PollTime);
					SqlCacheDependencyManager.s_DatabaseNotifStates.Add(database, databaseNotifState);
				}
			}
		}

		// Token: 0x060066FD RID: 26365 RVA: 0x0016AF34 File Offset: 0x00169134
		private static void PollCallback(object state)
		{
			using (new ApplicationImpersonationContext())
			{
				SqlCacheDependencyManager.PollDatabaseForChanges((DatabaseNotifState)state, true);
			}
		}

		// Token: 0x060066FE RID: 26366 RVA: 0x0016AF70 File Offset: 0x00169170
		internal static void PollDatabaseForChanges(DatabaseNotifState dbState, bool fromTimer)
		{
			SqlDataReader sqlDataReader = null;
			SqlConnection sqlConnection = null;
			SqlCommand sqlCommand = null;
			CacheStoreProvider internalCache = HttpRuntime.Cache.InternalCache;
			bool flag = false;
			Exception ex = null;
			if (SqlCacheDependencyManager.s_shutdown)
			{
				return;
			}
			if (dbState._refCount == 0 && fromTimer && dbState._init)
			{
				return;
			}
			if (Interlocked.CompareExchange(ref dbState._rqInCallback, 1, 0) != 0)
			{
				if (fromTimer)
				{
					return;
				}
				HttpContext httpContext = HttpContext.Current;
				int num;
				if (httpContext == null)
				{
					num = 30;
				}
				else
				{
					num = Math.Max(httpContext.Timeout.Seconds / 3, 30);
				}
				DateTime dateTime = DateTime.UtcNow.Add(new TimeSpan(0, 0, num));
				while (Interlocked.CompareExchange(ref dbState._rqInCallback, 1, 0) != 0)
				{
					Thread.Sleep(250);
					if (SqlCacheDependencyManager.s_shutdown)
					{
						return;
					}
					if (!Debugger.IsAttached && DateTime.UtcNow > dateTime)
					{
						throw new HttpException(SR.GetString("Cant_connect_sql_cache_dep_database_polling", new object[] { dbState._database }));
					}
				}
			}
			try
			{
				try
				{
					Interlocked.Increment(ref SqlCacheDependencyManager.s_activePolling);
					dbState.GetConnection(out sqlConnection, out sqlCommand);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (!SqlCacheDependencyManager.s_shutdown)
					{
						flag = true;
						Hashtable hashtable = (Hashtable)dbState._tables.Clone();
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							int @int = sqlDataReader.GetInt32(1);
							string moniterKey = SqlCacheDependencyManager.GetMoniterKey(dbState._database, @string);
							object obj = internalCache.Get(moniterKey);
							if (obj == null)
							{
								internalCache.Add(moniterKey, @int, new CacheInsertOptions
								{
									Priority = CacheItemPriority.NotRemovable
								});
								dbState._tables.Add(@string, null);
							}
							else if (@int != (int)obj)
							{
								internalCache.Insert(moniterKey, @int, new CacheInsertOptions
								{
									Priority = CacheItemPriority.NotRemovable
								});
							}
							hashtable.Remove(@string);
						}
						foreach (object obj2 in hashtable.Keys)
						{
							dbState._tables.Remove((string)obj2);
							internalCache.Remove(SqlCacheDependencyManager.GetMoniterKey(dbState._database, (string)obj2));
						}
						if (dbState._pollSqlError != 0)
						{
							dbState._pollSqlError = 0;
						}
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
					SqlException ex3 = ex2 as SqlException;
					if (ex3 != null)
					{
						dbState._pollSqlError = ex3.Number;
					}
					else
					{
						dbState._pollSqlError = 0;
					}
				}
				finally
				{
					try
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
						dbState.ReleaseConnection(ref sqlConnection, ref sqlCommand, ex != null);
					}
					catch
					{
					}
					lock (dbState)
					{
						dbState._pollExpt = ex;
						if (dbState._notifEnabled && !flag && ex != null && dbState._pollSqlError == 2812)
						{
							foreach (object obj3 in dbState._tables.Keys)
							{
								try
								{
									internalCache.Remove(SqlCacheDependencyManager.GetMoniterKey(dbState._database, (string)obj3));
								}
								catch
								{
								}
							}
							dbState._tables.Clear();
						}
						dbState._notifEnabled = flag;
						dbState._utcTablesUpdated = DateTime.UtcNow;
					}
					if (!dbState._init)
					{
						dbState._init = true;
					}
					Interlocked.Decrement(ref SqlCacheDependencyManager.s_activePolling);
					Interlocked.Exchange(ref dbState._rqInCallback, 0);
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x060066FF RID: 26367 RVA: 0x0016B3B4 File Offset: 0x001695B4
		internal static void EnsureTableIsRegisteredAndPolled(string database, string table)
		{
			bool flag = false;
			if (HttpRuntime.Cache.InternalCache.Get(SqlCacheDependencyManager.GetMoniterKey(database, table)) != null)
			{
				return;
			}
			SqlCacheDependencyManager.InitPolling(database);
			DatabaseNotifState databaseNotifState = (DatabaseNotifState)SqlCacheDependencyManager.s_DatabaseNotifStates[database];
			if (!databaseNotifState._init)
			{
				HttpContext httpContext = HttpContext.Current;
				int num;
				if (httpContext == null)
				{
					num = 30;
				}
				else
				{
					num = Math.Max(httpContext.Timeout.Seconds / 3, 30);
				}
				DateTime dateTime = DateTime.UtcNow.Add(new TimeSpan(0, 0, num));
				while (!databaseNotifState._init)
				{
					Thread.Sleep(250);
					if (!Debugger.IsAttached && DateTime.UtcNow > dateTime)
					{
						throw new HttpException(SR.GetString("Cant_connect_sql_cache_dep_database_polling", new object[] { database }));
					}
				}
			}
			int num2;
			Exception ex;
			bool notifEnabled;
			for (;;)
			{
				num2 = 0;
				DatabaseNotifState databaseNotifState2 = databaseNotifState;
				DateTime utcTablesUpdated;
				lock (databaseNotifState2)
				{
					ex = databaseNotifState._pollExpt;
					if (ex != null)
					{
						num2 = databaseNotifState._pollSqlError;
					}
					utcTablesUpdated = databaseNotifState._utcTablesUpdated;
					notifEnabled = databaseNotifState._notifEnabled;
				}
				if (ex == null && notifEnabled && databaseNotifState._tables.ContainsKey(table))
				{
					break;
				}
				if (flag || !(DateTime.UtcNow - utcTablesUpdated >= SqlCacheDependencyManager.OneSec))
				{
					goto IL_0142;
				}
				SqlCacheDependencyManager.UpdateDatabaseNotifState(database);
				flag = true;
			}
			return;
			IL_0142:
			if (num2 == 2812)
			{
				ex = null;
			}
			if (ex != null)
			{
				string text;
				if (num2 == 229 || num2 == 262)
				{
					text = "Permission_denied_database_polling";
				}
				else
				{
					text = "Cant_connect_sql_cache_dep_database_polling";
				}
				HttpException ex2 = new HttpException(SR.GetString(text, new object[] { database }), ex);
				ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
				throw ex2;
			}
			if (!notifEnabled)
			{
				throw new DatabaseNotEnabledForNotificationException(SR.GetString("Database_not_enabled_for_notification", new object[] { database }));
			}
			throw new TableNotEnabledForNotificationException(SR.GetString("Table_not_enabled_for_notification", new object[] { table, database }));
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x0016B5AC File Offset: 0x001697AC
		internal static void UpdateDatabaseNotifState(string database)
		{
			using (new ApplicationImpersonationContext())
			{
				SqlCacheDependencyManager.InitPolling(database);
				SqlCacheDependencyManager.PollDatabaseForChanges((DatabaseNotifState)SqlCacheDependencyManager.s_DatabaseNotifStates[database], false);
			}
		}

		// Token: 0x06006701 RID: 26369 RVA: 0x0016B5F8 File Offset: 0x001697F8
		internal static void UpdateAllDatabaseNotifState()
		{
			Hashtable hashtable = SqlCacheDependencyManager.s_DatabaseNotifStates;
			lock (hashtable)
			{
				foreach (object obj in SqlCacheDependencyManager.s_DatabaseNotifStates)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					DatabaseNotifState databaseNotifState = (DatabaseNotifState)dictionaryEntry.Value;
					if (databaseNotifState._init)
					{
						SqlCacheDependencyManager.UpdateDatabaseNotifState((string)dictionaryEntry.Key);
					}
				}
			}
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x0016B69C File Offset: 0x0016989C
		internal static DatabaseNotifState AddRef(string database)
		{
			DatabaseNotifState databaseNotifState = (DatabaseNotifState)SqlCacheDependencyManager.s_DatabaseNotifStates[database];
			Interlocked.Increment(ref databaseNotifState._refCount);
			return databaseNotifState;
		}

		// Token: 0x06006703 RID: 26371 RVA: 0x0016B6C7 File Offset: 0x001698C7
		internal static void Release(DatabaseNotifState dbState)
		{
			Interlocked.Decrement(ref dbState._refCount);
		}

		// Token: 0x04003517 RID: 13591
		internal const bool ENABLED_DEFAULT = true;

		// Token: 0x04003518 RID: 13592
		internal const int POLLTIME_DEFAULT = 60000;

		// Token: 0x04003519 RID: 13593
		internal const int TABLE_NAME_LENGTH = 128;

		// Token: 0x0400351A RID: 13594
		internal const int SQL_EXCEPTION_SP_NOT_FOUND = 2812;

		// Token: 0x0400351B RID: 13595
		internal const int SQL_EXCEPTION_PERMISSION_DENIED_ON_OBJECT = 229;

		// Token: 0x0400351C RID: 13596
		internal const int SQL_EXCEPTION_PERMISSION_DENIED_ON_DATABASE = 262;

		// Token: 0x0400351D RID: 13597
		internal const int SQL_EXCEPTION_PERMISSION_DENIED_ON_USER = 2760;

		// Token: 0x0400351E RID: 13598
		internal const int SQL_EXCEPTION_NO_GRANT_PERMISSION = 4613;

		// Token: 0x0400351F RID: 13599
		internal const int SQL_EXCEPTION_ADHOC = 50000;

		// Token: 0x04003520 RID: 13600
		private const char CacheKeySeparatorChar = ':';

		// Token: 0x04003521 RID: 13601
		private const string CacheKeySeparator = ":";

		// Token: 0x04003522 RID: 13602
		private const string CacheKeySeparatorEscaped = "\\:";

		// Token: 0x04003523 RID: 13603
		internal const string SQL_CUSTOM_ERROR_TABLE_NOT_FOUND = "00000001";

		// Token: 0x04003524 RID: 13604
		internal const string SQL_NOTIF_TABLE = "AspNet_SqlCacheTablesForChangeNotification";

		// Token: 0x04003525 RID: 13605
		internal const string SQL_POLLING_SP = "AspNet_SqlCachePollingStoredProcedure";

		// Token: 0x04003526 RID: 13606
		internal const string SQL_POLLING_SP_DBO = "dbo.AspNet_SqlCachePollingStoredProcedure";

		// Token: 0x04003527 RID: 13607
		internal static TimeSpan OneSec = new TimeSpan(0, 0, 1);

		// Token: 0x04003528 RID: 13608
		internal static Hashtable s_DatabaseNotifStates = new Hashtable();

		// Token: 0x04003529 RID: 13609
		private static TimerCallback s_timerCallback = new TimerCallback(SqlCacheDependencyManager.PollCallback);

		// Token: 0x0400352A RID: 13610
		private static int s_activePolling = 0;

		// Token: 0x0400352B RID: 13611
		private static bool s_shutdown = false;
	}
}
