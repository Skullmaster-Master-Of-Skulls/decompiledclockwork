using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Data.SqlClient
{
	/// <summary>Represents AD authentication parameters passed by a driver to authentication providers.</summary>
	// Token: 0x020001D9 RID: 473
	public class SqlAuthenticationParameters
	{
		/// <summary>Gets the authentication method.</summary>
		/// <returns>The authentication method.</returns>
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000D3088 File Offset: 0x000D2488
		public SqlAuthenticationMethod AuthenticationMethod { get; }

		/// <summary>Gets the resource URI.</summary>
		/// <returns>The resource URI.</returns>
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000D309C File Offset: 0x000D249C
		public string Resource { get; }

		/// <summary>Gets the authority URI.</summary>
		/// <returns>The authority URI.</returns>
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000D30B0 File Offset: 0x000D24B0
		public string Authority { get; }

		/// <summary>Gets the user login name/ID.</summary>
		/// <returns>The user login name/ID.</returns>
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000D30C4 File Offset: 0x000D24C4
		public string UserId { get; }

		/// <summary>Gets the user password.</summary>
		/// <returns>The user password.</returns>
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000D30D8 File Offset: 0x000D24D8
		public string Password { get; }

		/// <summary>Gets the connection ID.</summary>
		/// <returns>The connection ID.</returns>
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000D30EC File Offset: 0x000D24EC
		public Guid ConnectionId { get; }

		/// <summary>Gets the server name.</summary>
		/// <returns>The server name.</returns>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x000D3100 File Offset: 0x000D2500
		public string ServerName { get; }

		/// <summary>Gets the database name.</summary>
		/// <returns>The database name.</returns>
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x000D3114 File Offset: 0x000D2514
		public string DatabaseName { get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlClient.SqlAuthenticationParameters" /> class using the specified authentication method, server name, database name, resource URI, authority URI, user login name/ID, user password and connection ID.</summary>
		/// <param name="authenticationMethod">One of the enumeration values that specifies the authentication method.</param>
		/// <param name="serverName">The server name.</param>
		/// <param name="databaseName">The database name.</param>
		/// <param name="resource">The resource URI.</param>
		/// <param name="authority">The authority URI.</param>
		/// <param name="userId">The user login name/ID.</param>
		/// <param name="password">The user password.</param>
		/// <param name="connectionId">The connection ID.</param>
		// Token: 0x06001E00 RID: 7680 RVA: 0x000D3128 File Offset: 0x000D2528
		protected SqlAuthenticationParameters(SqlAuthenticationMethod authenticationMethod, string serverName, string databaseName, string resource, string authority, string userId, string password, Guid connectionId)
		{
			this.AuthenticationMethod = authenticationMethod;
			this.ServerName = serverName;
			this.DatabaseName = databaseName;
			this.Resource = resource;
			this.Authority = authority;
			this.UserId = userId;
			this.Password = password;
			this.ConnectionId = connectionId;
		}

		// Token: 0x020003C9 RID: 969
		internal class Builder
		{
			// Token: 0x0600353A RID: 13626 RVA: 0x001443D8 File Offset: 0x001437D8
			public static implicit operator SqlAuthenticationParameters(SqlAuthenticationParameters.Builder builder)
			{
				return new SqlAuthenticationParameters(builder._authenticationMethod, builder._serverName, builder._databaseName, builder._resource, builder._authority, builder._userId, builder._password, builder._connectionId);
			}

			// Token: 0x0600353B RID: 13627 RVA: 0x0014441C File Offset: 0x0014381C
			public SqlAuthenticationParameters.Builder WithUserId(string userId)
			{
				this._userId = userId;
				return this;
			}

			// Token: 0x0600353C RID: 13628 RVA: 0x00144434 File Offset: 0x00143834
			public SqlAuthenticationParameters.Builder WithPassword(string password)
			{
				this._password = password;
				return this;
			}

			// Token: 0x0600353D RID: 13629 RVA: 0x0014444C File Offset: 0x0014384C
			public SqlAuthenticationParameters.Builder WithPassword(SecureString password)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = Marshal.SecureStringToGlobalAllocUnicode(password);
					this._password = Marshal.PtrToStringUni(intPtr);
				}
				finally
				{
					Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
				}
				return this;
			}

			// Token: 0x0600353E RID: 13630 RVA: 0x00144498 File Offset: 0x00143898
			public SqlAuthenticationParameters.Builder WithConnectionId(Guid connectionId)
			{
				this._connectionId = connectionId;
				return this;
			}

			// Token: 0x0600353F RID: 13631 RVA: 0x001444B0 File Offset: 0x001438B0
			internal Builder(SqlAuthenticationMethod authenticationMethod, string resource, string authority, string serverName, string databaseName)
			{
				this._authenticationMethod = authenticationMethod;
				this._serverName = serverName;
				this._databaseName = databaseName;
				this._resource = resource;
				this._authority = authority;
			}

			// Token: 0x040020DD RID: 8413
			private readonly SqlAuthenticationMethod _authenticationMethod;

			// Token: 0x040020DE RID: 8414
			private readonly string _serverName;

			// Token: 0x040020DF RID: 8415
			private readonly string _databaseName;

			// Token: 0x040020E0 RID: 8416
			private readonly string _resource;

			// Token: 0x040020E1 RID: 8417
			private readonly string _authority;

			// Token: 0x040020E2 RID: 8418
			private string _userId;

			// Token: 0x040020E3 RID: 8419
			private string _password;

			// Token: 0x040020E4 RID: 8420
			private Guid _connectionId = Guid.NewGuid();
		}
	}
}
