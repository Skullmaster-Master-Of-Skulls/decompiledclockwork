using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x02000229 RID: 553
	public sealed class OleDbFactory : DbProviderFactory
	{
		// Token: 0x06001F97 RID: 8087 RVA: 0x0027B838 File Offset: 0x0027AC38
		private OleDbFactory()
		{
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x0027B858 File Offset: 0x0027AC58
		public override DbCommand CreateCommand()
		{
			return new OleDbCommand();
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0027B878 File Offset: 0x0027AC78
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new OleDbCommandBuilder();
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x0027B898 File Offset: 0x0027AC98
		public override DbConnection CreateConnection()
		{
			return new OleDbConnection();
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x0027B8B8 File Offset: 0x0027ACB8
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new OleDbConnectionStringBuilder();
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x0027B8D8 File Offset: 0x0027ACD8
		public override DbDataAdapter CreateDataAdapter()
		{
			return new OleDbDataAdapter();
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x0027B8F8 File Offset: 0x0027ACF8
		public override DbParameter CreateParameter()
		{
			return new OleDbParameter();
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x0027B918 File Offset: 0x0027AD18
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new OleDbPermission(state);
		}

		// Token: 0x040012F7 RID: 4855
		public static readonly OleDbFactory Instance = new OleDbFactory();
	}
}
