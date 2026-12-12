using System;
using System.Data.Common;
using System.Data.Sql;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x020002BC RID: 700
	public sealed class SqlClientFactory : DbProviderFactory, IServiceProvider
	{
		// Token: 0x0600235A RID: 9050 RVA: 0x00290AB8 File Offset: 0x0028FEB8
		private SqlClientFactory()
		{
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x00290AD8 File Offset: 0x0028FED8
		public override bool CanCreateDataSourceEnumerator
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x00290AE8 File Offset: 0x0028FEE8
		public override DbCommand CreateCommand()
		{
			return new SqlCommand();
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00290B08 File Offset: 0x0028FF08
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new SqlCommandBuilder();
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00290B28 File Offset: 0x0028FF28
		public override DbConnection CreateConnection()
		{
			return new SqlConnection();
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x00290B48 File Offset: 0x0028FF48
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new SqlConnectionStringBuilder();
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00290B68 File Offset: 0x0028FF68
		public override DbDataAdapter CreateDataAdapter()
		{
			return new SqlDataAdapter();
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00290B88 File Offset: 0x0028FF88
		public override DbParameter CreateParameter()
		{
			return new SqlParameter();
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00290BA8 File Offset: 0x0028FFA8
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new SqlClientPermission(state);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00290BC8 File Offset: 0x0028FFC8
		public override DbDataSourceEnumerator CreateDataSourceEnumerator()
		{
			return SqlDataSourceEnumerator.Instance;
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00290BE8 File Offset: 0x0028FFE8
		object IServiceProvider.GetService(Type serviceType)
		{
			object obj = null;
			if (serviceType == GreenMethods.SystemDataCommonDbProviderServices_Type)
			{
				obj = GreenMethods.SystemDataSqlClientSqlProviderServices_Instance();
			}
			return obj;
		}

		// Token: 0x0400170D RID: 5901
		public static readonly SqlClientFactory Instance = new SqlClientFactory();
	}
}
