using System;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Caching
{
	/// <summary>Establishes a relationship between an item stored in an ASP.NET application's <see cref="T:System.Web.Caching.Cache" /> object and either a specific SQL Server database table or the results of a SQL Server 2005 query. This class cannot be inherited.</summary>
	// Token: 0x0200088D RID: 2189
	public sealed class SqlCacheDependency : CacheDependency
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.SqlCacheDependency" /> class, using the supplied parameters to create a cache-key dependency.</summary>
		/// <param name="databaseEntryName">The name of a database defined in the databases element of the application's Web.config file. </param>
		/// <param name="tableName">The name of the database table that the <see cref="T:System.Web.Caching.SqlCacheDependency" /> is associated with. </param>
		/// <exception cref="T:System.Web.HttpException">The internal check for <see cref="T:System.Data.SqlClient.SqlClientPermission" /> failed.- or -The <paramref name="databaseEntryName" /> was not found in the list of databases configured for table-based notifications.- or -The <see cref="T:System.Web.Caching.SqlCacheDependency" /> object could not connect to the database during initialization.- or -The <see cref="T:System.Web.Caching.SqlCacheDependency" /> object encountered a permission-denied error either on the database or on the database stored procedures that support the <see cref="T:System.Web.Caching.SqlCacheDependency" /> object.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tableName" /> parameter is <see cref="F:System.String.Empty" />.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Polling is not enabled for the <see cref="T:System.Web.Caching.SqlCacheDependency" />. - or -The polling interval is not correctly configured.- or -No connection string was specified in the application's configuration file.- or -The connection string specified in the application's configuration file could not be found.- or -The connection string specified in the application's configuration file is an empty string.</exception>
		/// <exception cref="T:System.Web.Caching.DatabaseNotEnabledForNotificationException">The database specified in the <paramref name="databaseEntryName" /> parameter is not enabled for change notifications. </exception>
		/// <exception cref="T:System.Web.Caching.TableNotEnabledForNotificationException">The database table specified in the <paramref name="tableName" /> parameter is not enabled for change notifications. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="databaseEntryName" /> is <see langword="null" />.- or -
		///         <paramref name="tableName" /> is <see langword="null" />.</exception>
		// Token: 0x060066DE RID: 26334 RVA: 0x0016A4A0 File Offset: 0x001686A0
		public SqlCacheDependency(string databaseEntryName, string tableName)
			: base(0, null, new string[] { SqlCacheDependency.GetDependKey(databaseEntryName, tableName) })
		{
			this._sql7DatabaseState = SqlCacheDependencyManager.AddRef(databaseEntryName);
			this._sql7DepInfo._database = databaseEntryName;
			this._sql7DepInfo._table = tableName;
			object obj = HttpRuntime.Cache.InternalCache.Get(SqlCacheDependency.GetDependKey(databaseEntryName, tableName));
			if (obj == null)
			{
				this._sql7ChangeId = -1;
			}
			else
			{
				this._sql7ChangeId = (int)obj;
			}
			base.FinishInit();
			this.InitUniqueID();
		}

		// Token: 0x060066DF RID: 26335 RVA: 0x0016A524 File Offset: 0x00168724
		protected override void DependencyDispose()
		{
			if (this._sql7DatabaseState != null)
			{
				SqlCacheDependencyManager.Release(this._sql7DatabaseState);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.SqlCacheDependency" /> class, using the supplied <see cref="T:System.Data.SqlClient.SqlCommand" /> to create a cache-key dependency.</summary>
		/// <param name="sqlCmd">A <see cref="T:System.Data.SqlClient.SqlCommand" /> that is used to create a <see cref="T:System.Web.Caching.SqlCacheDependency" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="sqlCmd" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Data.SqlClient.SqlCommand" /> instance has its <see cref="P:System.Data.SqlClient.SqlCommand.NotificationAutoEnlist" /> property set to <see langword="true" /> and there is an  directive on the page with the <see langword="SqlDependency" /> attribute set to CommandNotification.</exception>
		// Token: 0x060066E0 RID: 26336 RVA: 0x0016A53C File Offset: 0x0016873C
		public SqlCacheDependency(SqlCommand sqlCmd)
		{
			HttpContext httpContext = HttpContext.Current;
			if (sqlCmd == null)
			{
				throw new ArgumentNullException("sqlCmd");
			}
			if (httpContext != null && httpContext.SqlDependencyCookie != null && sqlCmd.NotificationAutoEnlist)
			{
				throw new HttpException(SR.GetString("SqlCacheDependency_OutputCache_Conflict"));
			}
			this.CreateSqlDep(sqlCmd);
			this.InitUniqueID();
		}

		// Token: 0x060066E1 RID: 26337 RVA: 0x0016A594 File Offset: 0x00168794
		private void InitUniqueID()
		{
			if (this._sqlYukonDep != null)
			{
				this._uniqueID = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
				return;
			}
			if (this._sql7ChangeId == -1)
			{
				this._uniqueID = null;
				return;
			}
			this._uniqueID = string.Concat(new string[]
			{
				this._sql7DepInfo._database,
				":",
				this._sql7DepInfo._table,
				":",
				this._sql7ChangeId.ToString(CultureInfo.InvariantCulture)
			});
		}

		/// <summary>Retrieves a unique identifier for a <see cref="T:System.Web.Caching.SqlCacheDependency" /> object.</summary>
		/// <returns>The unique identifier for the <see cref="T:System.Web.Caching.SqlCacheDependency" /> object, or null if no identifier can be generated.</returns>
		// Token: 0x060066E2 RID: 26338 RVA: 0x0016A628 File Offset: 0x00168828
		public override string GetUniqueID()
		{
			return this._uniqueID;
		}

		// Token: 0x060066E3 RID: 26339 RVA: 0x0016A630 File Offset: 0x00168830
		private static void CheckPermission()
		{
			if (!SqlCacheDependency.s_hasSqlClientPermissionInited)
			{
				if (!HostingEnvironment.IsHosted)
				{
					try
					{
						new SqlClientPermission(PermissionState.Unrestricted).Demand();
						SqlCacheDependency.s_hasSqlClientPermission = true;
						goto IL_002E;
					}
					catch (SecurityException)
					{
						goto IL_002E;
					}
				}
				SqlCacheDependency.s_hasSqlClientPermission = Permission.HasSqlClientPermission();
				IL_002E:
				SqlCacheDependency.s_hasSqlClientPermissionInited = true;
			}
			if (!SqlCacheDependency.s_hasSqlClientPermission)
			{
				throw new HttpException(SR.GetString("SqlCacheDependency_permission_denied"));
			}
		}

		// Token: 0x060066E4 RID: 26340 RVA: 0x00168453 File Offset: 0x00166653
		private void OnSQL9SqlDependencyChanged(object sender, SqlNotificationEventArgs e)
		{
			base.NotifyDependencyChanged(sender, e);
		}

		// Token: 0x060066E5 RID: 26341 RVA: 0x0016A698 File Offset: 0x00168898
		private SqlCacheDependency()
		{
			this.CreateSqlDep(null);
			this.InitUniqueID();
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x0016A6AD File Offset: 0x001688AD
		private void CreateSqlDep(SqlCommand sqlCmd)
		{
			this._sqlYukonDep = new SqlDependency();
			if (sqlCmd != null)
			{
				this._sqlYukonDep.AddCommandDependency(sqlCmd);
			}
			this._sqlYukonDep.OnChange += this.OnSQL9SqlDependencyChanged;
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x0016A6E0 File Offset: 0x001688E0
		internal static void ValidateOutputCacheDependencyString(string depString, bool page)
		{
			if (depString == null)
			{
				throw new HttpException(SR.GetString("Invalid_sqlDependency_argument", new object[] { depString }));
			}
			if (StringUtil.EqualsIgnoreCase(depString, "CommandNotification"))
			{
				if (!page)
				{
					throw new HttpException(SR.GetString("Attrib_Sql9_not_allowed"));
				}
			}
			else
			{
				SqlCacheDependency.ParseSql7OutputCacheDependency(depString);
			}
		}

		/// <summary>Creates a dependency relationship between an item that is stored in an ASP.NET application's <see cref="T:System.Web.Caching.OutputCache" /> object and a SQL Server database table.</summary>
		/// <param name="dependency">The output-cache dependency directive.</param>
		/// <returns>The new dependency object.</returns>
		// Token: 0x060066E8 RID: 26344 RVA: 0x0016A734 File Offset: 0x00168934
		public static CacheDependency CreateOutputCacheDependency(string dependency)
		{
			if (dependency == null)
			{
				throw new HttpException(SR.GetString("Invalid_sqlDependency_argument", new object[] { dependency }));
			}
			if (StringUtil.EqualsIgnoreCase(dependency, "CommandNotification"))
			{
				HttpContext httpContext = HttpContext.Current;
				SqlCacheDependency sqlCacheDependency = new SqlCacheDependency();
				httpContext.SqlDependencyCookie = sqlCacheDependency._sqlYukonDep.Id;
				return sqlCacheDependency;
			}
			ArrayList arrayList = SqlCacheDependency.ParseSql7OutputCacheDependency(dependency);
			if (arrayList.Count == 1)
			{
				SqlCacheDependency.Sql7DependencyInfo sql7DependencyInfo = (SqlCacheDependency.Sql7DependencyInfo)arrayList[0];
				return SqlCacheDependency.CreateSql7SqlCacheDependencyForOutputCache(sql7DependencyInfo._database, sql7DependencyInfo._table, dependency);
			}
			AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
			for (int i = 0; i < arrayList.Count; i++)
			{
				SqlCacheDependency.Sql7DependencyInfo sql7DependencyInfo = (SqlCacheDependency.Sql7DependencyInfo)arrayList[i];
				aggregateCacheDependency.Add(new CacheDependency[] { SqlCacheDependency.CreateSql7SqlCacheDependencyForOutputCache(sql7DependencyInfo._database, sql7DependencyInfo._table, dependency) });
			}
			return aggregateCacheDependency;
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x0016A810 File Offset: 0x00168A10
		private static SqlCacheDependency CreateSql7SqlCacheDependencyForOutputCache(string database, string table, string depString)
		{
			SqlCacheDependency sqlCacheDependency;
			try
			{
				sqlCacheDependency = new SqlCacheDependency(database, table);
			}
			catch (HttpException ex)
			{
				HttpException ex2 = new HttpException(SR.GetString("Invalid_sqlDependency_argument2", new object[] { depString, ex.Message }), ex);
				ex2.SetFormatter(new UseLastUnhandledErrorFormatter(ex2));
				throw ex2;
			}
			return sqlCacheDependency;
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x0016A86C File Offset: 0x00168A6C
		private static string GetDependKey(string database, string tableName)
		{
			SqlCacheDependency.CheckPermission();
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			if (tableName == null)
			{
				throw new ArgumentNullException("tableName");
			}
			if (tableName.Length == 0)
			{
				throw new ArgumentException(SR.GetString("Cache_null_table"));
			}
			string moniterKey = SqlCacheDependencyManager.GetMoniterKey(database, tableName);
			SqlCacheDependencyManager.EnsureTableIsRegisteredAndPolled(database, tableName);
			return moniterKey;
		}

		// Token: 0x060066EB RID: 26347 RVA: 0x0016A8C4 File Offset: 0x00168AC4
		private static string VerifyAndRemoveEscapeCharacters(string s)
		{
			bool flag = false;
			for (int i = 0; i < s.Length; i++)
			{
				if (flag)
				{
					if (s[i] != '\\' && s[i] != ':' && s[i] != ';')
					{
						throw new ArgumentException();
					}
					flag = false;
				}
				else if (s[i] == '\\')
				{
					if (i + 1 == s.Length)
					{
						throw new ArgumentException();
					}
					flag = true;
					s = s.Remove(i, 1);
					i--;
				}
			}
			return s;
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x0016A940 File Offset: 0x00168B40
		internal static ArrayList ParseSql7OutputCacheDependency(string outputCacheString)
		{
			bool flag = false;
			int num = 0;
			int num2 = -1;
			string text = null;
			ArrayList arrayList = null;
			ArrayList arrayList2;
			try
			{
				for (int i = 0; i < outputCacheString.Length + 1; i++)
				{
					if (flag)
					{
						flag = false;
					}
					else if (i != outputCacheString.Length && outputCacheString[i] == '\\')
					{
						flag = true;
					}
					else
					{
						if (i == outputCacheString.Length || outputCacheString[i] == ';')
						{
							if (text == null)
							{
								throw new ArgumentException();
							}
							int num3 = i - num2;
							if (num3 == 0)
							{
								throw new ArgumentException();
							}
							SqlCacheDependency.Sql7DependencyInfo sql7DependencyInfo = default(SqlCacheDependency.Sql7DependencyInfo);
							sql7DependencyInfo._database = SqlCacheDependency.VerifyAndRemoveEscapeCharacters(text);
							sql7DependencyInfo._table = SqlCacheDependency.VerifyAndRemoveEscapeCharacters(outputCacheString.Substring(num2, num3));
							if (arrayList == null)
							{
								arrayList = new ArrayList(1);
							}
							arrayList.Add(sql7DependencyInfo);
							num = i + 1;
							text = null;
						}
						if (i == outputCacheString.Length)
						{
							break;
						}
						if (outputCacheString[i] == ':')
						{
							if (text != null)
							{
								throw new ArgumentException();
							}
							int num3 = i - num;
							if (num3 == 0)
							{
								throw new ArgumentException();
							}
							text = outputCacheString.Substring(num, num3);
							num2 = i + 1;
						}
					}
				}
				arrayList2 = arrayList;
			}
			catch (ArgumentException)
			{
				throw new ArgumentException(SR.GetString("Invalid_sqlDependency_argument", new object[] { outputCacheString }));
			}
			return arrayList2;
		}

		// Token: 0x04003500 RID: 13568
		internal static bool s_hasSqlClientPermission;

		// Token: 0x04003501 RID: 13569
		internal static bool s_hasSqlClientPermissionInited;

		// Token: 0x04003502 RID: 13570
		private const string SQL9_CACHE_DEPENDENCY_DIRECTIVE = "CommandNotification";

		// Token: 0x04003503 RID: 13571
		internal const string SQL9_OUTPUT_CACHE_DEPENDENCY_COOKIE = "MS.SqlDependencyCookie";

		// Token: 0x04003504 RID: 13572
		private SqlDependency _sqlYukonDep;

		// Token: 0x04003505 RID: 13573
		private DatabaseNotifState _sql7DatabaseState;

		// Token: 0x04003506 RID: 13574
		private string _uniqueID;

		// Token: 0x04003507 RID: 13575
		private SqlCacheDependency.Sql7DependencyInfo _sql7DepInfo;

		// Token: 0x04003508 RID: 13576
		private int _sql7ChangeId;

		// Token: 0x02000A75 RID: 2677
		private struct Sql7DependencyInfo
		{
			// Token: 0x04003BB3 RID: 15283
			internal string _database;

			// Token: 0x04003BB4 RID: 15284
			internal string _table;
		}
	}
}
