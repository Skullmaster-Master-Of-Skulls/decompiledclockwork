using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	/// <summary>Represents a set of methods for creating instances of the OLEDB provider's implementation of the data source classes.</summary>
	// Token: 0x02000251 RID: 593
	public sealed class OleDbFactory : DbProviderFactory
	{
		// Token: 0x060025AD RID: 9645 RVA: 0x00100C24 File Offset: 0x00100024
		private OleDbFactory()
		{
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbCommand" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbCommand" />.</returns>
		// Token: 0x060025AE RID: 9646 RVA: 0x00100C38 File Offset: 0x00100038
		public override DbCommand CreateCommand()
		{
			return new OleDbCommand();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbCommandBuilder" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbCommandBuilder" />.</returns>
		// Token: 0x060025AF RID: 9647 RVA: 0x00100C4C File Offset: 0x0010004C
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new OleDbCommandBuilder();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbConnection" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbConnection" />.</returns>
		// Token: 0x060025B0 RID: 9648 RVA: 0x00100C60 File Offset: 0x00100060
		public override DbConnection CreateConnection()
		{
			return new OleDbConnection();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbConnectionStringBuilder" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbConnectionStringBuilder" />.</returns>
		// Token: 0x060025B1 RID: 9649 RVA: 0x00100C74 File Offset: 0x00100074
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new OleDbConnectionStringBuilder();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbDataAdapter" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbDataAdapter" />.</returns>
		// Token: 0x060025B2 RID: 9650 RVA: 0x00100C88 File Offset: 0x00100088
		public override DbDataAdapter CreateDataAdapter()
		{
			return new OleDbDataAdapter();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Data.Common.DbParameter" /> instance.</summary>
		/// <returns>A new strongly-typed instance of <see cref="T:System.Data.Common.DbParameter" />.</returns>
		// Token: 0x060025B3 RID: 9651 RVA: 0x00100C9C File Offset: 0x0010009C
		public override DbParameter CreateParameter()
		{
			return new OleDbParameter();
		}

		/// <summary>Returns a strongly-typed <see cref="T:System.Security.CodeAccessPermission" /> instance.</summary>
		/// <param name="state">A member of the <see cref="T:System.Security.Permissions.PermissionState" /> enumeration.</param>
		/// <returns>A strongly-typed instance of <see cref="T:System.Security.CodeAccessPermission" />.</returns>
		// Token: 0x060025B4 RID: 9652 RVA: 0x00100CB0 File Offset: 0x001000B0
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new OleDbPermission(state);
		}

		/// <summary>Gets an instance of the <see cref="T:System.Data.OleDb.OleDbFactory" />. This can be used to retrieve strongly-typed data objects.</summary>
		// Token: 0x0400160A RID: 5642
		public static readonly OleDbFactory Instance = new OleDbFactory();
	}
}
