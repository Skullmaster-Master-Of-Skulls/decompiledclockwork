using System;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Web.DataAccess;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Manages storage of role membership information for an ASP.NET application in a SQL Server database.</summary>
	// Token: 0x020005F7 RID: 1527
	public class SqlRoleProvider : RoleProvider
	{
		// Token: 0x170016BA RID: 5818
		// (get) Token: 0x06004D3A RID: 19770 RVA: 0x0010B286 File Offset: 0x00109486
		private int CommandTimeout
		{
			get
			{
				return this._CommandTimeout;
			}
		}

		/// <summary>Initializes the SQL Server role provider with the property values specified in the ASP.NET application's configuration file. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Security.SqlRoleProvider" /> instance to initialize. </param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the names and values of configuration options for the role provider. </param>
		/// <exception cref="T:System.Web.HttpException">The ASP.NET application is not running at <see cref="F:System.Web.AspNetHostingPermissionLevel.Medium" />  trust or higher. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="connectionStringName" /> attribute is empty or does not exist in the application configuration file for this <see cref="T:System.Web.Security.SqlRoleProvider" /> instance.-or-The <see langword="applicationName" /> attribute exceeds 256 characters.-or-The application configuration file for this <see cref="T:System.Web.Security.SqlRoleProvider" /> instance contains an unrecognized attribute. </exception>
		// Token: 0x06004D3B RID: 19771 RVA: 0x0010B290 File Offset: 0x00109490
		public override void Initialize(string name, NameValueCollection config)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (string.IsNullOrEmpty(name))
			{
				name = "SqlRoleProvider";
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("RoleSqlProvider_description"));
			}
			base.Initialize(name, config);
			this._SchemaVersionCheck = 0;
			this._CommandTimeout = SecUtility.GetIntValue(config, "commandTimeout", 30, true, 0);
			this._sqlConnectionString = SecUtility.GetConnectionString(config);
			this._AppName = config["applicationName"];
			if (string.IsNullOrEmpty(this._AppName))
			{
				this._AppName = SecUtility.GetDefaultAppName();
			}
			if (this._AppName.Length > 256)
			{
				throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
			}
			config.Remove("connectionString");
			config.Remove("connectionStringName");
			config.Remove("applicationName");
			config.Remove("commandTimeout");
			if (config.Count > 0)
			{
				string key = config.GetKey(0);
				if (!string.IsNullOrEmpty(key))
				{
					throw new ProviderException(SR.GetString("Provider_unrecognized_attribute", new object[] { key }));
				}
			}
		}

		// Token: 0x06004D3C RID: 19772 RVA: 0x0010B3D8 File Offset: 0x001095D8
		private void CheckSchemaVersion(SqlConnection connection)
		{
			string[] array = new string[] { "Role Manager" };
			string text = "1";
			SecUtility.CheckSchemaVersion(this, connection, array, text, ref this._SchemaVersionCheck);
		}

		/// <summary>Gets a value indicating whether the specified user is in the specified role.</summary>
		/// <param name="username">The user name to search for. </param>
		/// <param name="roleName">The role to search in. </param>
		/// <returns>
		///     <see langword="true" /> if the specified user name is in the specified role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="username" /> is contains a comma.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.-or-
		///         <paramref name="username" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D3D RID: 19773 RVA: 0x0010B40C File Offset: 0x0010960C
		public override bool IsUserInRole(string username, string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			SecUtility.CheckParameter(ref username, true, false, true, 256, "username");
			if (username.Length < 1)
			{
				return false;
			}
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_IsUserInRole", sqlConnectionHolder.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					sqlCommand.ExecuteNonQuery();
					switch (this.GetReturnValue(sqlCommand))
					{
					case 0:
						flag = false;
						break;
					case 1:
						flag = true;
						break;
					case 2:
						flag = false;
						break;
					case 3:
						flag = false;
						break;
					default:
						throw new ProviderException(SR.GetString("Provider_unknown_failure"));
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		/// <summary>Gets a list of the roles that a user is in.</summary>
		/// <param name="username">The user to return a list of roles for. </param>
		/// <returns>A string array containing the names of all the roles that the specified user is in.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> contains a comma.-or-
		///         <paramref name="username" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D3E RID: 19774 RVA: 0x0010B590 File Offset: 0x00109790
		public override string[] GetRolesForUser(string username)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 256, "username");
			if (username.Length < 1)
			{
				return new string[0];
			}
			string[] array2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_GetRolesForUser", sqlConnectionHolder.Connection);
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					SqlDataReader sqlDataReader = null;
					StringCollection stringCollection = new StringCollection();
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							stringCollection.Add(sqlDataReader.GetString(0));
						}
					}
					catch
					{
						throw;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
					}
					if (stringCollection.Count > 0)
					{
						string[] array = new string[stringCollection.Count];
						stringCollection.CopyTo(array, 0);
						array2 = array;
					}
					else
					{
						int returnValue = this.GetReturnValue(sqlCommand);
						if (returnValue != 0)
						{
							if (returnValue != 1)
							{
								throw new ProviderException(SR.GetString("Provider_unknown_failure"));
							}
							array2 = new string[0];
						}
						else
						{
							array2 = new string[0];
						}
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return array2;
		}

		/// <summary>Adds a new role to the role database.</summary>
		/// <param name="roleName">The name of the role to create. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> already exists in the database.-or- An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D3F RID: 19775 RVA: 0x0010B76C File Offset: 0x0010996C
		public override void CreateRole(string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Roles_CreateRole", sqlConnectionHolder.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					sqlCommand.ExecuteNonQuery();
					int returnValue = this.GetReturnValue(sqlCommand);
					if (returnValue != 0)
					{
						if (returnValue != 1)
						{
							throw new ProviderException(SR.GetString("Provider_unknown_failure"));
						}
						throw new ProviderException(SR.GetString("Provider_role_already_exists", new object[] { roleName }));
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Removes a role from the role database.</summary>
		/// <param name="roleName">The name of the role to delete.</param>
		/// <param name="throwOnPopulatedRole">If <see langword="true" />, throws an exception if <paramref name="roleName" /> has one or more members.</param>
		/// <returns>
		///     <see langword="true" /> if the role was successfully deleted; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> has one or more members and <paramref name="throwOnPopulatedRole" /> is <see langword="true" />.-or- An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D40 RID: 19776 RVA: 0x0010B894 File Offset: 0x00109A94
		public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Roles_DeleteRole", sqlConnectionHolder.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@DeleteOnlyIfRoleIsEmpty", SqlDbType.Bit, throwOnPopulatedRole ? 1 : 0));
					sqlCommand.ExecuteNonQuery();
					int returnValue = this.GetReturnValue(sqlCommand);
					if (returnValue == 2)
					{
						throw new ProviderException(SR.GetString("Role_is_not_empty"));
					}
					flag = returnValue == 0;
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		/// <summary>Gets a value indicating whether the specified role name already exists in the role database.</summary>
		/// <param name="roleName">The name of the role to search for in the database. </param>
		/// <returns>
		///     <see langword="true" /> if the role name already exists in the database; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D41 RID: 19777 RVA: 0x0010B9CC File Offset: 0x00109BCC
		public override bool RoleExists(string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Roles_RoleExists", sqlConnectionHolder.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					sqlCommand.ExecuteNonQuery();
					int returnValue = this.GetReturnValue(sqlCommand);
					if (returnValue != 0)
					{
						if (returnValue != 1)
						{
							throw new ProviderException(SR.GetString("Provider_unknown_failure"));
						}
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		/// <summary>Adds the specified user names to each of the specified roles.</summary>
		/// <param name="usernames">A string array of user names to be added to the specified roles.</param>
		/// <param name="roleNames">A string array of role names to add the specified user names to.</param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles in <paramref name="roleNames" /> is <see langword="null" />.-or-One of the users in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles in <paramref name="roleNames" /> is an empty string or contains a comma.-or-One of the users in <paramref name="usernames" /> is an empty string or contains a comma.-or-One of the roles in <paramref name="roleNames" /> is longer than 256 characters.-or-One of the users in <paramref name="usernames" /> is longer than 256 characters.-or-
		///         <paramref name="roleNames" /> contains a duplicate element.-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">One or more of the specified role names was not found.-or- One or more of the specified user names was not found.-or- One or more of the specified user names is already associated with one or more of the specified role names.-or- An unknown error occurred while communicating with the database.</exception>
		// Token: 0x06004D42 RID: 19778 RVA: 0x0010BAE4 File Offset: 0x00109CE4
		public override void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 256, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 256, "usernames");
			bool flag = false;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					int i = usernames.Length;
					while (i > 0)
					{
						string text = usernames[usernames.Length - i];
						i--;
						int num = usernames.Length - i;
						while (num < usernames.Length && text.Length + usernames[num].Length + 1 < 4000)
						{
							text = text + "," + usernames[num];
							i--;
							num++;
						}
						int j = roleNames.Length;
						while (j > 0)
						{
							string text2 = roleNames[roleNames.Length - j];
							j--;
							num = roleNames.Length - j;
							while (num < roleNames.Length && text2.Length + roleNames[num].Length + 1 < 4000)
							{
								text2 = text2 + "," + roleNames[num];
								j--;
								num++;
							}
							if (!flag && (i > 0 || j > 0))
							{
								new SqlCommand("BEGIN TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
								flag = true;
							}
							this.AddUsersToRolesCore(sqlConnectionHolder.Connection, text, text2);
						}
					}
					if (flag)
					{
						new SqlCommand("COMMIT TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
						flag = false;
					}
				}
				catch
				{
					if (flag)
					{
						try
						{
							new SqlCommand("ROLLBACK TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
						}
						catch
						{
						}
						flag = false;
					}
					throw;
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06004D43 RID: 19779 RVA: 0x0010BCE4 File Offset: 0x00109EE4
		private void AddUsersToRolesCore(SqlConnection conn, string usernames, string roleNames)
		{
			SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_AddUsersToRoles", conn);
			SqlDataReader sqlDataReader = null;
			SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
			string text = string.Empty;
			string text2 = string.Empty;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = this.CommandTimeout;
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add(sqlParameter);
			sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
			sqlCommand.Parameters.Add(this.CreateInputParam("@RoleNames", SqlDbType.NVarChar, roleNames));
			sqlCommand.Parameters.Add(this.CreateInputParam("@UserNames", SqlDbType.NVarChar, usernames));
			sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
			try
			{
				sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);
				if (sqlDataReader.Read())
				{
					if (sqlDataReader.FieldCount > 0)
					{
						text = sqlDataReader.GetString(0);
					}
					if (sqlDataReader.FieldCount > 1)
					{
						text2 = sqlDataReader.GetString(1);
					}
				}
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
			}
			switch (this.GetReturnValue(sqlCommand))
			{
			case 0:
				return;
			case 1:
				throw new ProviderException(SR.GetString("Provider_this_user_not_found", new object[] { text }));
			case 2:
				throw new ProviderException(SR.GetString("Provider_role_not_found", new object[] { text }));
			case 3:
				throw new ProviderException(SR.GetString("Provider_this_user_already_in_role", new object[] { text, text2 }));
			default:
				throw new ProviderException(SR.GetString("Provider_unknown_failure"));
			}
		}

		/// <summary>Removes the specified user names from the specified roles.</summary>
		/// <param name="usernames">A string array of user names to be removed from the specified roles. </param>
		/// <param name="roleNames">A string array of role names to remove the specified user names from. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles in <paramref name="roleNames" /> is <see langword="null" />.-or-One of the users in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles in <paramref name="roleNames" /> is an empty string or contains a comma.-or-One of the users in <paramref name="usernames" /> is an empty string or contains a comma.-or-One of the roles in <paramref name="roleNames" /> is longer than 256 characters.-or-One of the users in <paramref name="usernames" /> is longer than 256 characters.-or-
		///         <paramref name="roleNames" /> contains a duplicate element.-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">One or more of the specified user names was not found.-or- One or more of the specified role names was not found.-or- One or more of the specified user names is not associated with one or more of the specified role names.-or- An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D44 RID: 19780 RVA: 0x0010BE88 File Offset: 0x0010A088
		public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
		{
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 256, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 256, "usernames");
			bool flag = false;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					int i = usernames.Length;
					while (i > 0)
					{
						string text = usernames[usernames.Length - i];
						i--;
						int num = usernames.Length - i;
						while (num < usernames.Length && text.Length + usernames[num].Length + 1 < 4000)
						{
							text = text + "," + usernames[num];
							i--;
							num++;
						}
						int j = roleNames.Length;
						while (j > 0)
						{
							string text2 = roleNames[roleNames.Length - j];
							j--;
							num = roleNames.Length - j;
							while (num < roleNames.Length && text2.Length + roleNames[num].Length + 1 < 4000)
							{
								text2 = text2 + "," + roleNames[num];
								j--;
								num++;
							}
							if (!flag && (i > 0 || j > 0))
							{
								new SqlCommand("BEGIN TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
								flag = true;
							}
							this.RemoveUsersFromRolesCore(sqlConnectionHolder.Connection, text, text2);
						}
					}
					if (flag)
					{
						new SqlCommand("COMMIT TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
						flag = false;
					}
				}
				catch
				{
					if (flag)
					{
						new SqlCommand("ROLLBACK TRANSACTION", sqlConnectionHolder.Connection).ExecuteNonQuery();
						flag = false;
					}
					throw;
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06004D45 RID: 19781 RVA: 0x0010C06C File Offset: 0x0010A26C
		private void RemoveUsersFromRolesCore(SqlConnection conn, string usernames, string roleNames)
		{
			SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_RemoveUsersFromRoles", conn);
			SqlDataReader sqlDataReader = null;
			SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
			string text = string.Empty;
			string text2 = string.Empty;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = this.CommandTimeout;
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add(sqlParameter);
			sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
			sqlCommand.Parameters.Add(this.CreateInputParam("@UserNames", SqlDbType.NVarChar, usernames));
			sqlCommand.Parameters.Add(this.CreateInputParam("@RoleNames", SqlDbType.NVarChar, roleNames));
			try
			{
				sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);
				if (sqlDataReader.Read())
				{
					if (sqlDataReader.FieldCount > 0)
					{
						text = sqlDataReader.GetString(0);
					}
					if (sqlDataReader.FieldCount > 1)
					{
						text2 = sqlDataReader.GetString(1);
					}
				}
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
			}
			switch (this.GetReturnValue(sqlCommand))
			{
			case 0:
				return;
			case 1:
				throw new ProviderException(SR.GetString("Provider_this_user_not_found", new object[] { text }));
			case 2:
				throw new ProviderException(SR.GetString("Provider_role_not_found", new object[] { text2 }));
			case 3:
				throw new ProviderException(SR.GetString("Provider_this_user_already_not_in_role", new object[] { text, text2 }));
			default:
				throw new ProviderException(SR.GetString("Provider_unknown_failure"));
			}
		}

		/// <summary>Gets a list of users in the specified role.</summary>
		/// <param name="roleName">The name of the role to get the list of users for. </param>
		/// <returns>A string array containing the names of all the users who are members of the specified role.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="rolename" /> was not found in the database.-or- An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D46 RID: 19782 RVA: 0x0010C1F0 File Offset: 0x0010A3F0
		public override string[] GetUsersInRole(string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			string[] array;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_GetUsersInRoles", sqlConnectionHolder.Connection);
					SqlDataReader sqlDataReader = null;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					StringCollection stringCollection = new StringCollection();
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							stringCollection.Add(sqlDataReader.GetString(0));
						}
					}
					catch
					{
						throw;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
					}
					if (stringCollection.Count < 1)
					{
						int returnValue = this.GetReturnValue(sqlCommand);
						if (returnValue != 0)
						{
							if (returnValue != 1)
							{
								throw new ProviderException(SR.GetString("Provider_unknown_failure"));
							}
							throw new ProviderException(SR.GetString("Provider_role_not_found", new object[] { roleName }));
						}
						else
						{
							array = new string[0];
						}
					}
					else
					{
						string[] array2 = new string[stringCollection.Count];
						stringCollection.CopyTo(array2, 0);
						array = array2;
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return array;
		}

		/// <summary>Gets a list of all the roles for the application.</summary>
		/// <returns>A string array containing the names of all the roles stored in the database for a particular application.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unknown error occurred while communicating with the database.</exception>
		// Token: 0x06004D47 RID: 19783 RVA: 0x0010C3CC File Offset: 0x0010A5CC
		public override string[] GetAllRoles()
		{
			string[] array2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Roles_GetAllRoles", sqlConnectionHolder.Connection);
					StringCollection stringCollection = new StringCollection();
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					SqlDataReader sqlDataReader = null;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							stringCollection.Add(sqlDataReader.GetString(0));
						}
					}
					catch
					{
						throw;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
					}
					string[] array = new string[stringCollection.Count];
					stringCollection.CopyTo(array, 0);
					array2 = array;
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return array2;
		}

		/// <summary>Gets an array of user names in a role where the user name contains the specified user name to match.</summary>
		/// <param name="roleName">The role to search in.</param>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <returns>A string array containing the names of all the users where the user name matches <paramref name="usernameToMatch" /> and the user is a member of the specified role.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic).-or-
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma.-or-
		///         <paramref name="usernameToMatch" /> is an empty string.-or-
		///         <paramref name="roleName" /> is longer than 256 characters.-or-
		///         <paramref name="usernameToMatch" /> is longer than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> was not found in the database.-or- An unknown error occurred while communicating with the database. </exception>
		// Token: 0x06004D48 RID: 19784 RVA: 0x0010C4F8 File Offset: 0x0010A6F8
		public override string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 256, "roleName");
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 256, "usernameToMatch");
			string[] array;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_UsersInRoles_FindUsersInRole", sqlConnectionHolder.Connection);
					SqlDataReader sqlDataReader = null;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					StringCollection stringCollection = new StringCollection();
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@RoleName", SqlDbType.NVarChar, roleName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserNameToMatch", SqlDbType.NVarChar, usernameToMatch));
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							stringCollection.Add(sqlDataReader.GetString(0));
						}
					}
					catch
					{
						throw;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
					}
					if (stringCollection.Count < 1)
					{
						int returnValue = this.GetReturnValue(sqlCommand);
						if (returnValue != 0)
						{
							if (returnValue != 1)
							{
								throw new ProviderException(SR.GetString("Provider_unknown_failure"));
							}
							throw new ProviderException(SR.GetString("Provider_role_not_found", new object[] { roleName }));
						}
						else
						{
							array = new string[0];
						}
					}
					else
					{
						string[] array2 = new string[stringCollection.Count];
						stringCollection.CopyTo(array2, 0);
						array = array2;
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
				}
			}
			catch
			{
				throw;
			}
			return array;
		}

		/// <summary>Gets or sets the name of the application for which to store and retrieve role information.</summary>
		/// <returns>The name of the application for which to store and retrieve role information. The default is the <see cref="P:System.Web.HttpRequest.ApplicationPath" /> property value for the current <see cref="P:System.Web.HttpContext.Request" />.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to set the <see cref="P:System.Web.Security.SqlRoleProvider.ApplicationName" /> property by a caller that does not have <see cref="F:System.Web.AspNetHostingPermissionLevel.High" /> ASP.NET hosting permission.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An attempt was made to set the <see cref="P:System.Web.Security.SqlRoleProvider.ApplicationName" /> to a string that is longer than 256 characters.</exception>
		// Token: 0x170016BB RID: 5819
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x0010C700 File Offset: 0x0010A900
		// (set) Token: 0x06004D4A RID: 19786 RVA: 0x0010C708 File Offset: 0x0010A908
		public override string ApplicationName
		{
			get
			{
				return this._AppName;
			}
			set
			{
				this._AppName = value;
				if (this._AppName.Length > 256)
				{
					throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
				}
			}
		}

		// Token: 0x06004D4B RID: 19787 RVA: 0x0010C734 File Offset: 0x0010A934
		private SqlParameter CreateInputParam(string paramName, SqlDbType dbType, object objValue)
		{
			SqlParameter sqlParameter = new SqlParameter(paramName, dbType);
			if (objValue == null)
			{
				objValue = string.Empty;
			}
			sqlParameter.Value = objValue;
			return sqlParameter;
		}

		// Token: 0x06004D4C RID: 19788 RVA: 0x0010C75C File Offset: 0x0010A95C
		private int GetReturnValue(SqlCommand cmd)
		{
			foreach (object obj in cmd.Parameters)
			{
				SqlParameter sqlParameter = (SqlParameter)obj;
				if (sqlParameter.Direction == ParameterDirection.ReturnValue && sqlParameter.Value != null && sqlParameter.Value is int)
				{
					return (int)sqlParameter.Value;
				}
			}
			return -1;
		}

		// Token: 0x04002944 RID: 10564
		private string _AppName;

		// Token: 0x04002945 RID: 10565
		private int _SchemaVersionCheck;

		// Token: 0x04002946 RID: 10566
		private string _sqlConnectionString;

		// Token: 0x04002947 RID: 10567
		private int _CommandTimeout;
	}
}
