using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	/// <summary>Enables the .NET Framework Data Provider for ODBC to help make sure that a user has a security level sufficient to access an ODBC data source. This class cannot be inherited.</summary>
	// Token: 0x020002A8 RID: 680
	[Serializable]
	public sealed class OdbcPermission : DBDataPermission
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class.</summary>
		// Token: 0x0600299B RID: 10651 RVA: 0x0011492C File Offset: 0x00113D2C
		[Obsolete("OdbcPermission() has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission()
			: this(PermissionState.None)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class with one of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</summary>
		/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values.</param>
		// Token: 0x0600299C RID: 10652 RVA: 0x00114940 File Offset: 0x00113D40
		public OdbcPermission(PermissionState state)
			: base(state)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Odbc.OdbcPermission" /> class.</summary>
		/// <param name="state">One of the <see langword="System.Security.Permissions.PermissionState" /> values.</param>
		/// <param name="allowBlankPassword">Indicates whether a blank password is allowed.</param>
		// Token: 0x0600299D RID: 10653 RVA: 0x00114954 File Offset: 0x00113D54
		[Obsolete("OdbcPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission(PermissionState state, bool allowBlankPassword)
			: this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x00114970 File Offset: 0x00113D70
		private OdbcPermission(OdbcPermission permission)
			: base(permission)
		{
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x00114984 File Offset: 0x00113D84
		internal OdbcPermission(OdbcPermissionAttribute permissionAttribute)
			: base(permissionAttribute)
		{
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x00114998 File Offset: 0x00113D98
		internal OdbcPermission(OdbcConnectionString constr)
			: base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		/// <summary>Adds access for the specified connection string to the existing state of the permission.</summary>
		/// <param name="connectionString">A permitted connection string.</param>
		/// <param name="restrictions">String that identifies connection string parameters that are allowed or disallowed.</param>
		/// <param name="behavior">One of the <see cref="T:System.Data.KeyRestrictionBehavior" /> values.</param>
		// Token: 0x060029A1 RID: 10657 RVA: 0x001149C8 File Offset: 0x00113DC8
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString dbconnectionString = new DBConnectionString(connectionString, restrictions, behavior, null, true);
			base.AddPermissionEntry(dbconnectionString);
		}

		/// <summary>Returns the <see cref="T:System.Data.Odbc.OdbcPermission" /> as an <see cref="T:System.Security.IPermission" />.</summary>
		/// <returns>A copy of the current permission object.</returns>
		// Token: 0x060029A2 RID: 10658 RVA: 0x001149E8 File Offset: 0x00113DE8
		public override IPermission Copy()
		{
			return new OdbcPermission(this);
		}
	}
}
