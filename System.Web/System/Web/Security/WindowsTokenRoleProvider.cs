using System;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Gets role information for an ASP.NET application from Windows group membership.</summary>
	// Token: 0x020005FC RID: 1532
	public class WindowsTokenRoleProvider : RoleProvider
	{
		/// <summary>Gets or sets the name of the application.</summary>
		/// <returns>The name of the application.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to set the <see cref="P:System.Web.Security.WindowsTokenRoleProvider.ApplicationName" /> property by a caller that does not have <see cref="F:System.Web.AspNetHostingPermissionLevel.High" /> ASP.NET hosting permission.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An attempt was made to set the <see cref="P:System.Web.Security.WindowsTokenRoleProvider.ApplicationName" /> to a string that is longer than 256 characters.</exception>
		// Token: 0x170016C0 RID: 5824
		// (get) Token: 0x06004D69 RID: 19817 RVA: 0x0010CD2B File Offset: 0x0010AF2B
		// (set) Token: 0x06004D6A RID: 19818 RVA: 0x0010CD33 File Offset: 0x0010AF33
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

		/// <summary>Initializes the Windows token role provider with the property values specified in the configuration file for the ASP.NET application. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> instance to initialize. </param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> constructor that contains the names and values of configuration options for the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="applicationName" /> attribute in the configuration is longer than 256 characters.-or-The application configuration file for this <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> instance contains an unrecognized attribute. </exception>
		// Token: 0x06004D6B RID: 19819 RVA: 0x0010CD60 File Offset: 0x0010AF60
		public override void Initialize(string name, NameValueCollection config)
		{
			if (string.IsNullOrEmpty(name))
			{
				name = "WindowsTokenProvider";
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("RoleWindowsTokenProvider_description"));
			}
			base.Initialize(name, config);
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			this._AppName = config["applicationName"];
			if (string.IsNullOrEmpty(this._AppName))
			{
				this._AppName = SecUtility.GetDefaultAppName();
			}
			if (this._AppName.Length > 256)
			{
				throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
			}
			config.Remove("applicationName");
			if (config.Count > 0)
			{
				string key = config.GetKey(0);
				if (!string.IsNullOrEmpty(key))
				{
					throw new ProviderException(SR.GetString("Provider_unrecognized_attribute", new object[] { key }));
				}
			}
		}

		/// <summary>Gets a value indicating whether the specified user is in the specified built-in Windows role.</summary>
		/// <param name="username">The user name to search for in the form DOMAIN\username.</param>
		/// <param name="role">The Windows role to search in. </param>
		/// <returns>
		///     <see langword="true" /> if the specified user is in the specified Windows role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Web.UI.Page.User" />. For non-HTTP scenarios, the currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Threading.Thread.CurrentPrincipal" />.-or-
		///         <paramref name="username" /> does not match the <see cref="P:System.Security.Principal.WindowsIdentity.Name" /> of the current <see cref="T:System.Security.Principal.WindowsIdentity" />.</exception>
		// Token: 0x06004D6C RID: 19820 RVA: 0x0010CE50 File Offset: 0x0010B050
		public bool IsUserInRole(string username, WindowsBuiltInRole role)
		{
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			username = username.Trim();
			WindowsIdentity currentWindowsIdentityAndCheckName = this.GetCurrentWindowsIdentityAndCheckName(username);
			if (username.Length < 1)
			{
				return false;
			}
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(currentWindowsIdentityAndCheckName);
			return windowsPrincipal.IsInRole(role);
		}

		/// <summary>Gets a value indicating whether the specified user is in the specified Windows group.</summary>
		/// <param name="username">The user name to search for in the form DOMAIN\username. </param>
		/// <param name="roleName">The Windows group to search in the form DOMAIN\rolename. </param>
		/// <returns>
		///     <see langword="true" /> if the specified user name is in the specified Windows group; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.-or-
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Web.UI.Page.User" />. For non-HTTP scenarios, the currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Threading.Thread.CurrentPrincipal" />.-or-
		///         <paramref name="username" /> does not match the <see cref="P:System.Security.Principal.WindowsIdentity.Name" /> of the current <see cref="T:System.Security.Principal.WindowsIdentity" />.-or-A failure occurred while retrieving the user's Windows group information.</exception>
		// Token: 0x06004D6D RID: 19821 RVA: 0x0010CE94 File Offset: 0x0010B094
		public override bool IsUserInRole(string username, string roleName)
		{
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			username = username.Trim();
			if (roleName == null)
			{
				throw new ArgumentNullException("roleName");
			}
			roleName = roleName.Trim();
			if (username.Length < 1)
			{
				return false;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			IntPtr currentTokenAndCheckName = this.GetCurrentTokenAndCheckName(username);
			int num = UnsafeNativeMethods.IsUserInRole(currentTokenAndCheckName, roleName, stringBuilder, 1024);
			if (num == 0)
			{
				return false;
			}
			if (num == 1)
			{
				return true;
			}
			throw new ProviderException(SR.GetString("API_failed_due_to_error", new object[] { stringBuilder.ToString() }));
		}

		/// <summary>Gets a list of the Windows groups that a user is in.</summary>
		/// <param name="username">The user to return the list of Windows groups for in the form DOMAIN\username. </param>
		/// <returns>A string array containing the names of all the Windows groups that the specified user is in.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Web.UI.Page.User" />. For non-HTTP scenarios, the currently executing user does not have an authenticated <see cref="T:System.Security.Principal.WindowsIdentity" /> attached to <see cref="P:System.Threading.Thread.CurrentPrincipal" />.-or-
		///         <paramref name="username" /> does not match the <see cref="P:System.Security.Principal.WindowsIdentity.Name" /> of the current <see cref="T:System.Security.Principal.WindowsIdentity" />.-or-A failure occurred while retrieving the user's Windows group information.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.HttpException">The trust level is less than <see cref="F:System.Web.AspNetHostingPermissionLevel.Low" />.</exception>
		// Token: 0x06004D6E RID: 19822 RVA: 0x0010CF24 File Offset: 0x0010B124
		public override string[] GetRolesForUser(string username)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "API_not_supported_at_this_level");
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			username = username.Trim();
			IntPtr currentTokenAndCheckName = this.GetCurrentTokenAndCheckName(username);
			if (username.Length < 1)
			{
				return new string[0];
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			StringBuilder stringBuilder2 = new StringBuilder(1024);
			int num = UnsafeNativeMethods.GetGroupsForUser(currentTokenAndCheckName, stringBuilder, 1024, stringBuilder2, 1024);
			if (num < 0)
			{
				stringBuilder = new StringBuilder(-num);
				num = UnsafeNativeMethods.GetGroupsForUser(currentTokenAndCheckName, stringBuilder, -num, stringBuilder2, 1024);
			}
			if (num <= 0)
			{
				throw new ProviderException(SR.GetString("API_failed_due_to_error", new object[] { stringBuilder2.ToString() }));
			}
			string[] array = stringBuilder.ToString().Split(new char[] { '\t' });
			return WindowsTokenRoleProvider.AddLocalGroupsWithoutDomainNames(array);
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x0010CFF8 File Offset: 0x0010B1F8
		private static string[] AddLocalGroupsWithoutDomainNames(string[] roles)
		{
			string machineName = WindowsTokenRoleProvider.GetMachineName();
			int length = machineName.Length;
			for (int i = 0; i < roles.Length; i++)
			{
				roles[i] = roles[i].Trim();
				if (roles[i].ToLower(CultureInfo.InvariantCulture).StartsWith(machineName, StringComparison.Ordinal))
				{
					roles[i] = roles[i].Substring(length);
				}
			}
			return roles;
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="roleName">The name of the role to create.</param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D70 RID: 19824 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override void CreateRole(string roleName)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="roleName">The name of the role to delete.</param>
		/// <param name="throwOnPopulatedRole">If <see langword="true" />, an exception will be thrown on an attempt to delete a role that contains one or more members.</param>
		/// <returns>None. The method is not supported by the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class and always throws a <see cref="T:System.Configuration.Provider.ProviderException" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D71 RID: 19825 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="roleName">The name of the role to search for in the data source.</param>
		/// <returns>None. The method is not supported by the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class and always throws a <see cref="T:System.Configuration.Provider.ProviderException" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D72 RID: 19826 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override bool RoleExists(string roleName)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="usernames">A string array of user names to be added to the specified roles. </param>
		/// <param name="roleNames">A string array of role names to add the specified user names to. </param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D73 RID: 19827 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="usernames">A string array of user names to be added to the specified roles. </param>
		/// <param name="roleNames">A string array of role names to add the specified user names to. </param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D74 RID: 19828 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="roleName">The name of the role to get the list of users for.</param>
		/// <returns>None. The method is not supported by the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class and always throws a <see cref="T:System.Configuration.Provider.ProviderException" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D75 RID: 19829 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override string[] GetUsersInRole(string roleName)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <returns>None. The method is not supported by the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class and always throws a <see cref="T:System.Configuration.Provider.ProviderException" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D76 RID: 19830 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override string[] GetAllRoles()
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		/// <summary>This method is not supported by the Windows token role provider.</summary>
		/// <param name="roleName">The role to search in.</param>
		/// <param name="usernameToMatch">The user name to find in the role.</param>
		/// <returns>None. The method is not supported by the <see cref="T:System.Web.Security.WindowsTokenRoleProvider" /> class and always throws a <see cref="T:System.Configuration.Provider.ProviderException" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An unsupported method was called.</exception>
		// Token: 0x06004D77 RID: 19831 RVA: 0x0010D04E File Offset: 0x0010B24E
		public override string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			throw new ProviderException(SR.GetString("Windows_Token_API_not_supported"));
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x0010D05F File Offset: 0x0010B25F
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private IntPtr GetCurrentTokenAndCheckName(string userName)
		{
			return this.GetCurrentWindowsIdentityAndCheckName(userName).Token;
		}

		// Token: 0x06004D79 RID: 19833 RVA: 0x0010D06D File Offset: 0x0010B26D
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static string GetMachineName()
		{
			if (WindowsTokenRoleProvider._MachineName == null)
			{
				WindowsTokenRoleProvider._MachineName = (Environment.MachineName + "\\").ToLower(CultureInfo.InvariantCulture);
			}
			return WindowsTokenRoleProvider._MachineName;
		}

		// Token: 0x06004D7A RID: 19834 RVA: 0x0010D09C File Offset: 0x0010B29C
		private WindowsIdentity GetCurrentWindowsIdentityAndCheckName(string userName)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null || httpContext.User == null)
				{
					throw new ProviderException(SR.GetString("API_supported_for_current_user_only"));
				}
				if (!(httpContext.User.Identity is WindowsIdentity))
				{
					throw new ProviderException(SR.GetString("API_supported_for_current_user_only"));
				}
				if (!StringUtil.EqualsIgnoreCase(userName, httpContext.User.Identity.Name))
				{
					throw new ProviderException(SR.GetString("API_supported_for_current_user_only"));
				}
				return (WindowsIdentity)httpContext.User.Identity;
			}
			else
			{
				IPrincipal currentPrincipal = Thread.CurrentPrincipal;
				if (currentPrincipal == null || currentPrincipal.Identity == null || !(currentPrincipal.Identity is WindowsIdentity))
				{
					throw new ProviderException(SR.GetString("API_supported_for_current_user_only"));
				}
				if (!StringUtil.EqualsIgnoreCase(userName, currentPrincipal.Identity.Name))
				{
					throw new ProviderException(SR.GetString("API_supported_for_current_user_only"));
				}
				return (WindowsIdentity)currentPrincipal.Identity;
			}
		}

		// Token: 0x04002953 RID: 10579
		private static string _MachineName;

		// Token: 0x04002954 RID: 10580
		private string _AppName;
	}
}
