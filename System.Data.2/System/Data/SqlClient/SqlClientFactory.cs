using System;
using System.Data.Common;
using System.Data.Sql;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	/// <summary>Represents a set of methods for creating instances of the <see cref="N:System.Data.SqlClient" /> provider's implementation of the data source classes.</summary>
	// Token: 0x020001AE RID: 430
	public sealed class SqlClientFactory : DbProviderFactory, IServiceProvider
	{
		// Token: 0x06001928 RID: 6440 RVA: 0x000B1D38 File Offset: 0x000B1138
		private SqlClientFactory()
		{
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Data.Sql.SqlDataSourceEnumerator" /> can be created.</summary>
		/// <returns>
		///   <see langword="true" /> if a <see cref="T:System.Data.Sql.SqlDataSourceEnumerator" /> can be created; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x000B1D4C File Offset: 0x000B114C
		public override bool CanCreateDataSourceEnumerator
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbCommand" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbCommand" />.</returns>
		// Token: 0x0600192A RID: 6442 RVA: 0x000B1D5C File Offset: 0x000B115C
		public override DbCommand CreateCommand()
		{
			return new SqlCommand();
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbCommandBuilder" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbCommandBuilder" />.</returns>
		// Token: 0x0600192B RID: 6443 RVA: 0x000B1D70 File Offset: 0x000B1170
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new SqlCommandBuilder();
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbConnection" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbConnection" />.</returns>
		// Token: 0x0600192C RID: 6444 RVA: 0x000B1D84 File Offset: 0x000B1184
		public override DbConnection CreateConnection()
		{
			return new SqlConnection();
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbConnectionStringBuilder" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbConnectionStringBuilder" />.</returns>
		// Token: 0x0600192D RID: 6445 RVA: 0x000B1D98 File Offset: 0x000B1198
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new SqlConnectionStringBuilder();
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbDataAdapter" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
		// Token: 0x0600192E RID: 6446 RVA: 0x000B1DAC File Offset: 0x000B11AC
		public override DbDataAdapter CreateDataAdapter()
		{
			return new SqlDataAdapter();
		}

		/// <summary>Returns a strongly typed <see cref="T:System.Data.Common.DbParameter" /> instance.</summary>
		/// <returns>A new strongly typed instance of <see cref="T:System.Data.Common.DbParameter" />.</returns>
		// Token: 0x0600192F RID: 6447 RVA: 0x000B1DC0 File Offset: 0x000B11C0
		public override DbParameter CreateParameter()
		{
			return new SqlParameter();
		}

		/// <summary>Returns a new <see cref="T:System.Security.CodeAccessPermission" />.</summary>
		/// <param name="state">A member of the <see cref="T:System.Security.Permissions.PermissionState" /> enumeration.</param>
		/// <returns>A strongly typed instance of <see cref="T:System.Security.CodeAccessPermission" />.</returns>
		// Token: 0x06001930 RID: 6448 RVA: 0x000B1DD4 File Offset: 0x000B11D4
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new SqlClientPermission(state);
		}

		/// <summary>Returns a new <see cref="T:System.Data.Sql.SqlDataSourceEnumerator" />.</summary>
		/// <returns>A new data source enumerator.</returns>
		// Token: 0x06001931 RID: 6449 RVA: 0x000B1DE8 File Offset: 0x000B11E8
		public override DbDataSourceEnumerator CreateDataSourceEnumerator()
		{
			return SqlDataSourceEnumerator.Instance;
		}

		/// <summary>For a description of this member, see <see cref="M:System.IServiceProvider.GetService(System.Type)" />.</summary>
		/// <param name="serviceType">An object that specifies the type of service object to get.</param>
		/// <returns>A service object.</returns>
		// Token: 0x06001932 RID: 6450 RVA: 0x000B1DFC File Offset: 0x000B11FC
		object IServiceProvider.GetService(Type serviceType)
		{
			object obj = null;
			if (serviceType == GreenMethods.SystemDataCommonDbProviderServices_Type)
			{
				obj = GreenMethods.SystemDataSqlClientSqlProviderServices_Instance();
			}
			return obj;
		}

		/// <summary>Gets an instance of the <see cref="T:System.Data.SqlClient.SqlClientFactory" />. This can be used to retrieve strongly typed data objects.</summary>
		// Token: 0x04000EFC RID: 3836
		public static readonly SqlClientFactory Instance = new SqlClientFactory();
	}
}
