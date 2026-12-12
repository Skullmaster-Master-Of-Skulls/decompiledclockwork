using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Diagnostics;
using System.EnterpriseServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	/// <summary>Represents a connection to a SQL Server database. This class cannot be inherited.</summary>
	// Token: 0x020001B5 RID: 437
	[DefaultEvent("InfoMessage")]
	public sealed class SqlConnection : DbConnection, ICloneable
	{
		// Token: 0x06001A32 RID: 6706 RVA: 0x000BA55C File Offset: 0x000B995C
		static SqlConnection()
		{
			SqlColumnEncryptionEnclaveProviderConfigurationSection sqlColumnEncryptionEnclaveProviderConfigurationSection = null;
			try
			{
				sqlColumnEncryptionEnclaveProviderConfigurationSection = (SqlColumnEncryptionEnclaveProviderConfigurationSection)ConfigurationManager.GetSection("SqlColumnEncryptionEnclaveProviders");
			}
			catch (ConfigurationErrorsException ex)
			{
				throw SQL.CannotGetSqlColumnEncryptionEnclaveProviderConfig(ex);
			}
			SqlConnection.sqlColumnEncryptionEnclaveProviderConfigurationManager = new SqlColumnEncryptionEnclaveProviderConfigurationManager(sqlColumnEncryptionEnclaveProviderConfigurationSection);
		}

		/// <summary>Allows you to set a list of trusted key paths for a database server. If while processing an application query the driver receives a key path that is not on the list, the query will fail. This property provides additional protection against security attacks that involve a compromised SQL Server providing fake key paths, which may lead to leaking key store credentials.</summary>
		/// <returns>The list of trusted master key paths for the column encryption.</returns>
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x000BA648 File Offset: 0x000B9A48
		[ResDescription("TCE_SqlConnection_TrustedColumnMasterKeyPaths")]
		[DefaultValue(null)]
		[ResCategory("DataCategory_Data")]
		public static IDictionary<string, IList<string>> ColumnEncryptionTrustedMasterKeyPaths
		{
			get
			{
				return SqlConnection._ColumnEncryptionTrustedMasterKeyPaths;
			}
		}

		/// <summary>Gets or sets a value that indicates whether query metadata caching is enabled (true) or not (false) for parameterized queries running against Always Encrypted enabled databases. The default value is true.</summary>
		/// <returns>Returns true if query metadata caching is enabled; otherwise false. true is the default.</returns>
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001A34 RID: 6708 RVA: 0x000BA65C File Offset: 0x000B9A5C
		// (set) Token: 0x06001A35 RID: 6709 RVA: 0x000BA670 File Offset: 0x000B9A70
		[DefaultValue(null)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("TCE_SqlConnection_ColumnEncryptionQueryMetadataCacheEnabled")]
		public static bool ColumnEncryptionQueryMetadataCacheEnabled
		{
			get
			{
				return SqlConnection._ColumnEncryptionQueryMetadataCacheEnabled;
			}
			set
			{
				SqlConnection._ColumnEncryptionQueryMetadataCacheEnabled = value;
			}
		}

		/// <summary>Gets or sets the time-to-live for column encryption key entries in the column encryption key cache for the Always Encrypted feature. The default value is 2 hours. 0 means no caching at all.</summary>
		/// <returns>The time interval.</returns>
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x000BA684 File Offset: 0x000B9A84
		// (set) Token: 0x06001A37 RID: 6711 RVA: 0x000BA698 File Offset: 0x000B9A98
		[ResDescription("TCE_SqlConnection_ColumnEncryptionKeyCacheTtl")]
		[ResCategory("DataCategory_Data")]
		[DefaultValue(null)]
		public static TimeSpan ColumnEncryptionKeyCacheTtl
		{
			get
			{
				return SqlConnection._ColumnEncryptionKeyCacheTtl;
			}
			set
			{
				SqlConnection._ColumnEncryptionKeyCacheTtl = value;
			}
		}

		/// <summary>Registers the column encryption key store providers.</summary>
		/// <param name="customProviders">The custom providers</param>
		// Token: 0x06001A38 RID: 6712 RVA: 0x000BA6AC File Offset: 0x000B9AAC
		public static void RegisterColumnEncryptionKeyStoreProviders(IDictionary<string, SqlColumnEncryptionKeyStoreProvider> customProviders)
		{
			if (customProviders == null)
			{
				throw SQL.NullCustomKeyStoreProviderDictionary();
			}
			foreach (string text in customProviders.Keys)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					throw SQL.EmptyProviderName();
				}
				if (text.StartsWith("MSSQL_", StringComparison.InvariantCultureIgnoreCase))
				{
					throw SQL.InvalidCustomKeyStoreProviderName(text, "MSSQL_");
				}
				if (customProviders[text] == null)
				{
					throw SQL.NullProviderValue(text);
				}
			}
			object customColumnEncryptionKeyProvidersLock = SqlConnection._CustomColumnEncryptionKeyProvidersLock;
			lock (customColumnEncryptionKeyProvidersLock)
			{
				if (SqlConnection._CustomColumnEncryptionKeyStoreProviders != null)
				{
					throw SQL.CanOnlyCallOnce();
				}
				Dictionary<string, SqlColumnEncryptionKeyStoreProvider> dictionary = new Dictionary<string, SqlColumnEncryptionKeyStoreProvider>(customProviders, StringComparer.OrdinalIgnoreCase);
				SqlConnection._CustomColumnEncryptionKeyStoreProviders = new ReadOnlyDictionary<string, SqlColumnEncryptionKeyStoreProvider>(dictionary);
			}
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000BA79C File Offset: 0x000B9B9C
		internal static bool TryGetColumnEncryptionKeyStoreProvider(string providerName, out SqlColumnEncryptionKeyStoreProvider columnKeyStoreProvider)
		{
			columnKeyStoreProvider = null;
			if (SqlConnection._SystemColumnEncryptionKeyStoreProviders.TryGetValue(providerName, out columnKeyStoreProvider))
			{
				return true;
			}
			object customColumnEncryptionKeyProvidersLock = SqlConnection._CustomColumnEncryptionKeyProvidersLock;
			bool flag2;
			lock (customColumnEncryptionKeyProvidersLock)
			{
				if (SqlConnection._CustomColumnEncryptionKeyStoreProviders == null)
				{
					flag2 = false;
				}
				else
				{
					flag2 = SqlConnection._CustomColumnEncryptionKeyStoreProviders.TryGetValue(providerName, out columnKeyStoreProvider);
				}
			}
			return flag2;
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000BA810 File Offset: 0x000B9C10
		internal static List<string> GetColumnEncryptionSystemKeyStoreProviders()
		{
			HashSet<string> hashSet = new HashSet<string>(SqlConnection._SystemColumnEncryptionKeyStoreProviders.Keys);
			return hashSet.ToList<string>();
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x000BA834 File Offset: 0x000B9C34
		internal static List<string> GetColumnEncryptionCustomKeyStoreProviders()
		{
			if (SqlConnection._CustomColumnEncryptionKeyStoreProviders != null)
			{
				HashSet<string> hashSet = new HashSet<string>(SqlConnection._CustomColumnEncryptionKeyStoreProviders.Keys);
				return hashSet.ToList<string>();
			}
			return new List<string>();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlClient.SqlConnection" /> class when given a string that contains the connection string.</summary>
		/// <param name="connectionString">The connection used to open the SQL Server database.</param>
		// Token: 0x06001A3C RID: 6716 RVA: 0x000BA864 File Offset: 0x000B9C64
		public SqlConnection(string connectionString)
			: this(connectionString, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlClient.SqlConnection" /> class given a connection string, that does not use <see langword="Integrated Security = true" /> and a <see cref="T:System.Data.SqlClient.SqlCredential" /> object that contains the user ID and password.</summary>
		/// <param name="connectionString">A connection string that does not use any of the following connection string keywords: <see langword="Integrated Security = true" />, <see langword="UserId" />, or <see langword="Password" />; or that does not use <see langword="ContextConnection = true" />.</param>
		/// <param name="credential">A <see cref="T:System.Data.SqlClient.SqlCredential" /> object. If <paramref name="credential" /> is null, <see cref="M:System.Data.SqlClient.SqlConnection.#ctor(System.String,System.Data.SqlClient.SqlCredential)" /> is functionally equivalent to <see cref="M:System.Data.SqlClient.SqlConnection.#ctor(System.String)" />.</param>
		// Token: 0x06001A3D RID: 6717 RVA: 0x000BA87C File Offset: 0x000B9C7C
		public SqlConnection(string connectionString, SqlCredential credential)
			: this()
		{
			this.ConnectionString = connectionString;
			if (credential != null)
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				if (this.UsesClearUserIdOrPassword(sqlConnectionString))
				{
					throw ADP.InvalidMixedArgumentOfSecureAndClearCredential();
				}
				if (this.UsesIntegratedSecurity(sqlConnectionString))
				{
					throw ADP.InvalidMixedArgumentOfSecureCredentialAndIntegratedSecurity();
				}
				if (this.UsesContextConnection(sqlConnectionString))
				{
					throw ADP.InvalidMixedArgumentOfSecureCredentialAndContextConnection();
				}
				if (this.UsesActiveDirectoryIntegrated(sqlConnectionString))
				{
					throw SQL.SettingCredentialWithIntegratedArgument();
				}
				this.Credential = credential;
			}
			this.CacheConnectionStringProperties();
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000BA8F0 File Offset: 0x000B9CF0
		private SqlConnection(SqlConnection connection)
		{
			this._reconnectLock = new object();
			this._originalConnectionId = Guid.Empty;
			this.ObjectID = Interlocked.Increment(ref SqlConnection._objectTypeCount);
			base..ctor();
			GC.SuppressFinalize(this);
			this.CopyFrom(connection);
			this._connectionString = connection._connectionString;
			if (connection._credential != null)
			{
				SecureString secureString = connection._credential.Password.Copy();
				secureString.MakeReadOnly();
				this._credential = new SqlCredential(connection._credential.UserId, secureString);
			}
			this._accessToken = connection._accessToken;
			this.CacheConnectionStringProperties();
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x000BA98C File Offset: 0x000B9D8C
		private void CacheConnectionStringProperties()
		{
			SqlConnectionString sqlConnectionString = this.ConnectionOptions as SqlConnectionString;
			if (sqlConnectionString != null)
			{
				this._connectRetryCount = sqlConnectionString.ConnectRetryCount;
				if (this._connectRetryCount == 1 && ADP.IsAzureSqlServerEndpoint(sqlConnectionString.DataSource))
				{
					this._connectRetryCount = 2;
				}
			}
		}

		/// <summary>When set to <see langword="true" />, enables statistics gathering for the current connection.</summary>
		/// <returns>Returns <see langword="true" /> if statistics gathering is enabled; otherwise <see langword="false" />. <see langword="false" /> is the default.</returns>
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000BA9D4 File Offset: 0x000B9DD4
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x000BA9E8 File Offset: 0x000B9DE8
		[ResDescription("SqlConnection_StatisticsEnabled")]
		[ResCategory("DataCategory_Data")]
		[DefaultValue(false)]
		public bool StatisticsEnabled
		{
			get
			{
				return this._collectstats;
			}
			set
			{
				if (this.IsContextConnection)
				{
					if (value)
					{
						throw SQL.NotAvailableOnContextConnection();
					}
				}
				else
				{
					if (value)
					{
						if (ConnectionState.Open == this.State)
						{
							if (this._statistics == null)
							{
								this._statistics = new SqlStatistics();
								ADP.TimerCurrent(out this._statistics._openTimestamp);
							}
							this.Parser.Statistics = this._statistics;
						}
					}
					else if (this._statistics != null && ConnectionState.Open == this.State)
					{
						TdsParser parser = this.Parser;
						parser.Statistics = null;
						ADP.TimerCurrent(out this._statistics._closeTimestamp);
					}
					this._collectstats = value;
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000BAA84 File Offset: 0x000B9E84
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x000BAA98 File Offset: 0x000B9E98
		internal bool AsyncCommandInProgress
		{
			get
			{
				return this._AsyncCommandInProgress;
			}
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			set
			{
				this._AsyncCommandInProgress = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x000BAAAC File Offset: 0x000B9EAC
		internal bool IsContextConnection
		{
			get
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				return this.UsesContextConnection(sqlConnectionString);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x000BAACC File Offset: 0x000B9ECC
		internal bool IsColumnEncryptionSettingEnabled
		{
			get
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				return sqlConnectionString != null && sqlConnectionString.ColumnEncryptionSetting == SqlConnectionColumnEncryptionSetting.Enabled;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x000BAAF4 File Offset: 0x000B9EF4
		internal string EnclaveAttestationUrl
		{
			get
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				return sqlConnectionString.EnclaveAttestationUrl;
			}
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x000BAB14 File Offset: 0x000B9F14
		private bool UsesContextConnection(SqlConnectionString opt)
		{
			return opt != null && opt.ContextConnection;
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x000BAB2C File Offset: 0x000B9F2C
		private bool UsesActiveDirectoryIntegrated(SqlConnectionString opt)
		{
			return opt != null && opt.Authentication == SqlAuthenticationMethod.ActiveDirectoryIntegrated;
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000BAB48 File Offset: 0x000B9F48
		private bool UsesAuthentication(SqlConnectionString opt)
		{
			return opt != null && opt.Authentication > SqlAuthenticationMethod.NotSpecified;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000BAB64 File Offset: 0x000B9F64
		private bool UsesIntegratedSecurity(SqlConnectionString opt)
		{
			return opt != null && opt.IntegratedSecurity;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000BAB7C File Offset: 0x000B9F7C
		private bool UsesClearUserIdOrPassword(SqlConnectionString opt)
		{
			bool flag = false;
			if (opt != null)
			{
				flag = !ADP.IsEmpty(opt.UserID) || !ADP.IsEmpty(opt.Password);
			}
			return flag;
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000BABB0 File Offset: 0x000B9FB0
		internal SqlConnectionString.TransactionBindingEnum TransactionBinding
		{
			get
			{
				return ((SqlConnectionString)this.ConnectionOptions).TransactionBinding;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x000BABD0 File Offset: 0x000B9FD0
		internal SqlConnectionString.TypeSystem TypeSystem
		{
			get
			{
				return ((SqlConnectionString)this.ConnectionOptions).TypeSystemVersion;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x000BABF0 File Offset: 0x000B9FF0
		internal Version TypeSystemAssemblyVersion
		{
			get
			{
				return ((SqlConnectionString)this.ConnectionOptions).TypeSystemAssemblyVersion;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x000BAC10 File Offset: 0x000BA010
		internal PoolBlockingPeriod PoolBlockingPeriod
		{
			get
			{
				return ((SqlConnectionString)this.ConnectionOptions).PoolBlockingPeriod;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x000BAC30 File Offset: 0x000BA030
		internal int ConnectRetryInterval
		{
			get
			{
				return ((SqlConnectionString)this.ConnectionOptions).ConnectRetryInterval;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x000BAC50 File Offset: 0x000BA050
		protected override DbProviderFactory DbProviderFactory
		{
			get
			{
				return SqlClientFactory.Instance;
			}
		}

		/// <summary>Gets or sets the access token for the connection.</summary>
		/// <returns>The access token for the connection.</returns>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x000BAC64 File Offset: 0x000BA064
		// (set) Token: 0x06001A53 RID: 6739 RVA: 0x000BACA0 File Offset: 0x000BA0A0
		[Browsable(false)]
		[ResDescription("SqlConnection_AccessToken")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string AccessToken
		{
			get
			{
				string text = this._accessToken;
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.UserConnectionOptions;
				if (this.InnerConnection.ShouldHidePassword && sqlConnectionString != null && !sqlConnectionString.PersistSecurityInfo)
				{
					text = null;
				}
				return text;
			}
			set
			{
				if (!this.InnerConnection.AllowSetConnectionString)
				{
					throw ADP.OpenConnectionPropertySet("AccessToken", this.InnerConnection.State);
				}
				if (value != null)
				{
					this.CheckAndThrowOnInvalidCombinationOfConnectionOptionAndAccessToken((SqlConnectionString)this.ConnectionOptions);
				}
				this._accessToken = value;
				this.ConnectionString_Set(new SqlConnectionPoolKey(this._connectionString, this._credential, this._accessToken));
			}
		}

		/// <summary>Gets or sets the string used to open a SQL Server database.</summary>
		/// <returns>The connection string that includes the source database name, and other parameters needed to establish the initial connection. The default value is an empty string.</returns>
		/// <exception cref="T:System.ArgumentException">An invalid connection string argument has been supplied, or a required connection string argument has not been supplied.</exception>
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x000BAD08 File Offset: 0x000BA108
		// (set) Token: 0x06001A55 RID: 6741 RVA: 0x000BAD1C File Offset: 0x000BA11C
		[SettingsBindable(true)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("SqlConnection_ConnectionString")]
		[DefaultValue("")]
		[RecommendedAsConfigurable(true)]
		[RefreshProperties(RefreshProperties.All)]
		[Editor("Microsoft.VSDesigner.Data.SQL.Design.SqlConnectionStringEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public override string ConnectionString
		{
			get
			{
				return this.ConnectionString_Get();
			}
			set
			{
				if (this._credential != null || this._accessToken != null)
				{
					SqlConnectionString sqlConnectionString = new SqlConnectionString(value);
					if (this._credential != null)
					{
						if (this.UsesActiveDirectoryIntegrated(sqlConnectionString))
						{
							throw SQL.SettingIntegratedWithCredential();
						}
						this.CheckAndThrowOnInvalidCombinationOfConnectionStringAndSqlCredential(sqlConnectionString);
					}
					else if (this._accessToken != null)
					{
						this.CheckAndThrowOnInvalidCombinationOfConnectionOptionAndAccessToken(sqlConnectionString);
					}
				}
				this.ConnectionString_Set(new SqlConnectionPoolKey(value, this._credential, this._accessToken));
				this._connectionString = value;
				this.CacheConnectionStringProperties();
			}
		}

		/// <summary>Gets the time to wait while trying to establish a connection before terminating the attempt and generating an error.</summary>
		/// <returns>The time (in seconds) to wait for a connection to open. The default value is 15 seconds.</returns>
		/// <exception cref="T:System.ArgumentException">The value set is less than 0.</exception>
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x000BAD94 File Offset: 0x000BA194
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("SqlConnection_ConnectionTimeout")]
		public override int ConnectionTimeout
		{
			get
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				if (sqlConnectionString == null)
				{
					return 15;
				}
				return sqlConnectionString.ConnectTimeout;
			}
		}

		/// <summary>Gets the name of the current database or the database to be used after a connection is opened.</summary>
		/// <returns>The name of the current database or the name of the database to be used after a connection is opened. The default value is an empty string.</returns>
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x000BADBC File Offset: 0x000BA1BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("SqlConnection_Database")]
		public override string Database
		{
			get
			{
				SqlInternalConnection sqlInternalConnection = this.InnerConnection as SqlInternalConnection;
				string text;
				if (sqlInternalConnection != null)
				{
					text = sqlInternalConnection.CurrentDatabase;
				}
				else
				{
					SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
					text = ((sqlConnectionString != null) ? sqlConnectionString.InitialCatalog : "");
				}
				return text;
			}
		}

		/// <summary>Gets the name of the instance of SQL Server to which to connect.</summary>
		/// <returns>The name of the instance of SQL Server to which to connect. The default value is an empty string.</returns>
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x000BAE00 File Offset: 0x000BA200
		[ResDescription("SqlConnection_DataSource")]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string DataSource
		{
			get
			{
				SqlInternalConnection sqlInternalConnection = this.InnerConnection as SqlInternalConnection;
				string text;
				if (sqlInternalConnection != null)
				{
					text = sqlInternalConnection.CurrentDataSource;
				}
				else
				{
					SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
					text = ((sqlConnectionString != null) ? sqlConnectionString.DataSource : "");
				}
				return text;
			}
		}

		/// <summary>Gets the size (in bytes) of network packets used to communicate with an instance of SQL Server.</summary>
		/// <returns>The size (in bytes) of network packets. The default value is 8000.</returns>
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x000BAE44 File Offset: 0x000BA244
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("SqlConnection_PacketSize")]
		public int PacketSize
		{
			get
			{
				if (this.IsContextConnection)
				{
					throw SQL.NotAvailableOnContextConnection();
				}
				SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
				int num;
				if (sqlInternalConnectionTds != null)
				{
					num = sqlInternalConnectionTds.PacketSize;
				}
				else
				{
					SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
					num = ((sqlConnectionString != null) ? sqlConnectionString.PacketSize : 8000);
				}
				return num;
			}
		}

		/// <summary>The connection ID of the most recent connection attempt, regardless of whether the attempt succeeded or failed.</summary>
		/// <returns>The connection ID of the most recent connection attempt.</returns>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x000BAE98 File Offset: 0x000BA298
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("SqlConnection_ClientConnectionId")]
		[ResCategory("DataCategory_Data")]
		public Guid ClientConnectionId
		{
			get
			{
				SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds != null)
				{
					return sqlInternalConnectionTds.ClientConnectionId;
				}
				Task currentReconnectionTask = this._currentReconnectionTask;
				if (currentReconnectionTask != null && !currentReconnectionTask.IsCompleted)
				{
					return this._originalConnectionId;
				}
				return Guid.Empty;
			}
		}

		/// <summary>Gets a string that contains the version of the instance of SQL Server to which the client is connected.</summary>
		/// <returns>The version of the instance of SQL Server.</returns>
		/// <exception cref="T:System.InvalidOperationException">The connection is closed.  
		///  <see cref="P:System.Data.SqlClient.SqlConnection.ServerVersion" /> was called while the returned Task was not completed and the connection was not opened after a call to <see cref="M:System.Data.SqlClient.SqlConnection.OpenAsync(System.Threading.CancellationToken)" />.</exception>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000BAEDC File Offset: 0x000BA2DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("SqlConnection_ServerVersion")]
		[Browsable(false)]
		public override string ServerVersion
		{
			get
			{
				return this.GetOpenConnection().ServerVersion;
			}
		}

		/// <summary>Indicates the state of the <see cref="T:System.Data.SqlClient.SqlConnection" /> during the most recent network operation performed on the connection.</summary>
		/// <returns>An <see cref="T:System.Data.ConnectionState" /> enumeration.</returns>
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x000BAEF4 File Offset: 0x000BA2F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("DbConnection_State")]
		public override ConnectionState State
		{
			get
			{
				Task currentReconnectionTask = this._currentReconnectionTask;
				if (currentReconnectionTask != null && !currentReconnectionTask.IsCompleted)
				{
					return ConnectionState.Open;
				}
				return this.InnerConnection.State;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x000BAF20 File Offset: 0x000BA320
		internal SqlStatistics Statistics
		{
			get
			{
				return this._statistics;
			}
		}

		/// <summary>Gets a string that identifies the database client.</summary>
		/// <returns>A string that identifies the database client. If not specified, the name of the client computer. If neither is specified, the value is an empty string.</returns>
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x000BAF34 File Offset: 0x000BA334
		[ResDescription("SqlConnection_WorkstationId")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResCategory("DataCategory_Data")]
		public string WorkstationId
		{
			get
			{
				if (this.IsContextConnection)
				{
					throw SQL.NotAvailableOnContextConnection();
				}
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				string text = ((sqlConnectionString != null) ? sqlConnectionString.WorkstationId : null);
				if (text == null)
				{
					text = Environment.MachineName;
				}
				return text;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Data.SqlClient.SqlCredential" /> object for this connection.</summary>
		/// <returns>The <see cref="T:System.Data.SqlClient.SqlCredential" /> object for this connection.</returns>
		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x000BAF74 File Offset: 0x000BA374
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x000BAFB0 File Offset: 0x000BA3B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("SqlConnection_Credential")]
		[Browsable(false)]
		public SqlCredential Credential
		{
			get
			{
				SqlCredential sqlCredential = this._credential;
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.UserConnectionOptions;
				if (this.InnerConnection.ShouldHidePassword && sqlConnectionString != null && !sqlConnectionString.PersistSecurityInfo)
				{
					sqlCredential = null;
				}
				return sqlCredential;
			}
			set
			{
				if (!this.InnerConnection.AllowSetConnectionString)
				{
					throw ADP.OpenConnectionPropertySet("Credential", this.InnerConnection.State);
				}
				if (value != null)
				{
					if (this.UsesActiveDirectoryIntegrated((SqlConnectionString)this.ConnectionOptions))
					{
						throw SQL.SettingCredentialWithIntegratedInvalid();
					}
					this.CheckAndThrowOnInvalidCombinationOfConnectionStringAndSqlCredential((SqlConnectionString)this.ConnectionOptions);
					if (this._accessToken != null)
					{
						throw ADP.InvalidMixedUsageOfCredentialAndAccessToken();
					}
				}
				this._credential = value;
				this.ConnectionString_Set(new SqlConnectionPoolKey(this._connectionString, this._credential, this._accessToken));
			}
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x000BB040 File Offset: 0x000BA440
		private void CheckAndThrowOnInvalidCombinationOfConnectionStringAndSqlCredential(SqlConnectionString connectionOptions)
		{
			if (this.UsesClearUserIdOrPassword(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfSecureAndClearCredential();
			}
			if (this.UsesIntegratedSecurity(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfSecureCredentialAndIntegratedSecurity();
			}
			if (this.UsesContextConnection(connectionOptions))
			{
				throw ADP.InvalidMixedArgumentOfSecureCredentialAndContextConnection();
			}
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x000BB07C File Offset: 0x000BA47C
		private void CheckAndThrowOnInvalidCombinationOfConnectionOptionAndAccessToken(SqlConnectionString connectionOptions)
		{
			if (this.UsesClearUserIdOrPassword(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfAccessTokenAndUserIDPassword();
			}
			if (this.UsesIntegratedSecurity(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfAccessTokenAndIntegratedSecurity();
			}
			if (this.UsesContextConnection(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfAccessTokenAndContextConnection();
			}
			if (this.UsesAuthentication(connectionOptions))
			{
				throw ADP.InvalidMixedUsageOfAccessTokenAndAuthentication();
			}
			if (this._credential != null)
			{
				throw ADP.InvalidMixedUsageOfAccessTokenAndCredential();
			}
		}

		/// <summary>Occurs when SQL Server returns a warning or informational message.</summary>
		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001A63 RID: 6755 RVA: 0x000BB0D4 File Offset: 0x000BA4D4
		// (remove) Token: 0x06001A64 RID: 6756 RVA: 0x000BB0F4 File Offset: 0x000BA4F4
		[ResDescription("DbConnection_InfoMessage")]
		[ResCategory("DataCategory_InfoMessage")]
		public event SqlInfoMessageEventHandler InfoMessage
		{
			add
			{
				base.Events.AddHandler(SqlConnection.EventInfoMessage, value);
			}
			remove
			{
				base.Events.RemoveHandler(SqlConnection.EventInfoMessage, value);
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Data.SqlClient.SqlConnection.FireInfoMessageEventOnUserErrors" /> property.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Data.SqlClient.SqlConnection.FireInfoMessageEventOnUserErrors" /> property has been set; otherwise <see langword="false" />.</returns>
		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x000BB114 File Offset: 0x000BA514
		// (set) Token: 0x06001A66 RID: 6758 RVA: 0x000BB128 File Offset: 0x000BA528
		public bool FireInfoMessageEventOnUserErrors
		{
			get
			{
				return this._fireInfoMessageEventOnUserErrors;
			}
			set
			{
				this._fireInfoMessageEventOnUserErrors = value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x000BB13C File Offset: 0x000BA53C
		internal int ReconnectCount
		{
			get
			{
				return this._reconnectCount;
			}
		}

		/// <summary>Starts a database transaction.</summary>
		/// <returns>An object representing the new transaction.</returns>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Parallel transactions are not allowed when using Multiple Active Result Sets (MARS).</exception>
		/// <exception cref="T:System.InvalidOperationException">Parallel transactions are not supported.</exception>
		// Token: 0x06001A68 RID: 6760 RVA: 0x000BB150 File Offset: 0x000BA550
		public new SqlTransaction BeginTransaction()
		{
			return this.BeginTransaction(IsolationLevel.Unspecified, null);
		}

		/// <summary>Starts a database transaction with the specified isolation level.</summary>
		/// <param name="iso">The isolation level under which the transaction should run.</param>
		/// <returns>An object representing the new transaction.</returns>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Parallel transactions are not allowed when using Multiple Active Result Sets (MARS).</exception>
		/// <exception cref="T:System.InvalidOperationException">Parallel transactions are not supported.</exception>
		// Token: 0x06001A69 RID: 6761 RVA: 0x000BB168 File Offset: 0x000BA568
		public new SqlTransaction BeginTransaction(IsolationLevel iso)
		{
			return this.BeginTransaction(iso, null);
		}

		/// <summary>Starts a database transaction with the specified transaction name.</summary>
		/// <param name="transactionName">The name of the transaction.</param>
		/// <returns>An object representing the new transaction.</returns>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Parallel transactions are not allowed when using Multiple Active Result Sets (MARS).</exception>
		/// <exception cref="T:System.InvalidOperationException">Parallel transactions are not supported.</exception>
		// Token: 0x06001A6A RID: 6762 RVA: 0x000BB180 File Offset: 0x000BA580
		public SqlTransaction BeginTransaction(string transactionName)
		{
			return this.BeginTransaction(IsolationLevel.Unspecified, transactionName);
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x000BB198 File Offset: 0x000BA598
		protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<prov.SqlConnection.BeginDbTransaction|API> %d#, isolationLevel=%d{ds.IsolationLevel}", this.ObjectID, (int)isolationLevel);
			DbTransaction dbTransaction2;
			try
			{
				DbTransaction dbTransaction = this.BeginTransaction(isolationLevel);
				GC.KeepAlive(this);
				dbTransaction2 = dbTransaction;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dbTransaction2;
		}

		/// <summary>Starts a database transaction with the specified isolation level and transaction name.</summary>
		/// <param name="iso">The isolation level under which the transaction should run.</param>
		/// <param name="transactionName">The name of the transaction.</param>
		/// <returns>An object representing the new transaction.</returns>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Parallel transactions are not allowed when using Multiple Active Result Sets (MARS).</exception>
		/// <exception cref="T:System.InvalidOperationException">Parallel transactions are not supported.</exception>
		// Token: 0x06001A6C RID: 6764 RVA: 0x000BB1F0 File Offset: 0x000BA5F0
		public SqlTransaction BeginTransaction(IsolationLevel iso, string transactionName)
		{
			this.WaitForPendingReconnection();
			SqlStatistics sqlStatistics = null;
			string text = (ADP.IsEmpty(transactionName) ? "None" : transactionName);
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.BeginTransaction|API> %d#, iso=%d{ds.IsolationLevel}, transactionName='%ls'\n", this.ObjectID, (int)iso, text);
			SqlTransaction sqlTransaction2;
			try
			{
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				bool flag = true;
				SqlTransaction sqlTransaction;
				do
				{
					sqlTransaction = this.GetOpenConnection().BeginSqlTransaction(iso, transactionName, flag);
					flag = false;
				}
				while (sqlTransaction.InternalTransaction.ConnectionHasBeenRestored);
				GC.KeepAlive(this);
				sqlTransaction2 = sqlTransaction;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
				SqlStatistics.StopTimer(sqlStatistics);
			}
			return sqlTransaction2;
		}

		/// <summary>Changes the current database for an open <see cref="T:System.Data.SqlClient.SqlConnection" />.</summary>
		/// <param name="database">The name of the database to use instead of the current database.</param>
		/// <exception cref="T:System.ArgumentException">The database name is not valid.</exception>
		/// <exception cref="T:System.InvalidOperationException">The connection is not open.</exception>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Cannot change the database.</exception>
		// Token: 0x06001A6D RID: 6765 RVA: 0x000BB290 File Offset: 0x000BA690
		public override void ChangeDatabase(string database)
		{
			SqlStatistics sqlStatistics = null;
			this.RepairInnerConnection();
			Bid.CorrelationTrace("<sc.SqlConnection.ChangeDatabase|API|Correlation> ObjectID%d#, ActivityID %ls\n", this.ObjectID);
			TdsParser tdsParser = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this);
				sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
				this.InnerConnection.ChangeDatabase(database);
			}
			catch (OutOfMemoryException ex)
			{
				this.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(tdsParser);
				throw;
			}
			finally
			{
				SqlStatistics.StopTimer(sqlStatistics);
			}
		}

		/// <summary>Empties the connection pool.</summary>
		// Token: 0x06001A6E RID: 6766 RVA: 0x000BB378 File Offset: 0x000BA778
		public static void ClearAllPools()
		{
			new SqlClientPermission(PermissionState.Unrestricted).Demand();
			SqlConnectionFactory.SingletonInstance.ClearAllPools();
		}

		/// <summary>Empties the connection pool associated with the specified connection.</summary>
		/// <param name="connection">The <see cref="T:System.Data.SqlClient.SqlConnection" /> to be cleared from the pool.</param>
		// Token: 0x06001A6F RID: 6767 RVA: 0x000BB39C File Offset: 0x000BA79C
		public static void ClearPool(SqlConnection connection)
		{
			ADP.CheckArgumentNull(connection, "connection");
			DbConnectionOptions userConnectionOptions = connection.UserConnectionOptions;
			if (userConnectionOptions != null)
			{
				userConnectionOptions.DemandPermission();
				if (connection.IsContextConnection)
				{
					throw SQL.NotAvailableOnContextConnection();
				}
				SqlConnectionFactory.SingletonInstance.ClearPool(connection);
			}
		}

		/// <summary>Creates a new object that is a copy of the current instance.</summary>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x06001A70 RID: 6768 RVA: 0x000BB3E0 File Offset: 0x000BA7E0
		object ICloneable.Clone()
		{
			SqlConnection sqlConnection = new SqlConnection(this);
			Bid.Trace("<sc.SqlConnection.Clone|API> %d#, clone=%d#\n", this.ObjectID, sqlConnection.ObjectID);
			return sqlConnection;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000BB40C File Offset: 0x000BA80C
		private void CloseInnerConnection()
		{
			this.InnerConnection.CloseConnection(this, this.ConnectionFactory);
		}

		/// <summary>Closes the connection to the database. This is the preferred method of closing any open connection.</summary>
		/// <exception cref="T:System.Data.SqlClient.SqlException">The connection-level error that occurred while opening the connection.</exception>
		// Token: 0x06001A72 RID: 6770 RVA: 0x000BB42C File Offset: 0x000BA82C
		public override void Close()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.Close|API> %d#", this.ObjectID);
			Bid.CorrelationTrace("<sc.SqlConnection.Close|API|Correlation> ObjectID%d#, ActivityID %ls\n", this.ObjectID);
			try
			{
				SqlStatistics sqlStatistics = null;
				TdsParser tdsParser = null;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this);
					sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
					Task currentReconnectionTask = this._currentReconnectionTask;
					if (currentReconnectionTask != null && !currentReconnectionTask.IsCompleted)
					{
						CancellationTokenSource reconnectionCancellationSource = this._reconnectionCancellationSource;
						if (reconnectionCancellationSource != null)
						{
							reconnectionCancellationSource.Cancel();
						}
						AsyncHelper.WaitForCompletion(currentReconnectionTask, 0, null, false);
						if (this.State != ConnectionState.Open)
						{
							this.OnStateChange(DbConnectionInternal.StateChangeClosed);
						}
					}
					this.CancelOpenAndWait();
					this.CloseInnerConnection();
					GC.SuppressFinalize(this);
					if (this.Statistics != null)
					{
						ADP.TimerCurrent(out this._statistics._closeTimestamp);
					}
				}
				catch (OutOfMemoryException ex)
				{
					this.Abort(ex);
					throw;
				}
				catch (StackOverflowException ex2)
				{
					this.Abort(ex2);
					throw;
				}
				catch (ThreadAbortException ex3)
				{
					this.Abort(ex3);
					SqlInternalConnection.BestEffortCleanup(tdsParser);
					throw;
				}
				finally
				{
					SqlStatistics.StopTimer(sqlStatistics);
					if (this._lastIdentity != null)
					{
						this._lastIdentity.Dispose();
					}
				}
			}
			finally
			{
				SqlDebugContext sdc = this._sdc;
				this._sdc = null;
				Bid.ScopeLeave(ref intPtr);
				if (sdc != null)
				{
					sdc.Dispose();
				}
			}
		}

		/// <summary>Creates and returns a <see cref="T:System.Data.SqlClient.SqlCommand" /> object associated with the <see cref="T:System.Data.SqlClient.SqlConnection" />.</summary>
		/// <returns>A <see cref="T:System.Data.SqlClient.SqlCommand" /> object.</returns>
		// Token: 0x06001A73 RID: 6771 RVA: 0x000BB5D0 File Offset: 0x000BA9D0
		public new SqlCommand CreateCommand()
		{
			return new SqlCommand(null, this);
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x000BB5E4 File Offset: 0x000BA9E4
		private void DisposeMe(bool disposing)
		{
			this._credential = null;
			this._accessToken = null;
			if (!disposing)
			{
				SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds != null && !sqlInternalConnectionTds.ConnectionOptions.Pooling)
				{
					TdsParser parser = sqlInternalConnectionTds.Parser;
					if (parser != null && parser._physicalStateObj != null)
					{
						parser._physicalStateObj.DecrementPendingCallbacks(false);
					}
				}
			}
		}

		/// <summary>Enlists in the specified transaction as a distributed transaction.</summary>
		/// <param name="transaction">A reference to an existing <see cref="T:System.EnterpriseServices.ITransaction" /> in which to enlist.</param>
		// Token: 0x06001A75 RID: 6773 RVA: 0x000BB640 File Offset: 0x000BAA40
		public void EnlistDistributedTransaction(ITransaction transaction)
		{
			if (this.IsContextConnection)
			{
				throw SQL.NotAvailableOnContextConnection();
			}
			this.EnlistDistributedTransactionHelper(transaction);
		}

		/// <summary>Opens a database connection with the property settings specified by the <see cref="P:System.Data.SqlClient.SqlConnection.ConnectionString" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">Cannot open a connection without specifying a data source or server.  
		///  or  
		///  The connection is already open.</exception>
		/// <exception cref="T:System.Data.SqlClient.SqlException">A connection-level error occurred while opening the connection. If the <see cref="P:System.Data.SqlClient.SqlException.Number" /> property contains the value 18487 or 18488, this indicates that the specified password has expired or must be reset. See the <see cref="M:System.Data.SqlClient.SqlConnection.ChangePassword(System.String,System.String)" /> method for more information.  
		///  The <see langword="&lt;system.data.localdb&gt;" /> tag in the app.config file has invalid or unknown elements.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">There are two entries with the same name in the <see langword="&lt;localdbinstances&gt;" /> section.</exception>
		// Token: 0x06001A76 RID: 6774 RVA: 0x000BB664 File Offset: 0x000BAA64
		public override void Open()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.Open|API> %d#", this.ObjectID);
			Bid.CorrelationTrace("<sc.SqlConnection.Open|API|Correlation> ObjectID%d#, ActivityID %ls\n", this.ObjectID);
			try
			{
				if (this.StatisticsEnabled)
				{
					if (this._statistics == null)
					{
						this._statistics = new SqlStatistics();
					}
					else
					{
						this._statistics.ContinueOnNewConnection();
					}
				}
				SqlStatistics sqlStatistics = null;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
					if (!this.TryOpen(null))
					{
						throw ADP.InternalError(ADP.InternalErrorCode.SynchronousConnectReturnedPending);
					}
				}
				finally
				{
					SqlStatistics.StopTimer(sqlStatistics);
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x000BB728 File Offset: 0x000BAB28
		internal void RegisterWaitingForReconnect(Task waitingTask)
		{
			if (((SqlConnectionString)this.ConnectionOptions).MARS)
			{
				return;
			}
			Interlocked.CompareExchange<Task>(ref this._asyncWaitingForReconnection, waitingTask, null);
			if (this._asyncWaitingForReconnection != waitingTask)
			{
				throw SQL.MARSUnspportedOnConnection();
			}
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x000BB768 File Offset: 0x000BAB68
		private async Task ReconnectAsync(int timeout)
		{
			try
			{
				long commandTimeoutExpiration = 0L;
				if (timeout > 0)
				{
					commandTimeoutExpiration = ADP.TimerCurrent() + ADP.TimerFromSeconds(timeout);
				}
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				this._reconnectionCancellationSource = cancellationTokenSource;
				CancellationToken ctoken = cancellationTokenSource.Token;
				int retryCount = this._connectRetryCount;
				for (int attempt = 0; attempt < retryCount; attempt++)
				{
					if (ctoken.IsCancellationRequested)
					{
						Bid.Trace("<sc.SqlConnection.ReconnectAsync|INFO> Orginal ClientConnectionID %ls - reconnection cancelled\n", this._originalConnectionId.ToString());
						return;
					}
					try
					{
						this._impersonateIdentity = this._lastIdentity;
						try
						{
							base.ForceNewConnection = true;
							await this.OpenAsync(ctoken).ConfigureAwait(false);
							this._reconnectCount++;
						}
						finally
						{
							this._impersonateIdentity = null;
							base.ForceNewConnection = false;
						}
						Bid.Trace("<sc.SqlConnection.ReconnectIfNeeded|INFO> Reconnection suceeded.  ClientConnectionID %ls -> %ls \n", this._originalConnectionId.ToString(), this.ClientConnectionId.ToString());
						return;
					}
					catch (SqlException ex)
					{
						Bid.Trace("<sc.SqlConnection.ReconnectAsyncINFO> Orginal ClientConnectionID %ls - reconnection attempt failed error %ls\n", this._originalConnectionId.ToString(), ex.Message);
						if (attempt == retryCount - 1)
						{
							Bid.Trace("<sc.SqlConnection.ReconnectAsync|INFO> Orginal ClientConnectionID %ls - give up reconnection\n", this._originalConnectionId.ToString());
							throw SQL.CR_AllAttemptsFailed(ex, this._originalConnectionId);
						}
						if (timeout > 0 && ADP.TimerRemaining(commandTimeoutExpiration) < ADP.TimerFromSeconds(this.ConnectRetryInterval))
						{
							throw SQL.CR_NextAttemptWillExceedQueryTimeout(ex, this._originalConnectionId);
						}
					}
					await Task.Delay(1000 * this.ConnectRetryInterval, ctoken).ConfigureAwait(false);
				}
				ctoken = default(CancellationToken);
			}
			finally
			{
				this._recoverySessionData = null;
				this._supressStateChangeForReconnection = false;
			}
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x000BB7B4 File Offset: 0x000BABB4
		internal Task ValidateAndReconnect(Action beforeDisconnect, int timeout)
		{
			Task task = this._currentReconnectionTask;
			while (task != null && task.IsCompleted)
			{
				Interlocked.CompareExchange<Task>(ref this._currentReconnectionTask, null, task);
				task = this._currentReconnectionTask;
			}
			if (task == null)
			{
				if (this._connectRetryCount > 0)
				{
					SqlInternalConnectionTds openTdsConnection = this.GetOpenTdsConnection();
					if (openTdsConnection._sessionRecoveryAcknowledged)
					{
						TdsParserStateObject physicalStateObj = openTdsConnection.Parser._physicalStateObj;
						if (!physicalStateObj.ValidateSNIConnection())
						{
							if (openTdsConnection.Parser._sessionPool != null && openTdsConnection.Parser._sessionPool.ActiveSessionsCount > 0)
							{
								if (beforeDisconnect != null)
								{
									beforeDisconnect();
								}
								this.OnError(SQL.CR_UnrecoverableClient(this.ClientConnectionId), true, null);
							}
							SessionData currentSessionData = openTdsConnection.CurrentSessionData;
							if (currentSessionData._unrecoverableStatesCount == 0)
							{
								bool flag = false;
								object reconnectLock = this._reconnectLock;
								lock (reconnectLock)
								{
									openTdsConnection.CheckEnlistedTransactionBinding();
									task = this._currentReconnectionTask;
									if (task == null)
									{
										if (currentSessionData._unrecoverableStatesCount == 0)
										{
											this._originalConnectionId = this.ClientConnectionId;
											Bid.Trace("<sc.SqlConnection.ReconnectIfNeeded|INFO> Connection ClientConnectionID %ls is invalid, reconnecting\n", this._originalConnectionId.ToString());
											this._recoverySessionData = currentSessionData;
											if (beforeDisconnect != null)
											{
												beforeDisconnect();
											}
											try
											{
												this._supressStateChangeForReconnection = true;
												openTdsConnection.DoomThisConnection();
											}
											catch (SqlException)
											{
											}
											task = Task.Run(() => this.ReconnectAsync(timeout));
											this._currentReconnectionTask = task;
										}
									}
									else
									{
										flag = true;
									}
								}
								if (flag && beforeDisconnect != null)
								{
									beforeDisconnect();
								}
							}
							else
							{
								if (beforeDisconnect != null)
								{
									beforeDisconnect();
								}
								this.OnError(SQL.CR_UnrecoverableServer(this.ClientConnectionId), true, null);
							}
						}
					}
				}
			}
			else if (beforeDisconnect != null)
			{
				beforeDisconnect();
			}
			return task;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x000BB99C File Offset: 0x000BAD9C
		private void WaitForPendingReconnection()
		{
			Task currentReconnectionTask = this._currentReconnectionTask;
			if (currentReconnectionTask != null && !currentReconnectionTask.IsCompleted)
			{
				AsyncHelper.WaitForCompletion(currentReconnectionTask, 0, null, false);
			}
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x000BB9C4 File Offset: 0x000BADC4
		private void CancelOpenAndWait()
		{
			Tuple<TaskCompletionSource<DbConnectionInternal>, Task> currentCompletion = this._currentCompletion;
			if (currentCompletion != null)
			{
				currentCompletion.Item1.TrySetCanceled();
				((IAsyncResult)currentCompletion.Item2).AsyncWaitHandle.WaitOne();
			}
		}

		/// <summary>An asynchronous version of <see cref="M:System.Data.SqlClient.SqlConnection.Open" />, which opens a database connection with the property settings specified by the <see cref="P:System.Data.SqlClient.SqlConnection.ConnectionString" />. The cancellation token can be used to request that the operation be abandoned before the connection timeout elapses.  Exceptions will be propagated via the returned Task. If the connection timeout time elapses without successfully connecting, the returned Task will be marked as faulted with an Exception. The implementation returns a Task without blocking the calling thread for both pooled and non-pooled connections.</summary>
		/// <param name="cancellationToken">The cancellation instruction.</param>
		/// <returns>A task representing the asynchronous operation.</returns>
		/// <exception cref="T:System.InvalidOperationException">Calling <see cref="M:System.Data.SqlClient.SqlConnection.OpenAsync(System.Threading.CancellationToken)" /> more than once for the same instance before task completion.  
		///  <see langword="Context Connection=true" /> is specified in the connection string.  
		///  A connection was not available from the connection pool before the connection time out elapsed.</exception>
		/// <exception cref="T:System.Data.SqlClient.SqlException">Any error returned by SQL Server that occurred while opening the connection.</exception>
		// Token: 0x06001A7C RID: 6780 RVA: 0x000BB9F8 File Offset: 0x000BADF8
		public override Task OpenAsync(CancellationToken cancellationToken)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.OpenAsync|API> %d#", this.ObjectID);
			Bid.CorrelationTrace("<sc.SqlConnection.OpenAsync|API|Correlation> ObjectID%d#, ActivityID %ls\n", this.ObjectID);
			Task task;
			try
			{
				if (this.StatisticsEnabled)
				{
					if (this._statistics == null)
					{
						this._statistics = new SqlStatistics();
					}
					else
					{
						this._statistics.ContinueOnNewConnection();
					}
				}
				SqlStatistics sqlStatistics = null;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					sqlStatistics = SqlStatistics.StartTimer(this.Statistics);
					Transaction currentTransaction = ADP.GetCurrentTransaction();
					TaskCompletionSource<DbConnectionInternal> completion = new TaskCompletionSource<DbConnectionInternal>(currentTransaction);
					TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
					if (cancellationToken.IsCancellationRequested)
					{
						taskCompletionSource.SetCanceled();
						task = taskCompletionSource.Task;
					}
					else if (this.IsContextConnection)
					{
						taskCompletionSource.SetException(ADP.ExceptionWithStackTrace(SQL.NotAvailableOnContextConnection()));
						task = taskCompletionSource.Task;
					}
					else
					{
						bool flag;
						try
						{
							flag = this.TryOpen(completion);
						}
						catch (Exception ex)
						{
							taskCompletionSource.SetException(ex);
							return taskCompletionSource.Task;
						}
						if (flag)
						{
							taskCompletionSource.SetResult(null);
							task = taskCompletionSource.Task;
						}
						else
						{
							CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
							if (cancellationToken.CanBeCanceled)
							{
								cancellationTokenRegistration = cancellationToken.Register(delegate
								{
									completion.TrySetCanceled();
								});
							}
							SqlConnection.OpenAsyncRetry openAsyncRetry = new SqlConnection.OpenAsyncRetry(this, completion, taskCompletionSource, cancellationTokenRegistration);
							this._currentCompletion = new Tuple<TaskCompletionSource<DbConnectionInternal>, Task>(completion, taskCompletionSource.Task);
							completion.Task.ContinueWith(new Action<Task<DbConnectionInternal>>(openAsyncRetry.Retry), TaskScheduler.Default);
							task = taskCompletionSource.Task;
						}
					}
				}
				finally
				{
					SqlStatistics.StopTimer(sqlStatistics);
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return task;
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x000BBBDC File Offset: 0x000BAFDC
		private bool TryOpen(TaskCompletionSource<DbConnectionInternal> retry)
		{
			SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
			this._applyTransientFaultHandling = retry == null && sqlConnectionString != null && sqlConnectionString.ConnectRetryCount > 0;
			if (sqlConnectionString != null && (sqlConnectionString.Authentication == SqlAuthenticationMethod.SqlPassword || sqlConnectionString.Authentication == SqlAuthenticationMethod.ActiveDirectoryPassword) && (!sqlConnectionString.HasUserIdKeyword || !sqlConnectionString.HasPasswordKeyword) && this._credential == null)
			{
				throw SQL.CredentialsNotProvided(sqlConnectionString.Authentication);
			}
			if (this._impersonateIdentity != null)
			{
				using (WindowsIdentity currentWindowsIdentity = DbConnectionPoolIdentity.GetCurrentWindowsIdentity())
				{
					if (this._impersonateIdentity.User == currentWindowsIdentity.User)
					{
						return this.TryOpenInner(retry);
					}
					using (this._impersonateIdentity.Impersonate())
					{
						return this.TryOpenInner(retry);
					}
				}
			}
			if (this.UsesIntegratedSecurity(sqlConnectionString) || this.UsesActiveDirectoryIntegrated(sqlConnectionString))
			{
				this._lastIdentity = DbConnectionPoolIdentity.GetCurrentWindowsIdentity();
			}
			else
			{
				this._lastIdentity = null;
			}
			return this.TryOpenInner(retry);
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x000BBD08 File Offset: 0x000BB108
		private bool TryOpenInner(TaskCompletionSource<DbConnectionInternal> retry)
		{
			TdsParser tdsParser = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if (base.ForceNewConnection)
				{
					if (!this.InnerConnection.TryReplaceConnection(this, this.ConnectionFactory, retry, this.UserConnectionOptions))
					{
						return false;
					}
				}
				else if (!this.InnerConnection.TryOpenConnection(this, this.ConnectionFactory, retry, this.UserConnectionOptions))
				{
					return false;
				}
				tdsParser = SqlInternalConnection.GetBestEffortCleanupTarget(this);
				SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds == null)
				{
					SqlInternalConnectionSmi sqlInternalConnectionSmi = this.InnerConnection as SqlInternalConnectionSmi;
					sqlInternalConnectionSmi.AutomaticEnlistment();
				}
				else
				{
					if (!sqlInternalConnectionTds.ConnectionOptions.Pooling)
					{
						GC.ReRegisterForFinalize(this);
					}
					if (this.StatisticsEnabled)
					{
						ADP.TimerCurrent(out this._statistics._openTimestamp);
						sqlInternalConnectionTds.Parser.Statistics = this._statistics;
					}
					else
					{
						sqlInternalConnectionTds.Parser.Statistics = null;
						this._statistics = null;
					}
					this.CompleteOpen();
				}
			}
			catch (OutOfMemoryException ex)
			{
				this.Abort(ex);
				throw;
			}
			catch (StackOverflowException ex2)
			{
				this.Abort(ex2);
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				this.Abort(ex3);
				SqlInternalConnection.BestEffortCleanup(tdsParser);
				throw;
			}
			return true;
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x000BBE6C File Offset: 0x000BB26C
		internal bool HasLocalTransaction
		{
			get
			{
				return this.GetOpenConnection().HasLocalTransaction;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001A80 RID: 6784 RVA: 0x000BBE84 File Offset: 0x000BB284
		internal bool HasLocalTransactionFromAPI
		{
			get
			{
				Task currentReconnectionTask = this._currentReconnectionTask;
				return (currentReconnectionTask == null || currentReconnectionTask.IsCompleted) && this.GetOpenConnection().HasLocalTransactionFromAPI;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x000BBEB0 File Offset: 0x000BB2B0
		internal bool IsShiloh
		{
			get
			{
				return this._currentReconnectionTask != null || this.GetOpenConnection().IsShiloh;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x000BBED4 File Offset: 0x000BB2D4
		internal bool IsYukonOrNewer
		{
			get
			{
				return this._currentReconnectionTask != null || this.GetOpenConnection().IsYukonOrNewer;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x000BBEF8 File Offset: 0x000BB2F8
		internal bool IsKatmaiOrNewer
		{
			get
			{
				return this._currentReconnectionTask != null || this.GetOpenConnection().IsKatmaiOrNewer;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001A84 RID: 6788 RVA: 0x000BBF1C File Offset: 0x000BB31C
		internal TdsParser Parser
		{
			get
			{
				SqlInternalConnectionTds sqlInternalConnectionTds = this.GetOpenConnection() as SqlInternalConnectionTds;
				if (sqlInternalConnectionTds == null)
				{
					throw SQL.NotAvailableOnContextConnection();
				}
				return sqlInternalConnectionTds.Parser;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x000BBF44 File Offset: 0x000BB344
		internal bool Asynchronous
		{
			get
			{
				SqlConnectionString sqlConnectionString = (SqlConnectionString)this.ConnectionOptions;
				return sqlConnectionString != null && sqlConnectionString.Asynchronous;
			}
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000BBF68 File Offset: 0x000BB368
		internal void ValidateConnectionForExecute(string method, SqlCommand command)
		{
			Task asyncWaitingForReconnection = this._asyncWaitingForReconnection;
			if (asyncWaitingForReconnection != null)
			{
				if (!asyncWaitingForReconnection.IsCompleted)
				{
					throw SQL.MARSUnspportedOnConnection();
				}
				Interlocked.CompareExchange<Task>(ref this._asyncWaitingForReconnection, null, asyncWaitingForReconnection);
			}
			if (this._currentReconnectionTask != null)
			{
				Task currentReconnectionTask = this._currentReconnectionTask;
				if (currentReconnectionTask != null && !currentReconnectionTask.IsCompleted)
				{
					return;
				}
			}
			SqlInternalConnection openConnection = this.GetOpenConnection(method);
			openConnection.ValidateConnectionForExecute(command);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000BBFC8 File Offset: 0x000BB3C8
		internal static string FixupDatabaseTransactionName(string name)
		{
			if (!ADP.IsEmpty(name))
			{
				return SqlServerEscapeHelper.EscapeIdentifier(name);
			}
			return name;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000BBFE8 File Offset: 0x000BB3E8
		internal void OnError(SqlException exception, bool breakConnection, Action<Action> wrapCloseInAction)
		{
			if (breakConnection && ConnectionState.Open == this.State)
			{
				if (wrapCloseInAction != null)
				{
					int capturedCloseCount = this._closeCount;
					Action action = delegate
					{
						if (capturedCloseCount == this._closeCount)
						{
							Bid.Trace("<sc.SqlConnection.OnError|INFO> %d#, Connection broken.\n", this.ObjectID);
							this.Close();
						}
					};
					wrapCloseInAction(action);
				}
				else
				{
					Bid.Trace("<sc.SqlConnection.OnError|INFO> %d#, Connection broken.\n", this.ObjectID);
					this.Close();
				}
			}
			if (exception.Class >= 11)
			{
				throw exception;
			}
			this.OnInfoMessage(new SqlInfoMessageEventArgs(exception));
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000BC064 File Offset: 0x000BB464
		private void CompleteOpen()
		{
			if (!this.GetOpenConnection().IsYukonOrNewer && Debugger.IsAttached)
			{
				bool flag = false;
				try
				{
					new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
					flag = true;
				}
				catch (SecurityException ex)
				{
					ADP.TraceExceptionWithoutRethrow(ex);
				}
				if (flag)
				{
					this.CheckSQLDebugOnConnect();
				}
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x000BC0C4 File Offset: 0x000BB4C4
		internal SqlInternalConnection GetOpenConnection()
		{
			SqlInternalConnection sqlInternalConnection = this.InnerConnection as SqlInternalConnection;
			if (sqlInternalConnection == null)
			{
				throw ADP.ClosedConnectionError();
			}
			return sqlInternalConnection;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x000BC0E8 File Offset: 0x000BB4E8
		internal SqlInternalConnection GetOpenConnection(string method)
		{
			DbConnectionInternal innerConnection = this.InnerConnection;
			SqlInternalConnection sqlInternalConnection = innerConnection as SqlInternalConnection;
			if (sqlInternalConnection == null)
			{
				throw ADP.OpenConnectionRequired(method, innerConnection.State);
			}
			return sqlInternalConnection;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x000BC114 File Offset: 0x000BB514
		internal SqlInternalConnectionTds GetOpenTdsConnection()
		{
			SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
			if (sqlInternalConnectionTds == null)
			{
				throw ADP.ClosedConnectionError();
			}
			return sqlInternalConnectionTds;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000BC138 File Offset: 0x000BB538
		internal SqlInternalConnectionTds GetOpenTdsConnection(string method)
		{
			SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
			if (sqlInternalConnectionTds == null)
			{
				throw ADP.OpenConnectionRequired(method, this.InnerConnection.State);
			}
			return sqlInternalConnectionTds;
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000BC168 File Offset: 0x000BB568
		internal void OnInfoMessage(SqlInfoMessageEventArgs imevent)
		{
			bool flag;
			this.OnInfoMessage(imevent, out flag);
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000BC180 File Offset: 0x000BB580
		internal void OnInfoMessage(SqlInfoMessageEventArgs imevent, out bool notified)
		{
			if (Bid.TraceOn)
			{
				Bid.Trace("<sc.SqlConnection.OnInfoMessage|API|INFO> %d#, Message='%ls'\n", this.ObjectID, (imevent != null) ? imevent.Message : "");
			}
			SqlInfoMessageEventHandler sqlInfoMessageEventHandler = (SqlInfoMessageEventHandler)base.Events[SqlConnection.EventInfoMessage];
			if (sqlInfoMessageEventHandler != null)
			{
				notified = true;
				try
				{
					sqlInfoMessageEventHandler(this, imevent);
					return;
				}
				catch (Exception ex)
				{
					if (!ADP.IsCatchableOrSecurityExceptionType(ex))
					{
						throw;
					}
					ADP.TraceExceptionWithoutRethrow(ex);
					return;
				}
			}
			notified = false;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000BC20C File Offset: 0x000BB60C
		private void CheckSQLDebugOnConnect()
		{
			uint currentProcessId = (uint)SafeNativeMethods.GetCurrentProcessId();
			string text;
			if (ADP.IsPlatformNT5)
			{
				text = "Global\\SqlClientSSDebug";
			}
			else
			{
				text = "SqlClientSSDebug";
			}
			text += currentProcessId.ToString(CultureInfo.InvariantCulture);
			IntPtr intPtr = NativeMethods.OpenFileMappingA(4, false, text);
			if (ADP.PtrZero != intPtr)
			{
				IntPtr intPtr2 = NativeMethods.MapViewOfFile(intPtr, 4, 0, 0, IntPtr.Zero);
				if (ADP.PtrZero != intPtr2)
				{
					SqlDebugContext sqlDebugContext = new SqlDebugContext();
					sqlDebugContext.hMemMap = intPtr;
					sqlDebugContext.pMemMap = intPtr2;
					sqlDebugContext.pid = currentProcessId;
					this.CheckSQLDebug(sqlDebugContext);
					this._sdc = sqlDebugContext;
				}
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000BC2A4 File Offset: 0x000BB6A4
		internal void CheckSQLDebug()
		{
			if (this._sdc != null)
			{
				this.CheckSQLDebug(this._sdc);
			}
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x000BC2C8 File Offset: 0x000BB6C8
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private void CheckSQLDebug(SqlDebugContext sdc)
		{
			uint currentThreadId = (uint)AppDomain.GetCurrentThreadId();
			SqlConnection.RefreshMemoryMappedData(sdc);
			if (!sdc.active && sdc.fOption)
			{
				sdc.active = true;
				sdc.tid = currentThreadId;
				try
				{
					this.IssueSQLDebug(1U, sdc.machineName, sdc.pid, sdc.dbgpid, sdc.sdiDllName, sdc.data);
					sdc.tid = 0U;
				}
				catch
				{
					sdc.active = false;
					throw;
				}
			}
			if (sdc.active)
			{
				if (!sdc.fOption)
				{
					sdc.Dispose();
					this.IssueSQLDebug(0U, null, 0U, 0U, null, null);
					return;
				}
				if (sdc.tid != currentThreadId)
				{
					sdc.tid = currentThreadId;
					try
					{
						this.IssueSQLDebug(2U, null, sdc.pid, sdc.tid, null, null);
					}
					catch
					{
						sdc.tid = 0U;
						throw;
					}
				}
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000BC3C4 File Offset: 0x000BB7C4
		private void IssueSQLDebug(uint option, string machineName, uint pid, uint id, string sdiDllName, byte[] data)
		{
			if (this.GetOpenConnection().IsYukonOrNewer)
			{
				return;
			}
			SqlCommand sqlCommand = new SqlCommand("sp_sdidebug", this);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = new SqlParameter(null, SqlDbType.VarChar, TdsEnums.SQLDEBUG_MODE_NAMES[(int)option].Length);
			sqlParameter.Value = TdsEnums.SQLDEBUG_MODE_NAMES[(int)option];
			sqlCommand.Parameters.Add(sqlParameter);
			if (option == 1U)
			{
				sqlParameter = new SqlParameter(null, SqlDbType.VarChar, sdiDllName.Length);
				sqlParameter.Value = sdiDllName;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlParameter = new SqlParameter(null, SqlDbType.VarChar, machineName.Length);
				sqlParameter.Value = machineName;
				sqlCommand.Parameters.Add(sqlParameter);
			}
			if (option != 0U)
			{
				sqlParameter = new SqlParameter(null, SqlDbType.Int);
				sqlParameter.Value = pid;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlParameter = new SqlParameter(null, SqlDbType.Int);
				sqlParameter.Value = id;
				sqlCommand.Parameters.Add(sqlParameter);
			}
			if (option == 1U)
			{
				sqlParameter = new SqlParameter(null, SqlDbType.VarBinary, (data != null) ? data.Length : 0);
				sqlParameter.Value = data;
				sqlCommand.Parameters.Add(sqlParameter);
			}
			sqlCommand.ExecuteNonQuery();
		}

		/// <summary>Changes the SQL Server password for the user indicated in the connection string to the supplied new password.</summary>
		/// <param name="connectionString">The connection string that contains enough information to connect to the server that you want. The connection string must contain the user ID and the current password.</param>
		/// <param name="newPassword">The new password to set. This password must comply with any password security policy set on the server, including minimum length, requirements for specific characters, and so on.</param>
		/// <exception cref="T:System.ArgumentException">The connection string includes the option to use integrated security.  
		///  Or  
		///  The <paramref name="newPassword" /> exceeds 128 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">Either the <paramref name="connectionString" /> or the <paramref name="newPassword" /> parameter is null.</exception>
		// Token: 0x06001A94 RID: 6804 RVA: 0x000BC4E8 File Offset: 0x000BB8E8
		public static void ChangePassword(string connectionString, string newPassword)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.ChangePassword|API>");
			Bid.CorrelationTrace("<sc.SqlConnection.ChangePassword|API|Correlation> ActivityID %ls\n");
			try
			{
				if (ADP.IsEmpty(connectionString))
				{
					throw SQL.ChangePasswordArgumentMissing("connectionString");
				}
				if (ADP.IsEmpty(newPassword))
				{
					throw SQL.ChangePasswordArgumentMissing("newPassword");
				}
				if (128 < newPassword.Length)
				{
					throw ADP.InvalidArgumentLength("newPassword", 128);
				}
				SqlConnectionPoolKey sqlConnectionPoolKey = new SqlConnectionPoolKey(connectionString, null, null);
				SqlConnectionString sqlConnectionString = SqlConnectionFactory.FindSqlConnectionOptions(sqlConnectionPoolKey);
				if (sqlConnectionString.IntegratedSecurity || sqlConnectionString.Authentication == SqlAuthenticationMethod.ActiveDirectoryIntegrated)
				{
					throw SQL.ChangePasswordConflictsWithSSPI();
				}
				if (!ADP.IsEmpty(sqlConnectionString.AttachDBFilename))
				{
					throw SQL.ChangePasswordUseOfUnallowedKey("attachdbfilename");
				}
				if (sqlConnectionString.ContextConnection)
				{
					throw SQL.ChangePasswordUseOfUnallowedKey("context connection");
				}
				PermissionSet permissionSet = sqlConnectionString.CreatePermissionSet();
				permissionSet.Demand();
				SqlConnection.ChangePassword(connectionString, sqlConnectionString, null, newPassword, null);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		/// <summary>Changes the SQL Server password for the user indicated in the <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</summary>
		/// <param name="connectionString">The connection string that contains enough information to connect to a server. The connection string should not use any of the following connection string keywords: <see langword="Integrated Security = true" />, <see langword="UserId" />, or <see langword="Password" />; or <see langword="ContextConnection = true" />.</param>
		/// <param name="credential">A <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</param>
		/// <param name="newSecurePassword">The new password. <paramref name="newSecurePassword" /> must be read only. The password must also comply with any password security policy set on the server (for example, minimum length and requirements for specific characters).</param>
		/// <exception cref="T:System.ArgumentException">The connection string contains any combination of <see langword="UserId" />, <see langword="Password" />, or <see langword="Integrated Security=true" />.
		/// -or-
		/// The connection string contains <see langword="Context Connection=true" />.  
		/// -or-
		/// <paramref name="newSecurePassword" /> (or <paramref name="newPassword" />) is greater than 128 characters.
		/// -or-
		/// <paramref name="newSecurePassword" /> (or <paramref name="newPassword" />) is not read only.
		/// -or-
		/// <paramref name="newSecurePassword" /> (or <paramref name="newPassword" />) is an empty string.</exception>
		/// <exception cref="T:System.ArgumentNullException">One of the parameters (<paramref name="connectionString" />, <paramref name="credential" />, or <paramref name="newSecurePassword" />) is null.</exception>
		// Token: 0x06001A95 RID: 6805 RVA: 0x000BC5E0 File Offset: 0x000BB9E0
		public static void ChangePassword(string connectionString, SqlCredential credential, SecureString newSecurePassword)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlConnection.ChangePassword|API>");
			Bid.CorrelationTrace("<sc.SqlConnection.ChangePassword|API|Correlation> ActivityID %ls\n");
			try
			{
				if (ADP.IsEmpty(connectionString))
				{
					throw SQL.ChangePasswordArgumentMissing("connectionString");
				}
				if (credential == null)
				{
					throw SQL.ChangePasswordArgumentMissing("credential");
				}
				if (newSecurePassword == null || newSecurePassword.Length == 0)
				{
					throw SQL.ChangePasswordArgumentMissing("newSecurePassword");
				}
				if (!newSecurePassword.IsReadOnly())
				{
					throw ADP.MustBeReadOnly("newSecurePassword");
				}
				if (128 < newSecurePassword.Length)
				{
					throw ADP.InvalidArgumentLength("newSecurePassword", 128);
				}
				SqlConnectionPoolKey sqlConnectionPoolKey = new SqlConnectionPoolKey(connectionString, credential, null);
				SqlConnectionString sqlConnectionString = SqlConnectionFactory.FindSqlConnectionOptions(sqlConnectionPoolKey);
				if (!ADP.IsEmpty(sqlConnectionString.UserID) || !ADP.IsEmpty(sqlConnectionString.Password))
				{
					throw ADP.InvalidMixedArgumentOfSecureAndClearCredential();
				}
				if (sqlConnectionString.IntegratedSecurity || sqlConnectionString.Authentication == SqlAuthenticationMethod.ActiveDirectoryIntegrated)
				{
					throw SQL.ChangePasswordConflictsWithSSPI();
				}
				if (!ADP.IsEmpty(sqlConnectionString.AttachDBFilename))
				{
					throw SQL.ChangePasswordUseOfUnallowedKey("attachdbfilename");
				}
				if (sqlConnectionString.ContextConnection)
				{
					throw SQL.ChangePasswordUseOfUnallowedKey("context connection");
				}
				PermissionSet permissionSet = sqlConnectionString.CreatePermissionSet();
				permissionSet.Demand();
				SqlConnection.ChangePassword(connectionString, sqlConnectionString, credential, null, newSecurePassword);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x000BC71C File Offset: 0x000BBB1C
		private static void ChangePassword(string connectionString, SqlConnectionString connectionOptions, SqlCredential credential, string newPassword, SecureString newSecurePassword)
		{
			using (SqlInternalConnectionTds sqlInternalConnectionTds = new SqlInternalConnectionTds(null, connectionOptions, credential, null, newPassword, newSecurePassword, false, null, null, null, null, false, null))
			{
				if (!sqlInternalConnectionTds.IsYukonOrNewer)
				{
					throw SQL.ChangePasswordRequiresYukon();
				}
			}
			SqlConnectionPoolKey sqlConnectionPoolKey = new SqlConnectionPoolKey(connectionString, credential, null);
			SqlConnectionFactory.SingletonInstance.ClearPool(sqlConnectionPoolKey);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000BC788 File Offset: 0x000BBB88
		internal void RegisterForConnectionCloseNotification<T>(ref Task<T> outterTask, object value, int tag)
		{
			outterTask = outterTask.ContinueWith<Task<T>>(delegate(Task<T> task)
			{
				this.RemoveWeakReference(value);
				return task;
			}, TaskScheduler.Default).Unwrap<T>();
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000BC7C8 File Offset: 0x000BBBC8
		private static void RefreshMemoryMappedData(SqlDebugContext sdc)
		{
			MEMMAP memmap = (MEMMAP)Marshal.PtrToStructure(sdc.pMemMap, typeof(MEMMAP));
			sdc.dbgpid = memmap.dbgpid;
			sdc.fOption = memmap.fOption == 1U;
			Encoding encoding = Encoding.GetEncoding(1252);
			sdc.machineName = encoding.GetString(memmap.rgbMachineName, 0, memmap.rgbMachineName.Length);
			sdc.sdiDllName = encoding.GetString(memmap.rgbDllName, 0, memmap.rgbDllName.Length);
			sdc.data = memmap.rgbData;
		}

		/// <summary>If statistics gathering is enabled, all values are reset to zero.</summary>
		// Token: 0x06001A99 RID: 6809 RVA: 0x000BC85C File Offset: 0x000BBC5C
		public void ResetStatistics()
		{
			if (this.IsContextConnection)
			{
				throw SQL.NotAvailableOnContextConnection();
			}
			if (this.Statistics != null)
			{
				this.Statistics.Reset();
				if (ConnectionState.Open == this.State)
				{
					ADP.TimerCurrent(out this._statistics._openTimestamp);
				}
			}
		}

		/// <summary>Returns a name value pair collection of statistics at the point in time the method is called.</summary>
		/// <returns>Returns a reference of type <see cref="T:System.Collections.IDictionary" /> of <see cref="T:System.Collections.DictionaryEntry" /> items.</returns>
		// Token: 0x06001A9A RID: 6810 RVA: 0x000BC8A4 File Offset: 0x000BBCA4
		public IDictionary RetrieveStatistics()
		{
			if (this.IsContextConnection)
			{
				throw SQL.NotAvailableOnContextConnection();
			}
			if (this.Statistics != null)
			{
				this.UpdateStatistics();
				return this.Statistics.GetHashtable();
			}
			return new SqlStatistics().GetHashtable();
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000BC8E4 File Offset: 0x000BBCE4
		private void UpdateStatistics()
		{
			if (ConnectionState.Open == this.State)
			{
				ADP.TimerCurrent(out this._statistics._closeTimestamp);
			}
			this.Statistics.UpdateStatistics();
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000BC918 File Offset: 0x000BBD18
		private Assembly ResolveTypeAssembly(AssemblyName asmRef, bool throwOnError)
		{
			if (string.Compare(asmRef.Name, "Microsoft.SqlServer.Types", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (Bid.TraceOn && asmRef.Version != this.TypeSystemAssemblyVersion)
				{
					Bid.Trace("<sc.SqlConnection.ResolveTypeAssembly> SQL CLR type version change: Server sent %ls, client will instantiate %ls", asmRef.Version.ToString(), this.TypeSystemAssemblyVersion.ToString());
				}
				asmRef.Version = this.TypeSystemAssemblyVersion;
			}
			Assembly assembly;
			try
			{
				assembly = Assembly.Load(asmRef);
			}
			catch (Exception ex)
			{
				if (throwOnError || !ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				assembly = null;
			}
			return assembly;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000BC9B8 File Offset: 0x000BBDB8
		internal void CheckGetExtendedUDTInfo(SqlMetaDataPriv metaData, bool fThrow)
		{
			if (metaData.udtType == null)
			{
				metaData.udtType = Type.GetType(metaData.udtAssemblyQualifiedName, (AssemblyName asmRef) => this.ResolveTypeAssembly(asmRef, fThrow), null, fThrow);
				if (fThrow && metaData.udtType == null)
				{
					throw SQL.UDTUnexpectedResult(metaData.udtAssemblyQualifiedName);
				}
			}
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000BCA30 File Offset: 0x000BBE30
		internal object GetUdtValue(object value, SqlMetaDataPriv metaData, bool returnDBNull)
		{
			if (returnDBNull && ADP.IsNull(value))
			{
				return DBNull.Value;
			}
			if (ADP.IsNull(value))
			{
				Type udtType = metaData.udtType;
				return udtType.InvokeMember("Null", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty, null, null, new object[0], CultureInfo.InvariantCulture);
			}
			MemoryStream memoryStream = new MemoryStream((byte[])value);
			return SerializationHelperSql9.Deserialize(memoryStream, metaData.udtType);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x000BCA9C File Offset: 0x000BBE9C
		internal byte[] GetBytes(object o)
		{
			Format format = Format.Native;
			int num = 0;
			return this.GetBytes(o, out format, out num);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000BCAB8 File Offset: 0x000BBEB8
		internal byte[] GetBytes(object o, out Format format, out int maxSize)
		{
			SqlUdtInfo infoFromType = AssemblyCache.GetInfoFromType(o.GetType());
			maxSize = infoFromType.MaxByteSize;
			format = infoFromType.SerializationFormat;
			if (maxSize < -1 || maxSize >= 65535)
			{
				Type type = o.GetType();
				throw new InvalidOperationException(((type != null) ? type.ToString() : null) + ": invalid Size");
			}
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream((maxSize < 0) ? 0 : maxSize))
			{
				SerializationHelperSql9.Serialize(memoryStream, o);
				array = memoryStream.ToArray();
			}
			return array;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlClient.SqlConnection" /> class.</summary>
		// Token: 0x06001AA1 RID: 6817 RVA: 0x000BCB58 File Offset: 0x000BBF58
		public SqlConnection()
		{
			this._reconnectLock = new object();
			this._originalConnectionId = Guid.Empty;
			this.ObjectID = Interlocked.Increment(ref SqlConnection._objectTypeCount);
			base..ctor();
			GC.SuppressFinalize(this);
			this._innerConnection = DbConnectionClosedNeverOpened.SingletonInstance;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000BCBA4 File Offset: 0x000BBFA4
		private void CopyFrom(SqlConnection connection)
		{
			ADP.CheckArgumentNull(connection, "connection");
			this._userConnectionOptions = connection.UserConnectionOptions;
			this._poolGroup = connection.PoolGroup;
			if (DbConnectionClosedNeverOpened.SingletonInstance == connection._innerConnection)
			{
				this._innerConnection = DbConnectionClosedNeverOpened.SingletonInstance;
				return;
			}
			this._innerConnection = DbConnectionClosedPreviouslyOpened.SingletonInstance;
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000BCBF8 File Offset: 0x000BBFF8
		internal int CloseCount
		{
			get
			{
				return this._closeCount;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x000BCC0C File Offset: 0x000BC00C
		internal DbConnectionFactory ConnectionFactory
		{
			get
			{
				return SqlConnection._connectionFactory;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000BCC20 File Offset: 0x000BC020
		internal DbConnectionOptions ConnectionOptions
		{
			get
			{
				DbConnectionPoolGroup poolGroup = this.PoolGroup;
				if (poolGroup == null)
				{
					return null;
				}
				return poolGroup.ConnectionOptions;
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000BCC40 File Offset: 0x000BC040
		private string ConnectionString_Get()
		{
			Bid.Trace("<prov.DbConnectionHelper.ConnectionString_Get|API> %d#\n", this.ObjectID);
			bool shouldHidePassword = this.InnerConnection.ShouldHidePassword;
			DbConnectionOptions userConnectionOptions = this.UserConnectionOptions;
			if (userConnectionOptions == null)
			{
				return "";
			}
			return userConnectionOptions.UsersConnectionString(shouldHidePassword);
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000BCC80 File Offset: 0x000BC080
		private void ConnectionString_Set(string value)
		{
			DbConnectionPoolKey dbConnectionPoolKey = new DbConnectionPoolKey(value);
			this.ConnectionString_Set(dbConnectionPoolKey);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000BCC9C File Offset: 0x000BC09C
		private void ConnectionString_Set(DbConnectionPoolKey key)
		{
			DbConnectionOptions dbConnectionOptions = null;
			DbConnectionPoolGroup connectionPoolGroup = this.ConnectionFactory.GetConnectionPoolGroup(key, null, ref dbConnectionOptions);
			DbConnectionInternal innerConnection = this.InnerConnection;
			bool flag = innerConnection.AllowSetConnectionString;
			if (flag)
			{
				flag = this.SetInnerConnectionFrom(DbConnectionClosedBusy.SingletonInstance, innerConnection);
				if (flag)
				{
					this._userConnectionOptions = dbConnectionOptions;
					this._poolGroup = connectionPoolGroup;
					this._innerConnection = DbConnectionClosedNeverOpened.SingletonInstance;
				}
			}
			if (!flag)
			{
				throw ADP.OpenConnectionPropertySet("ConnectionString", innerConnection.State);
			}
			if (Bid.TraceOn)
			{
				string text = ((dbConnectionOptions != null) ? dbConnectionOptions.UsersConnectionStringForTrace() : "");
				Bid.Trace("<prov.DbConnectionHelper.ConnectionString_Set|API> %d#, '%ls'\n", this.ObjectID, text);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x000BCD34 File Offset: 0x000BC134
		internal DbConnectionInternal InnerConnection
		{
			get
			{
				return this._innerConnection;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000BCD48 File Offset: 0x000BC148
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x000BCD5C File Offset: 0x000BC15C
		internal DbConnectionPoolGroup PoolGroup
		{
			get
			{
				return this._poolGroup;
			}
			set
			{
				this._poolGroup = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x000BCD70 File Offset: 0x000BC170
		internal DbConnectionOptions UserConnectionOptions
		{
			get
			{
				return this._userConnectionOptions;
			}
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000BCD84 File Offset: 0x000BC184
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Abort(Exception e)
		{
			DbConnectionInternal innerConnection = this._innerConnection;
			if (ConnectionState.Open == innerConnection.State)
			{
				Interlocked.CompareExchange<DbConnectionInternal>(ref this._innerConnection, DbConnectionClosedPreviouslyOpened.SingletonInstance, innerConnection);
				innerConnection.DoomThisConnection();
			}
			if (e is OutOfMemoryException)
			{
				Bid.Trace("<prov.DbConnectionHelper.Abort|RES|INFO|CPOOL> %d#, Aborting operation due to asynchronous exception: %ls\n", this.ObjectID, "OutOfMemory");
				return;
			}
			Bid.Trace("<prov.DbConnectionHelper.Abort|RES|INFO|CPOOL> %d#, Aborting operation due to asynchronous exception: %ls\n", this.ObjectID, e.ToString());
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000BCDF0 File Offset: 0x000BC1F0
		internal void AddWeakReference(object value, int tag)
		{
			this.InnerConnection.AddWeakReference(value, tag);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000BCE0C File Offset: 0x000BC20C
		protected override DbCommand CreateDbCommand()
		{
			DbCommand dbCommand = null;
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<prov.DbConnectionHelper.CreateDbCommand|API> %d#\n", this.ObjectID);
			try
			{
				DbProviderFactory providerFactory = this.ConnectionFactory.ProviderFactory;
				dbCommand = providerFactory.CreateCommand();
				dbCommand.Connection = this;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return dbCommand;
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000BCE70 File Offset: 0x000BC270
		private static CodeAccessPermission CreateExecutePermission()
		{
			DBDataPermission dbdataPermission = (DBDataPermission)SqlConnectionFactory.SingletonInstance.ProviderFactory.CreatePermission(PermissionState.None);
			dbdataPermission.Add(string.Empty, string.Empty, KeyRestrictionBehavior.AllowOnly);
			return dbdataPermission;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000BCEA8 File Offset: 0x000BC2A8
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._userConnectionOptions = null;
				this._poolGroup = null;
				this.Close();
			}
			this.DisposeMe(disposing);
			base.Dispose(disposing);
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000BCEDC File Offset: 0x000BC2DC
		private void RepairInnerConnection()
		{
			this.WaitForPendingReconnection();
			if (this._connectRetryCount == 0)
			{
				return;
			}
			SqlInternalConnectionTds sqlInternalConnectionTds = this.InnerConnection as SqlInternalConnectionTds;
			if (sqlInternalConnectionTds != null)
			{
				sqlInternalConnectionTds.ValidateConnectionForExecute(null);
				sqlInternalConnectionTds.GetSessionAndReconnectIfNeeded(this, 0);
			}
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x000BCF18 File Offset: 0x000BC318
		private void EnlistDistributedTransactionHelper(ITransaction transaction)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(SqlConnection.ExecutePermission);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Demand();
			Bid.Trace("<prov.DbConnectionHelper.EnlistDistributedTransactionHelper|RES|TRAN> %d#, Connection enlisting in a transaction.\n", this.ObjectID);
			Transaction transaction2 = null;
			if (transaction != null)
			{
				transaction2 = TransactionInterop.GetTransactionFromDtcTransaction((IDtcTransaction)transaction);
			}
			this.RepairInnerConnection();
			this.InnerConnection.EnlistTransaction(transaction2);
			GC.KeepAlive(this);
		}

		/// <summary>Enlists in the specified transaction as a distributed transaction.</summary>
		/// <param name="transaction">A reference to an existing <see cref="T:System.Transactions.Transaction" /> in which to enlist.</param>
		// Token: 0x06001AB4 RID: 6836 RVA: 0x000BCF84 File Offset: 0x000BC384
		public override void EnlistTransaction(Transaction transaction)
		{
			SqlConnection.ExecutePermission.Demand();
			Bid.Trace("<prov.DbConnectionHelper.EnlistTransaction|RES|TRAN> %d#, Connection enlisting in a transaction.\n", this.ObjectID);
			DbConnectionInternal innerConnection = this.InnerConnection;
			Transaction enlistedTransaction = innerConnection.EnlistedTransaction;
			if (enlistedTransaction != null)
			{
				if (enlistedTransaction.Equals(transaction))
				{
					return;
				}
				if (enlistedTransaction.TransactionInformation.Status == global::System.Transactions.TransactionStatus.Active)
				{
					throw ADP.TransactionPresent();
				}
			}
			this.RepairInnerConnection();
			this.InnerConnection.EnlistTransaction(transaction);
			GC.KeepAlive(this);
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000BCFF8 File Offset: 0x000BC3F8
		private DbMetaDataFactory GetMetaDataFactory(DbConnectionInternal internalConnection)
		{
			return this.ConnectionFactory.GetMetaDataFactory(this._poolGroup, internalConnection);
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000BD018 File Offset: 0x000BC418
		internal DbMetaDataFactory GetMetaDataFactoryInternal(DbConnectionInternal internalConnection)
		{
			return this.GetMetaDataFactory(internalConnection);
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.SqlClient.SqlConnection" />. For more information about scheme, see SQL Server Schema Collections.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		// Token: 0x06001AB7 RID: 6839 RVA: 0x000BD02C File Offset: 0x000BC42C
		public override DataTable GetSchema()
		{
			return this.GetSchema(DbMetaDataCollectionNames.MetaDataCollections, null);
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.SqlClient.SqlConnection" /> using the specified string for the schema name.</summary>
		/// <param name="collectionName">Specifies the name of the schema to return.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="collectionName" /> is specified as null.</exception>
		// Token: 0x06001AB8 RID: 6840 RVA: 0x000BD048 File Offset: 0x000BC448
		public override DataTable GetSchema(string collectionName)
		{
			return this.GetSchema(collectionName, null);
		}

		/// <summary>Returns schema information for the data source of this <see cref="T:System.Data.SqlClient.SqlConnection" /> using the specified string for the schema name and the specified string array for the restriction values.</summary>
		/// <param name="collectionName">Specifies the name of the schema to return.</param>
		/// <param name="restrictionValues">A set of restriction values for the requested schema.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains schema information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="collectionName" /> is specified as null.</exception>
		// Token: 0x06001AB9 RID: 6841 RVA: 0x000BD060 File Offset: 0x000BC460
		public override DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			SqlConnection.ExecutePermission.Demand();
			return this.InnerConnection.GetSchema(this.ConnectionFactory, this.PoolGroup, this, collectionName, restrictionValues);
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000BD094 File Offset: 0x000BC494
		internal void NotifyWeakReference(int message)
		{
			this.InnerConnection.NotifyWeakReference(message);
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000BD0B0 File Offset: 0x000BC4B0
		internal void PermissionDemand()
		{
			DbConnectionPoolGroup poolGroup = this.PoolGroup;
			DbConnectionOptions dbConnectionOptions = ((poolGroup != null) ? poolGroup.ConnectionOptions : null);
			if (dbConnectionOptions == null || dbConnectionOptions.IsEmpty)
			{
				throw ADP.NoConnectionString();
			}
			DbConnectionOptions userConnectionOptions = this.UserConnectionOptions;
			userConnectionOptions.DemandPermission();
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000BD0F0 File Offset: 0x000BC4F0
		internal void RemoveWeakReference(object value)
		{
			this.InnerConnection.RemoveWeakReference(value);
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000BD10C File Offset: 0x000BC50C
		internal void SetInnerConnectionEvent(DbConnectionInternal to)
		{
			ConnectionState connectionState = this._innerConnection.State & ConnectionState.Open;
			ConnectionState connectionState2 = to.State & ConnectionState.Open;
			if (connectionState != connectionState2 && connectionState2 == ConnectionState.Closed)
			{
				this._closeCount++;
			}
			this._innerConnection = to;
			if (connectionState == ConnectionState.Closed && ConnectionState.Open == connectionState2)
			{
				this.OnStateChange(DbConnectionInternal.StateChangeOpen);
				return;
			}
			if (ConnectionState.Open == connectionState && connectionState2 == ConnectionState.Closed)
			{
				this.OnStateChange(DbConnectionInternal.StateChangeClosed);
				return;
			}
			if (connectionState != connectionState2)
			{
				this.OnStateChange(new StateChangeEventArgs(connectionState, connectionState2));
			}
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000BD184 File Offset: 0x000BC584
		internal bool SetInnerConnectionFrom(DbConnectionInternal to, DbConnectionInternal from)
		{
			return from == Interlocked.CompareExchange<DbConnectionInternal>(ref this._innerConnection, to, from);
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000BD1A4 File Offset: 0x000BC5A4
		internal void SetInnerConnectionTo(DbConnectionInternal to)
		{
			this._innerConnection = to;
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000BD1B8 File Offset: 0x000BC5B8
		[Conditional("DEBUG")]
		internal static void VerifyExecutePermission()
		{
			try
			{
				SqlConnection.ExecutePermission.Demand();
			}
			catch (SecurityException)
			{
				throw;
			}
		}

		// Token: 0x04000F43 RID: 3907
		private static readonly object EventInfoMessage = new object();

		// Token: 0x04000F44 RID: 3908
		internal static readonly SqlColumnEncryptionEnclaveProviderConfigurationManager sqlColumnEncryptionEnclaveProviderConfigurationManager;

		// Token: 0x04000F45 RID: 3909
		private static readonly Dictionary<string, SqlColumnEncryptionKeyStoreProvider> _SystemColumnEncryptionKeyStoreProviders = new Dictionary<string, SqlColumnEncryptionKeyStoreProvider>(1, StringComparer.OrdinalIgnoreCase)
		{
			{
				"MSSQL_CERTIFICATE_STORE",
				new SqlColumnEncryptionCertificateStoreProvider()
			},
			{
				"MSSQL_CNG_STORE",
				new SqlColumnEncryptionCngProvider()
			},
			{
				"MSSQL_CSP_PROVIDER",
				new SqlColumnEncryptionCspProvider()
			}
		};

		// Token: 0x04000F46 RID: 3910
		private static ReadOnlyDictionary<string, SqlColumnEncryptionKeyStoreProvider> _CustomColumnEncryptionKeyStoreProviders;

		// Token: 0x04000F47 RID: 3911
		private static readonly object _CustomColumnEncryptionKeyProvidersLock = new object();

		// Token: 0x04000F48 RID: 3912
		private static readonly ConcurrentDictionary<string, IList<string>> _ColumnEncryptionTrustedMasterKeyPaths = new ConcurrentDictionary<string, IList<string>>(4 * Environment.ProcessorCount, 1, StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000F49 RID: 3913
		private static bool _ColumnEncryptionQueryMetadataCacheEnabled = true;

		// Token: 0x04000F4A RID: 3914
		private static TimeSpan _ColumnEncryptionKeyCacheTtl = TimeSpan.FromHours(2.0);

		// Token: 0x04000F4B RID: 3915
		private SqlDebugContext _sdc;

		// Token: 0x04000F4C RID: 3916
		private bool _AsyncCommandInProgress;

		// Token: 0x04000F4D RID: 3917
		internal SqlStatistics _statistics;

		// Token: 0x04000F4E RID: 3918
		private bool _collectstats;

		// Token: 0x04000F4F RID: 3919
		private bool _fireInfoMessageEventOnUserErrors;

		// Token: 0x04000F50 RID: 3920
		private Tuple<TaskCompletionSource<DbConnectionInternal>, Task> _currentCompletion;

		// Token: 0x04000F51 RID: 3921
		private SqlCredential _credential;

		// Token: 0x04000F52 RID: 3922
		private string _connectionString;

		// Token: 0x04000F53 RID: 3923
		private int _connectRetryCount;

		// Token: 0x04000F54 RID: 3924
		private string _accessToken;

		// Token: 0x04000F55 RID: 3925
		private object _reconnectLock;

		// Token: 0x04000F56 RID: 3926
		internal Task _currentReconnectionTask;

		// Token: 0x04000F57 RID: 3927
		private Task _asyncWaitingForReconnection;

		// Token: 0x04000F58 RID: 3928
		private Guid _originalConnectionId;

		// Token: 0x04000F59 RID: 3929
		private CancellationTokenSource _reconnectionCancellationSource;

		// Token: 0x04000F5A RID: 3930
		internal SessionData _recoverySessionData;

		// Token: 0x04000F5B RID: 3931
		internal WindowsIdentity _lastIdentity;

		// Token: 0x04000F5C RID: 3932
		internal WindowsIdentity _impersonateIdentity;

		// Token: 0x04000F5D RID: 3933
		private int _reconnectCount;

		// Token: 0x04000F5E RID: 3934
		internal bool _applyTransientFaultHandling;

		// Token: 0x04000F5F RID: 3935
		private static readonly DbConnectionFactory _connectionFactory = SqlConnectionFactory.SingletonInstance;

		// Token: 0x04000F60 RID: 3936
		internal static readonly CodeAccessPermission ExecutePermission = SqlConnection.CreateExecutePermission();

		// Token: 0x04000F61 RID: 3937
		private DbConnectionOptions _userConnectionOptions;

		// Token: 0x04000F62 RID: 3938
		private DbConnectionPoolGroup _poolGroup;

		// Token: 0x04000F63 RID: 3939
		private DbConnectionInternal _innerConnection;

		// Token: 0x04000F64 RID: 3940
		private int _closeCount;

		// Token: 0x04000F65 RID: 3941
		private static int _objectTypeCount;

		// Token: 0x04000F66 RID: 3942
		internal readonly int ObjectID;

		// Token: 0x020003A1 RID: 929
		private class OpenAsyncRetry
		{
			// Token: 0x060034D0 RID: 13520 RVA: 0x00142758 File Offset: 0x00141B58
			public OpenAsyncRetry(SqlConnection parent, TaskCompletionSource<DbConnectionInternal> retry, TaskCompletionSource<object> result, CancellationTokenRegistration registration)
			{
				this._parent = parent;
				this._retry = retry;
				this._result = result;
				this._registration = registration;
			}

			// Token: 0x060034D1 RID: 13521 RVA: 0x00142788 File Offset: 0x00141B88
			internal void Retry(Task<DbConnectionInternal> retryTask)
			{
				Bid.Trace("<sc.SqlConnection.OpenAsyncRetry|Info> %d#\n", this._parent.ObjectID);
				this._registration.Dispose();
				try
				{
					SqlStatistics sqlStatistics = null;
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						sqlStatistics = SqlStatistics.StartTimer(this._parent.Statistics);
						if (retryTask.IsFaulted)
						{
							Exception innerException = retryTask.Exception.InnerException;
							this._parent.CloseInnerConnection();
							this._parent._currentCompletion = null;
							this._result.SetException(retryTask.Exception.InnerException);
						}
						else if (retryTask.IsCanceled)
						{
							this._parent.CloseInnerConnection();
							this._parent._currentCompletion = null;
							this._result.SetCanceled();
						}
						else
						{
							DbConnectionInternal innerConnection = this._parent.InnerConnection;
							bool flag2;
							lock (innerConnection)
							{
								flag2 = this._parent.TryOpen(this._retry);
							}
							if (flag2)
							{
								this._parent._currentCompletion = null;
								this._result.SetResult(null);
							}
							else
							{
								this._parent.CloseInnerConnection();
								this._parent._currentCompletion = null;
								this._result.SetException(ADP.ExceptionWithStackTrace(ADP.InternalError(ADP.InternalErrorCode.CompletedConnectReturnedPending)));
							}
						}
					}
					finally
					{
						SqlStatistics.StopTimer(sqlStatistics);
					}
				}
				catch (Exception ex)
				{
					this._parent.CloseInnerConnection();
					this._parent._currentCompletion = null;
					this._result.SetException(ex);
				}
			}

			// Token: 0x0400200D RID: 8205
			private SqlConnection _parent;

			// Token: 0x0400200E RID: 8206
			private TaskCompletionSource<DbConnectionInternal> _retry;

			// Token: 0x0400200F RID: 8207
			private TaskCompletionSource<object> _result;

			// Token: 0x04002010 RID: 8208
			private CancellationTokenRegistration _registration;
		}
	}
}
