using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Manages storage of role-membership information for an ASP.NET application in an authorization-manager policy store, either in an XML file, in an Active Directory, or on an Active Directory Application Mode server.</summary>
	// Token: 0x020005D1 RID: 1489
	public class AuthorizationStoreRoleProvider : RoleProvider
	{
		/// <summary>Gets or sets the name of the authorization store application for which to store and retrieve role information.</summary>
		/// <returns>The name of the authorization store application for which to store and retrieve role information. The default is the <see cref="P:System.Web.HttpRequest.ApplicationPath" /> property value for the current <see cref="P:System.Web.HttpContext.Request" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An attempt was made to set the <see cref="P:System.Web.Security.AuthorizationStoreRoleProvider.ApplicationName" /> to a string that is longer than 256 characters.</exception>
		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06004B5B RID: 19291 RVA: 0x000FF863 File Offset: 0x000FDA63
		// (set) Token: 0x06004B5C RID: 19292 RVA: 0x000FF86B File Offset: 0x000FDA6B
		public override string ApplicationName
		{
			get
			{
				return this._AppName;
			}
			set
			{
				if (this._AppName != value)
				{
					if (value.Length > 256)
					{
						throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
					}
					this._AppName = value;
					this._InitAppDone = false;
				}
			}
		}

		/// <summary>Gets or sets the scope name for the authorization store.</summary>
		/// <returns>The scope name for the authorization store.</returns>
		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x06004B5D RID: 19293 RVA: 0x000FF8A6 File Offset: 0x000FDAA6
		// (set) Token: 0x06004B5E RID: 19294 RVA: 0x000FF8AE File Offset: 0x000FDAAE
		public string ScopeName
		{
			get
			{
				return this._ScopeName;
			}
			set
			{
				if (this._ScopeName != value)
				{
					this._ScopeName = value;
					this._InitAppDone = false;
				}
			}
		}

		/// <summary>Gets the number of minutes between refreshes of the cache of the policy-store data.</summary>
		/// <returns>The number of minutes between refreshes of cached policy-store data. The default is 60.</returns>
		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x06004B5F RID: 19295 RVA: 0x000FF8CC File Offset: 0x000FDACC
		public int CacheRefreshInterval
		{
			get
			{
				return this._CacheRefreshInterval;
			}
		}

		/// <summary>Initializes the authorization-manager role provider with the property values specified in the ASP.NET application's configuration file. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance to initialize.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the names and values of configuration options for the role provider. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="connectionStringName" /> attribute is empty or does not exist in the connectionStrings Element (ASP.NET Settings Schema) configuration section. -or-The configured <see langword="applicationName" /> is longer than 256 characters.-or- The configuration for this <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance contains an unrecognized attribute. </exception>
		/// <exception cref="T:System.Web.HttpException">The ASP.NET application is not running at <see cref="F:System.Web.AspNetHostingPermissionLevel.Low" /> trust or higher. </exception>
		// Token: 0x06004B60 RID: 19296 RVA: 0x000FF8D4 File Offset: 0x000FDAD4
		public override void Initialize(string name, NameValueCollection config)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (string.IsNullOrEmpty(name))
			{
				name = "AuthorizationStoreRoleProvider";
			}
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("RoleAuthStoreProvider_description"));
			}
			base.Initialize(name, config);
			this._CacheRefreshInterval = SecUtility.GetIntValue(config, "cacheRefreshInterval", 60, false, 0);
			this._ScopeName = config["scopeName"];
			if (this._ScopeName != null && this._ScopeName.Length == 0)
			{
				this._ScopeName = null;
			}
			this._ConnectionString = config["connectionStringName"];
			if (this._ConnectionString == null || this._ConnectionString.Length < 1)
			{
				throw new ProviderException(SR.GetString("Connection_name_not_specified"));
			}
			ConnectionStringsSection connectionStrings = RuntimeConfig.GetAppConfig().ConnectionStrings;
			ConnectionStringSettings connectionStringSettings = connectionStrings.ConnectionStrings[this._ConnectionString];
			if (connectionStringSettings == null)
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[] { this._ConnectionString }));
			}
			if (string.IsNullOrEmpty(connectionStringSettings.ConnectionString))
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[] { this._ConnectionString }));
			}
			this._ConnectionString = connectionStringSettings.ConnectionString;
			this._AppName = config["applicationName"];
			if (string.IsNullOrEmpty(this._AppName))
			{
				this._AppName = SecUtility.GetDefaultAppName();
			}
			if (this._AppName.Length > 256)
			{
				throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
			}
			config.Remove("connectionStringName");
			config.Remove("cacheRefreshInterval");
			config.Remove("applicationName");
			config.Remove("scopeName");
			if (config.Count > 0)
			{
				string key = config.GetKey(0);
				if (!string.IsNullOrEmpty(key))
				{
					throw new ProviderException(SR.GetString("Provider_unrecognized_attribute", new object[] { key }));
				}
			}
		}

		/// <summary>Gets a value indicating whether the specified user is in the specified role.</summary>
		/// <param name="username">The user name to search for. </param>
		/// <param name="roleName">The role to search in. </param>
		/// <returns>
		///     <see langword="true" /> if the specified user name is in the specified role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.-or
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma. -or-
		///         <paramref name="username" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B61 RID: 19297 RVA: 0x000FFAE4 File Offset: 0x000FDCE4
		public override bool IsUserInRole(string username, string roleName)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
			if (username.Length < 1)
			{
				return false;
			}
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			return this.IsUserInRoleCore(username, roleName);
		}

		/// <summary>Gets a list of the roles that a user is in.</summary>
		/// <param name="username">The user to return a list of roles for. </param>
		/// <returns>A string array containing the names of all the roles that the specified user is in.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B62 RID: 19298 RVA: 0x000FFB28 File Offset: 0x000FDD28
		public override string[] GetRolesForUser(string username)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
			if (username.Length < 1)
			{
				return new string[0];
			}
			return this.GetRolesForUserCore(username);
		}

		/// <summary>Adds a new role to the role authorization-manager policy store.</summary>
		/// <param name="roleName">The name of the role to create. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B63 RID: 19299 RVA: 0x000FFB60 File Offset: 0x000FDD60
		public override void CreateRole(string roleName)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "API_not_supported_at_this_level");
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			this.InitApp();
			object[] array = new object[] { roleName, null };
			object obj = this.CallMethod((this._ObjAzScope != null) ? this._ObjAzScope : this._ObjAzApplication, "CreateRole", array);
			array[0] = 0;
			array[1] = null;
			try
			{
				try
				{
					this.CallMethod(obj, "Submit", array);
				}
				finally
				{
					Marshal.FinalReleaseComObject(obj);
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Removes a role from the authorization-manager policy store.</summary>
		/// <param name="roleName">The name of the role to delete.</param>
		/// <param name="throwOnPopulatedRole">If <see langword="true" />, throws an exception if <paramref name="roleName" /> has one or more members.</param>
		/// <returns>
		///     <see langword="true" /> if the role was deleted; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> has one or more members and <paramref name="throwOnPopulatedRole" /> is <see langword="true" />.-or-The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B64 RID: 19300 RVA: 0x000FFC0C File Offset: 0x000FDE0C
		public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "API_not_supported_at_this_level");
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			this.InitApp();
			if (throwOnPopulatedRole)
			{
				string[] usersInRole;
				try
				{
					usersInRole = this.GetUsersInRole(roleName);
				}
				catch
				{
					return false;
				}
				if (usersInRole.Length != 0)
				{
					throw new ProviderException(SR.GetString("Role_is_not_empty"));
				}
			}
			IL_004B:
			object[] array = new object[] { roleName, null };
			this.CallMethod((this._ObjAzScope != null) ? this._ObjAzScope : this._ObjAzApplication, "DeleteRole", array);
			array[0] = 0;
			array[1] = null;
			this.CallMethod((this._ObjAzScope != null) ? this._ObjAzScope : this._ObjAzApplication, "Submit", array);
			return true;
		}

		/// <summary>Gets a value indicating whether the specified role name already exists in the authorization-manager policy store.</summary>
		/// <param name="roleName">The name of the role to search for in the authorization-manager policy store. </param>
		/// <returns>
		///     <see langword="true" /> if the role name already exists in the authorization-manager policy store; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B65 RID: 19301 RVA: 0x000FFCDC File Offset: 0x000FDEDC
		public override bool RoleExists(string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			bool flag = false;
			object obj = null;
			try
			{
				obj = this.GetRole(roleName);
				flag = obj != null;
			}
			catch (TargetInvocationException ex)
			{
				COMException ex2 = ex.InnerException as COMException;
				if (ex2 != null && ex2.ErrorCode == -2147023728)
				{
					return false;
				}
				throw;
			}
			finally
			{
				if (obj != null)
				{
					Marshal.FinalReleaseComObject(obj);
				}
			}
			return flag;
		}

		/// <summary>Adds the specified user names to each of the specified roles.</summary>
		/// <param name="usernames">A string array of user names to be added to the specified roles. </param>
		/// <param name="roleNames">A string array of role names to add the specified user names to. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the specified user names is <see langword="null" />.-or-One of the specified role names is <see langword="null" />.-or-
		///         <paramref name="usernames" /> is <see langword="null" />.-or-
		///         <paramref name="roleNames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the specified user names is an empty string or contains a comma (,).-or-One of the specified role names is an empty string or contains a comma (,).-or-
		///         <paramref name="usernames" /> contains a duplicate element.-or-
		///         <paramref name="roleNames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B66 RID: 19302 RVA: 0x000FFD5C File Offset: 0x000FDF5C
		public override void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "API_not_supported_at_this_level");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			int num = 0;
			object[] array = new object[2];
			object[] array2 = new object[roleNames.Length];
			foreach (string text in roleNames)
			{
				array2[num++] = this.GetRole(text);
			}
			try
			{
				try
				{
					foreach (object obj in array2)
					{
						foreach (string text2 in usernames)
						{
							array[0] = text2;
							array[1] = null;
							this.CallMethod(obj, "AddMemberName", array);
						}
					}
					foreach (object obj2 in array2)
					{
						array[0] = 0;
						array[1] = null;
						this.CallMethod(obj2, "Submit", array);
					}
				}
				finally
				{
					foreach (object obj3 in array2)
					{
						Marshal.FinalReleaseComObject(obj3);
					}
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Removes the specified user names from the specified roles.</summary>
		/// <param name="userNames">A string array of user names to be removed from the specified roles. </param>
		/// <param name="roleNames">A string array of role names to remove the specified user names from. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the specified user names is <see langword="null" />.-or-One of the specified role names is <see langword="null" />.-or-
		///         <paramref name="userNames" /> is <see langword="null" />.-or-
		///         <paramref name="roleNames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the specified user names is an empty string or contains a comma.-or-One of the specified role names is an empty string or contains a comma.-or-
		///         <paramref name="userNames" /> contains a duplicate element.-or-
		///         <paramref name="roleNames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B67 RID: 19303 RVA: 0x000FFEA8 File Offset: 0x000FE0A8
		public override void RemoveUsersFromRoles(string[] userNames, string[] roleNames)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Medium, "API_not_supported_at_this_level");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref userNames, true, true, true, 0, "userNames");
			int num = 0;
			object[] array = new object[2];
			object[] array2 = new object[roleNames.Length];
			foreach (string text in roleNames)
			{
				array2[num++] = this.GetRole(text);
			}
			try
			{
				try
				{
					foreach (object obj in array2)
					{
						foreach (string text2 in userNames)
						{
							array[0] = text2;
							array[1] = null;
							this.CallMethod(obj, "DeleteMemberName", array);
						}
					}
					foreach (object obj2 in array2)
					{
						array[0] = 0;
						array[1] = null;
						this.CallMethod(obj2, "Submit", array);
					}
				}
				finally
				{
					foreach (object obj3 in array2)
					{
						Marshal.FinalReleaseComObject(obj3);
					}
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Gets a list of users in the specified role.</summary>
		/// <param name="roleName">The name of the role to get the list of users for. </param>
		/// <returns>A string array containing the names of all the users who are members of the specified role.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B68 RID: 19304 RVA: 0x000FFFF4 File Offset: 0x000FE1F4
		public override string[] GetUsersInRole(string roleName)
		{
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			object role = this.GetRole(roleName);
			object obj;
			try
			{
				try
				{
					obj = this.CallProperty(role, "MembersName", null);
				}
				finally
				{
					Marshal.FinalReleaseComObject(role);
				}
			}
			catch
			{
				throw;
			}
			StringCollection stringCollection = new StringCollection();
			try
			{
				if (HostingEnvironment.IsHosted && this._XmlFileName != null)
				{
					InternalSecurityPermissions.Unrestricted.Assert();
				}
				try
				{
					IEnumerable enumerable = (IEnumerable)obj;
					foreach (object obj2 in enumerable)
					{
						stringCollection.Add((string)obj2);
					}
				}
				finally
				{
					if (HostingEnvironment.IsHosted && this._XmlFileName != null)
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			catch
			{
				throw;
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		/// <summary>Gets a list of all the roles for the application.</summary>
		/// <returns>A string array containing the names of all the roles stored in the authorization-manager policy store for a particular application.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The configured <see langword="applicationName" /> was not found.-or-The configured <see langword="scopeName" /> was not found.-or-The authorization-manager runtime is not installed on the server.</exception>
		/// <exception cref="T:System.IO.FileNotFoundException">The <see langword="connectionStringName" /> attribute references a connection string to a file that does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.Security.AuthorizationStoreRoleProvider" /> instance is configured with a file-based policy store, and read access to the file is not allowed at the current trust level.</exception>
		// Token: 0x06004B69 RID: 19305 RVA: 0x00100114 File Offset: 0x000FE314
		public override string[] GetAllRoles()
		{
			this.InitApp();
			object obj = this.CallProperty((this._ObjAzScope != null) ? this._ObjAzScope : this._ObjAzApplication, "Roles", null);
			StringCollection stringCollection = new StringCollection();
			try
			{
				if (HostingEnvironment.IsHosted && this._XmlFileName != null)
				{
					InternalSecurityPermissions.Unrestricted.Assert();
				}
				try
				{
					IEnumerable enumerable = (IEnumerable)obj;
					foreach (object obj2 in enumerable)
					{
						string text = (string)this.CallProperty(obj2, "Name", null);
						stringCollection.Add(text);
					}
				}
				finally
				{
					if (HostingEnvironment.IsHosted && this._XmlFileName != null)
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			catch
			{
				throw;
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		/// <summary>This method is not supported by the authorization store role provider.</summary>
		/// <param name="roleName">The role to search in.</param>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <returns>A string array containing the names of all the users whose user name matches <paramref name="usernameToMatch" /> and who are members of the specified role.</returns>
		/// <exception cref="T:System.NotImplementedException">An unsupported method was called.</exception>
		// Token: 0x06004B6A RID: 19306 RVA: 0x00003ABB File Offset: 0x00001CBB
		public override string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x0010021C File Offset: 0x000FE41C
		private object CallMethod(object objectToCallOn, string methodName, object[] args)
		{
			if (HostingEnvironment.IsHosted && this._XmlFileName != null)
			{
				InternalSecurityPermissions.Unrestricted.Assert();
			}
			object obj;
			try
			{
				using (new ApplicationImpersonationContext())
				{
					obj = objectToCallOn.GetType().InvokeMember(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, objectToCallOn, args, CultureInfo.InvariantCulture);
				}
			}
			catch
			{
				throw;
			}
			return obj;
		}

		// Token: 0x06004B6C RID: 19308 RVA: 0x00100290 File Offset: 0x000FE490
		private object CallProperty(object objectToCallOn, string propName, object[] args)
		{
			if (HostingEnvironment.IsHosted && this._XmlFileName != null)
			{
				InternalSecurityPermissions.Unrestricted.Assert();
			}
			object obj;
			try
			{
				using (new ApplicationImpersonationContext())
				{
					obj = objectToCallOn.GetType().InvokeMember(propName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, objectToCallOn, args, CultureInfo.InvariantCulture);
				}
			}
			catch
			{
				throw;
			}
			return obj;
		}

		// Token: 0x06004B6D RID: 19309 RVA: 0x00100304 File Offset: 0x000FE504
		private void InitApp()
		{
			try
			{
				using (new ApplicationImpersonationContext())
				{
					if (this._InitAppDone)
					{
						if (DateTime.Now > this._LastUpdateCacheDate.AddMinutes((double)this.CacheRefreshInterval))
						{
							this._LastUpdateCacheDate = DateTime.Now;
							this.CallMethod(this._ObjAzAuthorizationStoreClass, "UpdateCache", null);
						}
					}
					else
					{
						lock (this)
						{
							if (!this._InitAppDone)
							{
								if (this._ConnectionString.ToLower(CultureInfo.InvariantCulture).StartsWith("msxml://", StringComparison.Ordinal))
								{
									if (this._ConnectionString.Contains("/~/"))
									{
										string text = null;
										if (HostingEnvironment.IsHosted)
										{
											text = HttpRuntime.AppDomainAppPath;
										}
										else
										{
											Process currentProcess = Process.GetCurrentProcess();
											ProcessModule processModule = ((currentProcess != null) ? currentProcess.MainModule : null);
											string text2 = ((processModule != null) ? processModule.FileName : null);
											if (text2 != null)
											{
												text = Path.GetDirectoryName(text2);
											}
											if (text == null || text.Length < 1)
											{
												text = Environment.CurrentDirectory;
											}
										}
										text = text.Replace('\\', '/');
										this._ConnectionString = this._ConnectionString.Replace("~", text);
									}
									string text3 = this._ConnectionString.Substring("msxml://".Length).Replace('/', '\\');
									if (HostingEnvironment.IsHosted)
									{
										HttpRuntime.CheckFilePermission(text3, false);
									}
									if (!FileUtil.FileExists(text3))
									{
										throw new FileNotFoundException(SR.GetString("AuthStore_policy_file_not_found", new object[] { HttpRuntime.GetSafePath(text3) }));
									}
									this._XmlFileName = text3;
								}
								Type type = null;
								try
								{
									this._NewAuthInterface = true;
									type = Type.GetType("Microsoft.Interop.Security.AzRoles.AzAuthorizationStoreClass, Microsoft.Interop.Security.AzRoles, Version=2.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", false);
									if (type == null)
									{
										type = Type.GetType("Microsoft.Interop.Security.AzRoles.AzAuthorizationStoreClass, Microsoft.Interop.Security.AzRoles, Version=1.2.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", false);
									}
									if (type == null)
									{
										this._NewAuthInterface = false;
										type = Type.GetType("Microsoft.Interop.Security.AzRoles.AzAuthorizationStoreClass, Microsoft.Interop.Security.AzRoles, Version=1.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", true);
									}
								}
								catch (FileNotFoundException ex)
								{
									HttpContext httpContext = HttpContext.Current;
									if (httpContext == null)
									{
										throw new ProviderException(SR.GetString("AuthStoreNotInstalled_Title"), ex);
									}
									httpContext.Response.Clear();
									httpContext.Response.StatusCode = 500;
									httpContext.Response.Write(AuthStoreErrorFormatter.GetErrorText());
									httpContext.Response.End();
								}
								if (HostingEnvironment.IsHosted && this._XmlFileName != null)
								{
									InternalSecurityPermissions.Unrestricted.Assert();
								}
								this._ObjAzAuthorizationStoreClass = Activator.CreateInstance(type);
								object[] array = new object[3];
								array[0] = 0;
								array[1] = this._ConnectionString;
								object[] array2 = array;
								this.CallMethod(this._ObjAzAuthorizationStoreClass, "Initialize", array2);
								array2 = new object[] { this._AppName, null };
								if (this._NewAuthInterface)
								{
									this._ObjAzApplication = this.CallMethod(this._ObjAzAuthorizationStoreClass, "OpenApplication2", array2);
								}
								else
								{
									this._ObjAzApplication = this.CallMethod(this._ObjAzAuthorizationStoreClass, "OpenApplication", array2);
								}
								if (this._ObjAzApplication == null)
								{
									throw new ProviderException(SR.GetString("AuthStore_Application_not_found"));
								}
								this._ObjAzScope = null;
								if (!string.IsNullOrEmpty(this._ScopeName))
								{
									array2[0] = this._ScopeName;
									array2[1] = null;
									this._ObjAzScope = this.CallMethod(this._ObjAzApplication, "OpenScope", array2);
									if (this._ObjAzScope == null)
									{
										throw new ProviderException(SR.GetString("AuthStore_Scope_not_found"));
									}
								}
								this._LastUpdateCacheDate = DateTime.Now;
								this._InitAppDone = true;
							}
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06004B6E RID: 19310 RVA: 0x001006D8 File Offset: 0x000FE8D8
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private IntPtr GetWindowsTokenWithAssert(string userName)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.User != null && httpContext.User.Identity != null && httpContext.User.Identity is WindowsIdentity && StringUtil.EqualsIgnoreCase(userName, httpContext.User.Identity.Name))
				{
					return ((WindowsIdentity)httpContext.User.Identity).Token;
				}
			}
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal != null && currentPrincipal.Identity != null && currentPrincipal.Identity is WindowsIdentity && StringUtil.EqualsIgnoreCase(userName, currentPrincipal.Identity.Name))
			{
				return ((WindowsIdentity)currentPrincipal.Identity).Token;
			}
			return IntPtr.Zero;
		}

		// Token: 0x06004B6F RID: 19311 RVA: 0x00100794 File Offset: 0x000FE994
		private object GetClientContext(string userName)
		{
			this.InitApp();
			IntPtr windowsTokenWithAssert = this.GetWindowsTokenWithAssert(userName);
			if (windowsTokenWithAssert != IntPtr.Zero)
			{
				return this.GetClientContextFromToken(windowsTokenWithAssert);
			}
			return this.GetClientContextFromName(userName);
		}

		// Token: 0x06004B70 RID: 19312 RVA: 0x001007CC File Offset: 0x000FE9CC
		private object GetClientContextFromToken(IntPtr token)
		{
			if (this._NewAuthInterface)
			{
				object[] array = new object[]
				{
					(uint)(int)token,
					0,
					null
				};
				return this.CallMethod(this._ObjAzApplication, "InitializeClientContextFromToken2", array);
			}
			object[] array2 = new object[]
			{
				(ulong)(long)token,
				null
			};
			return this.CallMethod(this._ObjAzApplication, "InitializeClientContextFromToken", array2);
		}

		// Token: 0x06004B71 RID: 19313 RVA: 0x00100844 File Offset: 0x000FEA44
		private object GetClientContextFromName(string userName)
		{
			string[] array = userName.Split(new char[] { '\\' });
			string text = null;
			if (array.Length > 1)
			{
				text = array[0];
				userName = array[1];
			}
			object[] array2 = new object[] { userName, text, null };
			return this.CallMethod(this._ObjAzApplication, "InitializeClientContextFromName", array2);
		}

		// Token: 0x06004B72 RID: 19314 RVA: 0x0010089C File Offset: 0x000FEA9C
		private bool IsUserInRoleCore(string username, string roleName)
		{
			object clientContext = this.GetClientContext(username);
			if (clientContext == null)
			{
				return false;
			}
			object obj = this.CallMethod(clientContext, "GetRoles", new object[] { this._ScopeName });
			if (obj == null || !(obj is IEnumerable))
			{
				return false;
			}
			bool flag;
			try
			{
				if (HostingEnvironment.IsHosted && this._XmlFileName != null)
				{
					InternalSecurityPermissions.Unrestricted.Assert();
				}
				try
				{
					IEnumerable enumerable = (IEnumerable)obj;
					foreach (object obj2 in enumerable)
					{
						string text = (string)obj2;
						if (text != null && StringUtil.EqualsIgnoreCase(text, roleName))
						{
							return true;
						}
					}
					flag = false;
				}
				finally
				{
					if (HostingEnvironment.IsHosted && this._XmlFileName != null)
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		// Token: 0x06004B73 RID: 19315 RVA: 0x00100994 File Offset: 0x000FEB94
		private string[] GetRolesForUserCore(string username)
		{
			object clientContext = this.GetClientContext(username);
			if (clientContext == null)
			{
				return new string[0];
			}
			object obj = this.CallMethod(clientContext, "GetRoles", new object[] { this._ScopeName });
			if (obj == null || !(obj is IEnumerable))
			{
				return new string[0];
			}
			StringCollection stringCollection = new StringCollection();
			try
			{
				if (HostingEnvironment.IsHosted && this._XmlFileName != null)
				{
					InternalSecurityPermissions.Unrestricted.Assert();
				}
				try
				{
					IEnumerable enumerable = (IEnumerable)obj;
					foreach (object obj2 in enumerable)
					{
						string text = (string)obj2;
						if (text != null)
						{
							stringCollection.Add(text);
						}
					}
				}
				finally
				{
					if (HostingEnvironment.IsHosted && this._XmlFileName != null)
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			catch
			{
				throw;
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06004B74 RID: 19316 RVA: 0x00100AAC File Offset: 0x000FECAC
		private object GetRole(string roleName)
		{
			this.InitApp();
			object[] array = new object[] { roleName, null };
			return this.CallMethod((this._ObjAzScope != null) ? this._ObjAzScope : this._ObjAzApplication, "OpenRole", array);
		}

		// Token: 0x040028A3 RID: 10403
		private string _AppName;

		// Token: 0x040028A4 RID: 10404
		private string _ConnectionString;

		// Token: 0x040028A5 RID: 10405
		private int _CacheRefreshInterval;

		// Token: 0x040028A6 RID: 10406
		private string _ScopeName;

		// Token: 0x040028A7 RID: 10407
		private object _ObjAzApplication;

		// Token: 0x040028A8 RID: 10408
		private bool _InitAppDone;

		// Token: 0x040028A9 RID: 10409
		private object _ObjAzScope;

		// Token: 0x040028AA RID: 10410
		private DateTime _LastUpdateCacheDate;

		// Token: 0x040028AB RID: 10411
		private object _ObjAzAuthorizationStoreClass;

		// Token: 0x040028AC RID: 10412
		private bool _NewAuthInterface;

		// Token: 0x040028AD RID: 10413
		private string _XmlFileName;
	}
}
