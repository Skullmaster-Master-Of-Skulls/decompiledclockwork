using System;
using System.Data.Common;
using System.Security;

namespace System.Data.SqlClient
{
	/// <summary>
	///   <see cref="T:System.Data.SqlClient.SqlCredential" /> provides a more secure way to specify the password for a login attempt using SQL Server Authentication.  
	/// <see cref="T:System.Data.SqlClient.SqlCredential" /> is comprised of a user id and a password that will be used for SQL Server Authentication. The password in a <see cref="T:System.Data.SqlClient.SqlCredential" /> object is of type <see cref="T:System.Security.SecureString" />.  
	/// <see cref="T:System.Data.SqlClient.SqlCredential" /> cannot be inherited.  
	/// Windows Authentication (<see langword="Integrated Security = true" />) remains the most secure way to log in to a SQL Server database.</summary>
	// Token: 0x0200019E RID: 414
	public sealed class SqlCredential
	{
		/// <summary>Creates an object of type <see cref="T:System.Data.SqlClient.SqlCredential" />.</summary>
		/// <param name="userId">The user id.</param>
		/// <param name="password">The password; a <see cref="T:System.Security.SecureString" /> value marked as read-only.  Passing a read/write <see cref="T:System.Security.SecureString" /> parameter will raise an <see cref="T:System.ArgumentException" />.</param>
		// Token: 0x0600183A RID: 6202 RVA: 0x000AC048 File Offset: 0x000AB448
		public SqlCredential(string userId, SecureString password)
		{
			if (userId == null)
			{
				throw ADP.ArgumentNull("userId");
			}
			if (userId.Length > 128)
			{
				throw ADP.InvalidArgumentLength("userId", 128);
			}
			if (password == null)
			{
				throw ADP.ArgumentNull("password");
			}
			if (password.Length > 128)
			{
				throw ADP.InvalidArgumentLength("password", 128);
			}
			if (!password.IsReadOnly())
			{
				throw ADP.MustBeReadOnly("password");
			}
			this._userId = userId;
			this._password = password;
		}

		/// <summary>Gets the user ID component of the <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</summary>
		/// <returns>The user ID component of the <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</returns>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x000AC0D4 File Offset: 0x000AB4D4
		public string UserId
		{
			get
			{
				return this._userId;
			}
		}

		/// <summary>Gets the password component of the <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</summary>
		/// <returns>The password component of the <see cref="T:System.Data.SqlClient.SqlCredential" /> object.</returns>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x000AC0E8 File Offset: 0x000AB4E8
		public SecureString Password
		{
			get
			{
				return this._password;
			}
		}

		// Token: 0x04000EA2 RID: 3746
		private string _userId;

		// Token: 0x04000EA3 RID: 3747
		private SecureString _password;
	}
}
