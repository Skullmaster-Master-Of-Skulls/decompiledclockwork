using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.Common;
using System.Data.ProviderBase;
using System.IO;
using System.Reflection;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x020002D0 RID: 720
	internal sealed class SqlConnectionFactory : DbConnectionFactory
	{
		// Token: 0x060024E4 RID: 9444 RVA: 0x002994E8 File Offset: 0x002988E8
		private SqlConnectionFactory()
			: base(SqlPerformanceCounters.SingletonInstance)
		{
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x00299508 File Offset: 0x00298908
		public override DbProviderFactory ProviderFactory
		{
			get
			{
				return SqlClientFactory.Instance;
			}
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x00299528 File Offset: 0x00298928
		protected override DbConnectionInternal CreateConnection(DbConnectionOptions options, object poolGroupProviderInfo, DbConnectionPool pool, DbConnection owningConnection)
		{
			SqlConnectionString sqlConnectionString = (SqlConnectionString)options;
			SqlInternalConnection sqlInternalConnection;
			if (sqlConnectionString.ContextConnection)
			{
				sqlInternalConnection = this.GetContextConnection(sqlConnectionString, poolGroupProviderInfo, owningConnection);
			}
			else
			{
				bool flag = false;
				DbConnectionPoolIdentity dbConnectionPoolIdentity = null;
				if (sqlConnectionString.IntegratedSecurity)
				{
					if (pool != null)
					{
						dbConnectionPoolIdentity = pool.Identity;
					}
					else
					{
						dbConnectionPoolIdentity = DbConnectionPoolIdentity.GetCurrent();
					}
				}
				if (sqlConnectionString.UserInstance)
				{
					flag = true;
					string text;
					if (pool == null || (pool != null && pool.Count <= 0))
					{
						SqlInternalConnectionTds sqlInternalConnectionTds = null;
						try
						{
							sqlInternalConnectionTds = new SqlInternalConnectionTds(dbConnectionPoolIdentity, sqlConnectionString, null, "", null, false);
							text = sqlInternalConnectionTds.InstanceName;
							if (!text.StartsWith("\\\\.\\", StringComparison.Ordinal))
							{
								throw SQL.NonLocalSSEInstance();
							}
							if (pool != null)
							{
								SqlConnectionPoolProviderInfo sqlConnectionPoolProviderInfo = (SqlConnectionPoolProviderInfo)pool.ProviderInfo;
								sqlConnectionPoolProviderInfo.InstanceName = text;
							}
							goto IL_00C5;
						}
						finally
						{
							if (sqlInternalConnectionTds != null)
							{
								sqlInternalConnectionTds.Dispose();
							}
						}
					}
					SqlConnectionPoolProviderInfo sqlConnectionPoolProviderInfo2 = (SqlConnectionPoolProviderInfo)pool.ProviderInfo;
					text = sqlConnectionPoolProviderInfo2.InstanceName;
					IL_00C5:
					sqlConnectionString = new SqlConnectionString(sqlConnectionString, false, text);
					poolGroupProviderInfo = null;
				}
				sqlInternalConnection = new SqlInternalConnectionTds(dbConnectionPoolIdentity, sqlConnectionString, poolGroupProviderInfo, "", (SqlConnection)owningConnection, flag);
			}
			return sqlInternalConnection;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x00299648 File Offset: 0x00298A48
		protected override DbConnectionOptions CreateConnectionOptions(string connectionString, DbConnectionOptions previous)
		{
			return new SqlConnectionString(connectionString);
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x00299668 File Offset: 0x00298A68
		internal override DbConnectionPoolProviderInfo CreateConnectionPoolProviderInfo(DbConnectionOptions connectionOptions)
		{
			DbConnectionPoolProviderInfo dbConnectionPoolProviderInfo = null;
			if (((SqlConnectionString)connectionOptions).UserInstance)
			{
				dbConnectionPoolProviderInfo = new SqlConnectionPoolProviderInfo();
			}
			return dbConnectionPoolProviderInfo;
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x00299698 File Offset: 0x00298A98
		protected override DbConnectionPoolGroupOptions CreateConnectionPoolGroupOptions(DbConnectionOptions connectionOptions)
		{
			SqlConnectionString sqlConnectionString = (SqlConnectionString)connectionOptions;
			DbConnectionPoolGroupOptions dbConnectionPoolGroupOptions = null;
			if (!sqlConnectionString.ContextConnection && sqlConnectionString.Pooling)
			{
				int num = sqlConnectionString.ConnectTimeout;
				if (0 < num && num < 2147483)
				{
					num *= 1000;
				}
				else if (num >= 2147483)
				{
					num = int.MaxValue;
				}
				dbConnectionPoolGroupOptions = new DbConnectionPoolGroupOptions(sqlConnectionString.IntegratedSecurity, sqlConnectionString.MinPoolSize, sqlConnectionString.MaxPoolSize, num, sqlConnectionString.LoadBalanceTimeout, sqlConnectionString.Enlist, false);
			}
			return dbConnectionPoolGroupOptions;
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x00299718 File Offset: 0x00298B18
		protected override DbMetaDataFactory CreateMetaDataFactory(DbConnectionInternal internalConnection, out bool cacheMetaDataFactory)
		{
			cacheMetaDataFactory = false;
			if (internalConnection is SqlInternalConnectionSmi)
			{
				throw SQL.NotAvailableOnContextConnection();
			}
			NameValueCollection nameValueCollection = (NameValueCollection)PrivilegedConfigurationManager.GetSection("system.data.sqlclient");
			Stream stream = null;
			if (nameValueCollection != null)
			{
				string[] values = nameValueCollection.GetValues("MetaDataXml");
				if (values != null)
				{
					stream = ADP.GetXmlStreamFromValues(values, "MetaDataXml");
				}
			}
			if (stream == null)
			{
				stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("System.Data.SqlClient.SqlMetaData.xml");
				cacheMetaDataFactory = true;
			}
			return new SqlMetaDataFactory(stream, internalConnection.ServerVersion, internalConnection.ServerVersion);
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x00299798 File Offset: 0x00298B98
		internal override DbConnectionPoolGroupProviderInfo CreateConnectionPoolGroupProviderInfo(DbConnectionOptions connectionOptions)
		{
			return new SqlConnectionPoolGroupProviderInfo((SqlConnectionString)connectionOptions);
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x002997B8 File Offset: 0x00298BB8
		internal static SqlConnectionString FindSqlConnectionOptions(string connectionString)
		{
			SqlConnectionString sqlConnectionString = (SqlConnectionString)SqlConnectionFactory.SingletonInstance.FindConnectionOptions(connectionString);
			if (sqlConnectionString == null)
			{
				sqlConnectionString = new SqlConnectionString(connectionString);
			}
			if (sqlConnectionString.IsEmpty)
			{
				throw ADP.NoConnectionString();
			}
			return sqlConnectionString;
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x002997F8 File Offset: 0x00298BF8
		private SqlInternalConnectionSmi GetContextConnection(SqlConnectionString options, object providerInfo, DbConnection owningConnection)
		{
			SmiContext currentContext = SmiContextFactory.Instance.GetCurrentContext();
			SqlInternalConnectionSmi sqlInternalConnectionSmi = (SqlInternalConnectionSmi)currentContext.GetContextValue(0);
			if (sqlInternalConnectionSmi == null || sqlInternalConnectionSmi.IsConnectionDoomed)
			{
				if (sqlInternalConnectionSmi != null)
				{
					sqlInternalConnectionSmi.Dispose();
				}
				sqlInternalConnectionSmi = new SqlInternalConnectionSmi(options, currentContext);
				currentContext.SetContextValue(0, sqlInternalConnectionSmi);
			}
			sqlInternalConnectionSmi.Activate();
			return sqlInternalConnectionSmi;
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x00299848 File Offset: 0x00298C48
		internal override DbConnectionPoolGroup GetConnectionPoolGroup(DbConnection connection)
		{
			SqlConnection sqlConnection = connection as SqlConnection;
			if (sqlConnection != null)
			{
				return sqlConnection.PoolGroup;
			}
			return null;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x00299868 File Offset: 0x00298C68
		internal override DbConnectionInternal GetInnerConnection(DbConnection connection)
		{
			SqlConnection sqlConnection = connection as SqlConnection;
			if (sqlConnection != null)
			{
				return sqlConnection.InnerConnection;
			}
			return null;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x00299888 File Offset: 0x00298C88
		protected override int GetObjectId(DbConnection connection)
		{
			SqlConnection sqlConnection = connection as SqlConnection;
			if (sqlConnection != null)
			{
				return sqlConnection.ObjectID;
			}
			return 0;
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x002998A8 File Offset: 0x00298CA8
		internal override void PermissionDemand(DbConnection outerConnection)
		{
			SqlConnection sqlConnection = outerConnection as SqlConnection;
			if (sqlConnection != null)
			{
				sqlConnection.PermissionDemand();
			}
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x002998C8 File Offset: 0x00298CC8
		internal override void SetConnectionPoolGroup(DbConnection outerConnection, DbConnectionPoolGroup poolGroup)
		{
			SqlConnection sqlConnection = outerConnection as SqlConnection;
			if (sqlConnection != null)
			{
				sqlConnection.PoolGroup = poolGroup;
			}
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x002998E8 File Offset: 0x00298CE8
		internal override void SetInnerConnectionEvent(DbConnection owningObject, DbConnectionInternal to)
		{
			SqlConnection sqlConnection = owningObject as SqlConnection;
			if (sqlConnection != null)
			{
				sqlConnection.SetInnerConnectionEvent(to);
			}
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x00299908 File Offset: 0x00298D08
		internal override bool SetInnerConnectionFrom(DbConnection owningObject, DbConnectionInternal to, DbConnectionInternal from)
		{
			SqlConnection sqlConnection = owningObject as SqlConnection;
			return sqlConnection != null && sqlConnection.SetInnerConnectionFrom(to, from);
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x00299938 File Offset: 0x00298D38
		internal override void SetInnerConnectionTo(DbConnection owningObject, DbConnectionInternal to)
		{
			SqlConnection sqlConnection = owningObject as SqlConnection;
			if (sqlConnection != null)
			{
				sqlConnection.SetInnerConnectionTo(to);
			}
		}

		// Token: 0x04001790 RID: 6032
		private const string _metaDataXml = "MetaDataXml";

		// Token: 0x04001791 RID: 6033
		public static readonly SqlConnectionFactory SingletonInstance = new SqlConnectionFactory();
	}
}
