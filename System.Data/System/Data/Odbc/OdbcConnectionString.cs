using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x020001E0 RID: 480
	internal sealed class OdbcConnectionString : DbConnectionOptions
	{
		// Token: 0x06001ACF RID: 6863 RVA: 0x0025F4C8 File Offset: 0x0025E8C8
		internal OdbcConnectionString(string connectionString, bool validate)
			: base(connectionString, null, true)
		{
			if (!validate)
			{
				string text = null;
				int num = 0;
				this._expandedConnectionString = base.ExpandDataDirectories(ref text, ref num);
			}
			if ((validate || this._expandedConnectionString == null) && connectionString != null && 1024 < connectionString.Length)
			{
				throw ODBC.ConnectionStringTooLong();
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0025F518 File Offset: 0x0025E918
		protected internal override PermissionSet CreatePermissionSet()
		{
			PermissionSet permissionSet;
			if (base.ContainsKey("savefile"))
			{
				permissionSet = new NamedPermissionSet("FullTrust");
			}
			else
			{
				permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new OdbcPermission(this));
			}
			return permissionSet;
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0025F558 File Offset: 0x0025E958
		protected internal override string Expand()
		{
			if (this._expandedConnectionString != null)
			{
				return this._expandedConnectionString;
			}
			return base.Expand();
		}

		// Token: 0x04000FD7 RID: 4055
		private readonly string _expandedConnectionString;
	}
}
