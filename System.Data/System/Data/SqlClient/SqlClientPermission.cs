using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x020002BE RID: 702
	[Serializable]
	public sealed class SqlClientPermission : DBDataPermission
	{
		// Token: 0x06002367 RID: 9063 RVA: 0x00290CB8 File Offset: 0x002900B8
		[Obsolete("SqlClientPermission() has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission()
			: this(PermissionState.None)
		{
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x00290CD8 File Offset: 0x002900D8
		public SqlClientPermission(PermissionState state)
			: base(state)
		{
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x00290CF8 File Offset: 0x002900F8
		[Obsolete("SqlClientPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission(PermissionState state, bool allowBlankPassword)
			: this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x00290D18 File Offset: 0x00290118
		private SqlClientPermission(SqlClientPermission permission)
			: base(permission)
		{
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x00290D38 File Offset: 0x00290138
		internal SqlClientPermission(SqlClientPermissionAttribute permissionAttribute)
			: base(permissionAttribute)
		{
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x00290D58 File Offset: 0x00290158
		internal SqlClientPermission(SqlConnectionString constr)
			: base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x00290D88 File Offset: 0x00290188
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString dbconnectionString = new DBConnectionString(connectionString, restrictions, behavior, SqlConnectionString.GetParseSynonyms(), false);
			base.AddPermissionEntry(dbconnectionString);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00290DB8 File Offset: 0x002901B8
		public override IPermission Copy()
		{
			return new SqlClientPermission(this);
		}
	}
}
