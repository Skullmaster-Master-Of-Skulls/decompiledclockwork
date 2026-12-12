using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Transactions;
using Dapper;
using Hangfire.Annotations;
using Hangfire.Dashboard;
using Hangfire.Logging;
using Hangfire.Server;
using Hangfire.Storage;

namespace Hangfire.SqlServer
{
	// Token: 0x0200002E RID: 46
	public class SqlServerStorage : JobStorage
	{
		// Token: 0x06000126 RID: 294 RVA: 0x000070E8 File Offset: 0x000052E8
		public SqlServerStorage(string nameOrConnectionString)
			: this(nameOrConnectionString, new SqlServerStorageOptions())
		{
		}

		/// <summary>
		/// Initializes SqlServerStorage from the provided SqlServerStorageOptions and either the provided connection
		/// string or the connection string with provided name pulled from the application config file.       
		/// </summary>
		/// <param name="nameOrConnectionString">Either a SQL Server connection string or the name of 
		/// a SQL Server connection string located in the connectionStrings node in the application config</param>
		/// <param name="options"></param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="nameOrConnectionString" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="options" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException"><paramref name="nameOrConnectionString" /> argument is neither 
		/// a valid SQL Server connection string nor the name of a connection string in the application
		/// config file.</exception>
		// Token: 0x06000127 RID: 295 RVA: 0x000070F8 File Offset: 0x000052F8
		public SqlServerStorage(string nameOrConnectionString, SqlServerStorageOptions options)
		{
			if (nameOrConnectionString == null)
			{
				throw new ArgumentNullException("nameOrConnectionString");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._connectionString = this.GetConnectionString(nameOrConnectionString);
			this._options = options;
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.SqlServer.SqlServerStorage" /> class with
		/// explicit instance of the <see cref="T:System.Data.Common.DbConnection" /> class that will be used
		/// to query the data.
		/// </summary>
		// Token: 0x06000128 RID: 296 RVA: 0x0000714C File Offset: 0x0000534C
		public SqlServerStorage([NotNull] DbConnection existingConnection)
			: this(existingConnection, new SqlServerStorageOptions())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.SqlServer.SqlServerStorage" /> class with
		/// explicit instance of the <see cref="T:System.Data.Common.DbConnection" /> class that will be used
		/// to query the data, with the given options.
		/// </summary>
		// Token: 0x06000129 RID: 297 RVA: 0x0000715C File Offset: 0x0000535C
		public SqlServerStorage([NotNull] DbConnection existingConnection, [NotNull] SqlServerStorageOptions options)
		{
			if (existingConnection == null)
			{
				throw new ArgumentNullException("existingConnection");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._existingConnection = existingConnection;
			this._options = options;
			this.Initialize();
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000719C File Offset: 0x0000539C
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000071A4 File Offset: 0x000053A4
		public virtual PersistentJobQueueProviderCollection QueueProviders { get; private set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000071B0 File Offset: 0x000053B0
		internal string SchemaName
		{
			get
			{
				return this._options.SchemaName;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000071C0 File Offset: 0x000053C0
		internal int? CommandTimeout
		{
			get
			{
				if (this._options.CommandTimeout == null)
				{
					return null;
				}
				return new int?((int)this._options.CommandTimeout.Value.TotalSeconds);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007214 File Offset: 0x00005414
		internal int? CommandBatchMaxTimeout
		{
			get
			{
				if (this._options.CommandBatchMaxTimeout == null)
				{
					return null;
				}
				return new int?((int)this._options.CommandBatchMaxTimeout.Value.TotalSeconds);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00007268 File Offset: 0x00005468
		internal TimeSpan? SlidingInvisibilityTimeout
		{
			get
			{
				return this._options.SlidingInvisibilityTimeout;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007278 File Offset: 0x00005478
		public override IMonitoringApi GetMonitoringApi()
		{
			return new SqlServerMonitoringApi(this, this._options.DashboardJobListLimit);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000728C File Offset: 0x0000548C
		public override IStorageConnection GetConnection()
		{
			return new SqlServerConnection(this);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007294 File Offset: 0x00005494
		public override IEnumerable<IServerComponent> GetComponents()
		{
			yield return new ExpirationManager(this, this._options.JobExpirationCheckInterval);
			yield return new CountersAggregator(this, this._options.CountersAggregateInterval);
			yield break;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000072A4 File Offset: 0x000054A4
		public override void WriteOptionsToLog(ILog logger)
		{
			logger.Info("Using the following options for SQL Server job storage:");
			logger.Info(string.Format("    Queue poll interval: {0}.", this._options.QueuePollInterval));
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000072D4 File Offset: 0x000054D4
		public override string ToString()
		{
			string text3;
			try
			{
				Dictionary<string, string> dictionary = (from x in this._connectionString.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
					select x.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries) into x
					select new
					{
						Key = x[0].Trim(),
						Value = x[1].Trim()
					}).ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in new string[] { "Data Source", "Server", "Address", "Addr", "Network Address" })
				{
					if (dictionary.ContainsKey(text))
					{
						stringBuilder.Append(dictionary[text]);
						break;
					}
				}
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append("@");
				}
				foreach (string text2 in new string[] { "Database", "Initial Catalog" })
				{
					if (dictionary.ContainsKey(text2))
					{
						stringBuilder.Append(dictionary[text2]);
						break;
					}
				}
				text3 = ((stringBuilder.Length != 0) ? string.Format("SQL Server: {0}", stringBuilder) : "<Connection string can not be parsed>");
			}
			catch (Exception)
			{
				text3 = "<Connection string can not be parsed>";
			}
			return text3;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000074C0 File Offset: 0x000056C0
		internal void UseConnection(DbConnection dedicatedConnection, [InstantHandle] Action<DbConnection> action)
		{
			this.UseConnection<bool>(dedicatedConnection, delegate(DbConnection connection)
			{
				action(connection);
				return true;
			});
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000074F4 File Offset: 0x000056F4
		internal T UseConnection<T>(DbConnection dedicatedConnection, [InstantHandle] Func<DbConnection, T> func)
		{
			DbConnection dbConnection = null;
			T t;
			try
			{
				dbConnection = dedicatedConnection ?? this.CreateAndOpenConnection();
				t = func(dbConnection);
			}
			finally
			{
				if (dedicatedConnection == null)
				{
					this.ReleaseConnection(dbConnection);
				}
			}
			return t;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007540 File Offset: 0x00005740
		internal void UseTransaction(DbConnection dedicatedConnection, [InstantHandle] Action<DbConnection, DbTransaction> action)
		{
			this.UseTransaction<bool>(dedicatedConnection, delegate(DbConnection connection, DbTransaction transaction)
			{
				action(connection, transaction);
				return true;
			}, null);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000757C File Offset: 0x0000577C
		internal T UseTransaction<T>(DbConnection dedicatedConnection, [InstantHandle] Func<DbConnection, DbTransaction, T> func, global::System.Transactions.IsolationLevel? isolationLevel)
		{
			global::System.Transactions.IsolationLevel? isolationLevel2 = isolationLevel;
			T t2;
			using (TransactionScope transactionScope = this.CreateTransaction((isolationLevel2 != null) ? isolationLevel2 : this._options.TransactionIsolationLevel))
			{
				T t = this.UseConnection<T>(dedicatedConnection, delegate(DbConnection connection)
				{
					connection.EnlistTransaction(Transaction.Current);
					return func(connection, null);
				});
				transactionScope.Complete();
				t2 = t;
			}
			return t2;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000075FC File Offset: 0x000057FC
		internal DbConnection CreateAndOpenConnection()
		{
			DbConnection dbConnection = this._existingConnection ?? new SqlConnection(this._connectionString);
			if (dbConnection.State == ConnectionState.Closed)
			{
				dbConnection.Open();
			}
			return dbConnection;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007638 File Offset: 0x00005838
		internal bool IsExistingConnection(IDbConnection connection)
		{
			return connection != null && connection == this._existingConnection;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000764C File Offset: 0x0000584C
		internal void ReleaseConnection(IDbConnection connection)
		{
			if (connection != null && !this.IsExistingConnection(connection))
			{
				connection.Dispose();
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007668 File Offset: 0x00005868
		private void Initialize()
		{
			if (this._options.PrepareSchemaIfNecessary)
			{
				this.UseConnection(null, delegate(DbConnection connection)
				{
					SqlServerObjectsInstaller.Install(connection, this._options.SchemaName);
				});
			}
			this.InitializeQueueProviders();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007694 File Offset: 0x00005894
		private void InitializeQueueProviders()
		{
			SqlServerJobQueueProvider sqlServerJobQueueProvider = new SqlServerJobQueueProvider(this, this._options);
			this.QueueProviders = new PersistentJobQueueProviderCollection(sqlServerJobQueueProvider);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000076C0 File Offset: 0x000058C0
		private string GetConnectionString(string nameOrConnectionString)
		{
			if (this.IsConnectionString(nameOrConnectionString))
			{
				return nameOrConnectionString;
			}
			if (this.IsConnectionStringInConfiguration(nameOrConnectionString))
			{
				return ConfigurationManager.ConnectionStrings[nameOrConnectionString].ConnectionString;
			}
			throw new ArgumentException(string.Format("Could not find connection string with name '{0}' in application config file", nameOrConnectionString));
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007700 File Offset: 0x00005900
		private bool IsConnectionString(string nameOrConnectionString)
		{
			return nameOrConnectionString.Contains(";");
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007710 File Offset: 0x00005910
		private bool IsConnectionStringInConfiguration(string connectionStringName)
		{
			return ConfigurationManager.ConnectionStrings[connectionStringName] != null;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007720 File Offset: 0x00005920
		private TransactionScope CreateTransaction(global::System.Transactions.IsolationLevel? isolationLevel)
		{
			if (isolationLevel == null)
			{
				return new TransactionScope();
			}
			return new TransactionScope(TransactionScopeOption.Required, new TransactionOptions
			{
				IsolationLevel = isolationLevel.Value,
				Timeout = this._options.TransactionTimeout
			});
		}

		// Token: 0x04000081 RID: 129
		private readonly DbConnection _existingConnection;

		// Token: 0x04000082 RID: 130
		private readonly SqlServerStorageOptions _options;

		// Token: 0x04000083 RID: 131
		private readonly string _connectionString;

		// Token: 0x04000085 RID: 133
		public static readonly DashboardMetric ActiveConnections = new DashboardMetric("connections:active", "Metrics_ActiveConnections", delegate(RazorPage page)
		{
			SqlServerStorage sqlServerStorage = page.Storage as SqlServerStorage;
			if (sqlServerStorage == null)
			{
				return new Metric("???");
			}
			return sqlServerStorage.UseConnection<Metric>(null, delegate(DbConnection connection)
			{
				string text = "\nselect count(*) from sys.sysprocesses\nwhere dbid = db_id(@name) and status != 'background' and status != 'sleeping'";
				return new Metric((long)connection.Query<int>(text, new
				{
					name = connection.Database
				}, null, true, null, null).Single<int>());
			});
		});

		// Token: 0x04000086 RID: 134
		public static readonly DashboardMetric TotalConnections = new DashboardMetric("connections:total", "Metrics_TotalConnections", delegate(RazorPage page)
		{
			SqlServerStorage sqlServerStorage2 = page.Storage as SqlServerStorage;
			if (sqlServerStorage2 == null)
			{
				return new Metric("???");
			}
			return sqlServerStorage2.UseConnection<Metric>(null, delegate(DbConnection connection)
			{
				string text2 = "\nselect count(*) from sys.sysprocesses\nwhere dbid = db_id(@name) and status != 'background'";
				return new Metric((long)connection.Query<int>(text2, new
				{
					name = connection.Database
				}, null, true, null, null).Single<int>());
			});
		});
	}
}
