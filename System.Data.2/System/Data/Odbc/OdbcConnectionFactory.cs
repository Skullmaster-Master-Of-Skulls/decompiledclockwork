using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.Common;
using System.Data.ProviderBase;
using System.IO;
using System.Reflection;

namespace System.Data.Odbc
{
	// Token: 0x02000291 RID: 657
	internal sealed class OdbcConnectionFactory : DbConnectionFactory
	{
		// Token: 0x060027F3 RID: 10227 RVA: 0x0010C3C8 File Offset: 0x0010B7C8
		private OdbcConnectionFactory()
		{
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x0010C3DC File Offset: 0x0010B7DC
		public override DbProviderFactory ProviderFactory
		{
			get
			{
				return OdbcFactory.Instance;
			}
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x0010C3F0 File Offset: 0x0010B7F0
		protected override DbConnectionInternal CreateConnection(DbConnectionOptions options, DbConnectionPoolKey poolKey, object poolGroupProviderInfo, DbConnectionPool pool, DbConnection owningObject)
		{
			return new OdbcConnectionOpen(owningObject as OdbcConnection, options as OdbcConnectionString);
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x0010C414 File Offset: 0x0010B814
		protected override DbConnectionOptions CreateConnectionOptions(string connectionString, DbConnectionOptions previous)
		{
			return new OdbcConnectionString(connectionString, previous != null);
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x0010C430 File Offset: 0x0010B830
		protected override DbConnectionPoolGroupOptions CreateConnectionPoolGroupOptions(DbConnectionOptions connectionOptions)
		{
			return null;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x0010C440 File Offset: 0x0010B840
		internal override DbConnectionPoolGroupProviderInfo CreateConnectionPoolGroupProviderInfo(DbConnectionOptions connectionOptions)
		{
			return new OdbcConnectionPoolGroupProviderInfo();
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x0010C454 File Offset: 0x0010B854
		protected override DbMetaDataFactory CreateMetaDataFactory(DbConnectionInternal internalConnection, out bool cacheMetaDataFactory)
		{
			cacheMetaDataFactory = false;
			OdbcConnection outerConnection = ((OdbcConnectionOpen)internalConnection).OuterConnection;
			NameValueCollection nameValueCollection = (NameValueCollection)PrivilegedConfigurationManager.GetSection("system.data.odbc");
			Stream stream = null;
			object obj = null;
			string infoStringUnhandled = outerConnection.GetInfoStringUnhandled(ODBC32.SQL_INFO.DRIVER_NAME);
			if (infoStringUnhandled != null)
			{
				obj = infoStringUnhandled;
			}
			if (nameValueCollection != null)
			{
				string[] array = null;
				string text = null;
				if (obj != null)
				{
					text = (string)obj + ":MetaDataXml";
					array = nameValueCollection.GetValues(text);
				}
				if (array == null)
				{
					text = "defaultMetaDataXml";
					array = nameValueCollection.GetValues(text);
				}
				if (array != null)
				{
					stream = ADP.GetXmlStreamFromValues(array, text);
				}
			}
			if (stream == null)
			{
				stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("System.Data.Odbc.OdbcMetaData.xml");
				cacheMetaDataFactory = true;
			}
			string infoStringUnhandled2 = outerConnection.GetInfoStringUnhandled(ODBC32.SQL_INFO.DBMS_VER);
			return new OdbcMetaDataFactory(stream, infoStringUnhandled2, infoStringUnhandled2, outerConnection);
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x0010C508 File Offset: 0x0010B908
		internal override DbConnectionPoolGroup GetConnectionPoolGroup(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.PoolGroup;
			}
			return null;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x0010C528 File Offset: 0x0010B928
		internal override DbConnectionInternal GetInnerConnection(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.InnerConnection;
			}
			return null;
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x0010C548 File Offset: 0x0010B948
		protected override int GetObjectId(DbConnection connection)
		{
			OdbcConnection odbcConnection = connection as OdbcConnection;
			if (odbcConnection != null)
			{
				return odbcConnection.ObjectID;
			}
			return 0;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x0010C568 File Offset: 0x0010B968
		internal override void PermissionDemand(DbConnection outerConnection)
		{
			OdbcConnection odbcConnection = outerConnection as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.PermissionDemand();
			}
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x0010C588 File Offset: 0x0010B988
		internal override void SetConnectionPoolGroup(DbConnection outerConnection, DbConnectionPoolGroup poolGroup)
		{
			OdbcConnection odbcConnection = outerConnection as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.PoolGroup = poolGroup;
			}
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x0010C5A8 File Offset: 0x0010B9A8
		internal override void SetInnerConnectionEvent(DbConnection owningObject, DbConnectionInternal to)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.SetInnerConnectionEvent(to);
			}
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x0010C5C8 File Offset: 0x0010B9C8
		internal override bool SetInnerConnectionFrom(DbConnection owningObject, DbConnectionInternal to, DbConnectionInternal from)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			return odbcConnection != null && odbcConnection.SetInnerConnectionFrom(to, from);
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x0010C5EC File Offset: 0x0010B9EC
		internal override void SetInnerConnectionTo(DbConnection owningObject, DbConnectionInternal to)
		{
			OdbcConnection odbcConnection = owningObject as OdbcConnection;
			if (odbcConnection != null)
			{
				odbcConnection.SetInnerConnectionTo(to);
			}
		}

		// Token: 0x04001A68 RID: 6760
		private const string _MetaData = ":MetaDataXml";

		// Token: 0x04001A69 RID: 6761
		private const string _defaultMetaDataXml = "defaultMetaDataXml";

		// Token: 0x04001A6A RID: 6762
		public static readonly OdbcConnectionFactory SingletonInstance = new OdbcConnectionFactory();
	}
}
