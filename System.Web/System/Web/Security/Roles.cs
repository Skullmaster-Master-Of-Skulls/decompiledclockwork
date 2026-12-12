using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Manages user membership in roles for authorization checking in an ASP.NET application. This class cannot be inherited.</summary>
	// Token: 0x020005F4 RID: 1524
	public static class Roles
	{
		/// <summary>Gets the default role provider for the application.</summary>
		/// <returns>The default role provider for the application, which is exposed as a class that inherits the <see cref="T:System.Web.Security.RoleProvider" /> abstract class.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06004CDC RID: 19676 RVA: 0x0010703C File Offset: 0x0010523C
		public static RoleProvider Provider
		{
			get
			{
				Roles.EnsureEnabled();
				if (Roles.s_Provider == null)
				{
					throw new InvalidOperationException(SR.GetString("Def_role_provider_not_found"));
				}
				return Roles.s_Provider;
			}
		}

		/// <summary>Gets a collection of the role providers for the ASP.NET application.</summary>
		/// <returns>A <see cref="T:System.Web.Security.RoleProviderCollection" /> that contains the role providers configured for the ASP.NET application.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x170016A0 RID: 5792
		// (get) Token: 0x06004CDD RID: 19677 RVA: 0x0010705F File Offset: 0x0010525F
		public static RoleProviderCollection Providers
		{
			get
			{
				Roles.EnsureEnabled();
				return Roles.s_Providers;
			}
		}

		/// <summary>Gets the name of the cookie where role names are cached.</summary>
		/// <returns>The name of the cookie where role names are cached. The default is .ASPXROLES.</returns>
		// Token: 0x170016A1 RID: 5793
		// (get) Token: 0x06004CDE RID: 19678 RVA: 0x0010706B File Offset: 0x0010526B
		public static string CookieName
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieName;
			}
		}

		/// <summary>Gets a value indicating whether the current user's roles are cached in a cookie.</summary>
		/// <returns>
		///     <see langword="true" /> if the current user's roles are cached in a cookie; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170016A2 RID: 5794
		// (get) Token: 0x06004CDF RID: 19679 RVA: 0x00107077 File Offset: 0x00105277
		public static bool CacheRolesInCookie
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CacheRolesInCookie;
			}
		}

		/// <summary>Gets the number of minutes before the roles cookie expires.</summary>
		/// <returns>An integer specifying the number of minutes before the roles cookie expires. The default is 30 minutes.</returns>
		// Token: 0x170016A3 RID: 5795
		// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x00107083 File Offset: 0x00105283
		public static int CookieTimeout
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieTimeout;
			}
		}

		/// <summary>Gets the path for the cached role names cookie.</summary>
		/// <returns>The path of the cookie where role names are cached. The default is /.</returns>
		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x06004CE1 RID: 19681 RVA: 0x0010708F File Offset: 0x0010528F
		public static string CookiePath
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookiePath;
			}
		}

		/// <summary>Gets a value indicating whether the role names cookie requires SSL in order to be returned to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if SSL is required to return the role names cookie to the server; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x06004CE2 RID: 19682 RVA: 0x0010709B File Offset: 0x0010529B
		public static bool CookieRequireSSL
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieRequireSSL;
			}
		}

		/// <summary>Indicates whether the role names cookie expiration date and time will be reset periodically.</summary>
		/// <returns>
		///     <see langword="true" /> if the role names cookie expiration date and time will be reset periodically; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x06004CE3 RID: 19683 RVA: 0x001070A7 File Offset: 0x001052A7
		public static bool CookieSlidingExpiration
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieSlidingExpiration;
			}
		}

		/// <summary>Gets a value that indicates how role names cached in a cookie are protected.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.CookieProtection" /> enumeration values indicating how role names that are cached in a cookie are protected. The default is <see langword="All" />.</returns>
		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x06004CE4 RID: 19684 RVA: 0x001070B3 File Offset: 0x001052B3
		public static CookieProtection CookieProtectionValue
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CookieProtection;
			}
		}

		/// <summary>Gets a value indicating whether the role-names cookie is session-based or persistent.</summary>
		/// <returns>
		///     <see langword="true" /> if the role-names cookie is a persistent cookie; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x06004CE5 RID: 19685 RVA: 0x001070BF File Offset: 0x001052BF
		public static bool CreatePersistentCookie
		{
			get
			{
				Roles.Initialize();
				return Roles.s_CreatePersistentCookie;
			}
		}

		/// <summary>Gets the value of the domain of the role-names cookie.</summary>
		/// <returns>The <see cref="P:System.Web.HttpCookie.Domain" /> of the role names cookie.</returns>
		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06004CE6 RID: 19686 RVA: 0x001070CB File Offset: 0x001052CB
		public static string Domain
		{
			get
			{
				Roles.Initialize();
				return Roles.s_Domain;
			}
		}

		/// <summary>Gets the maximum number of role names to be cached for a user.</summary>
		/// <returns>The maximum number of role names to be cached for a user. The default is 25.</returns>
		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06004CE7 RID: 19687 RVA: 0x001070D7 File Offset: 0x001052D7
		public static int MaxCachedResults
		{
			get
			{
				Roles.Initialize();
				return Roles.s_MaxCachedResults;
			}
		}

		/// <summary>Gets or sets a value indicating whether role management is enabled for the current Web application.</summary>
		/// <returns>
		///     <see langword="true" /> if role management is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170016AB RID: 5803
		// (get) Token: 0x06004CE8 RID: 19688 RVA: 0x001070E4 File Offset: 0x001052E4
		// (set) Token: 0x06004CE9 RID: 19689 RVA: 0x00107135 File Offset: 0x00105335
		public static bool Enabled
		{
			get
			{
				if (HostingEnvironment.IsHosted && !HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low))
				{
					return false;
				}
				if (!Roles.s_Initialized && !Roles.s_EnabledSet)
				{
					RoleManagerSection roleManager = RuntimeConfig.GetAppConfig().RoleManager;
					Roles.s_Enabled = roleManager.Enabled;
					Roles.s_EnabledSet = true;
				}
				return Roles.s_Enabled;
			}
			set
			{
				BuildManager.ThrowIfPreAppStartNotRunning();
				Roles.s_Enabled = value;
				Roles.s_EnabledSet = true;
			}
		}

		/// <summary>Gets or sets the name of the application to store and retrieve role information for.</summary>
		/// <returns>The name of the application to store and retrieve role information for.</returns>
		// Token: 0x170016AC RID: 5804
		// (get) Token: 0x06004CEA RID: 19690 RVA: 0x00107148 File Offset: 0x00105348
		// (set) Token: 0x06004CEB RID: 19691 RVA: 0x00107154 File Offset: 0x00105354
		public static string ApplicationName
		{
			get
			{
				return Roles.Provider.ApplicationName;
			}
			set
			{
				Roles.Provider.ApplicationName = value;
			}
		}

		/// <summary>Gets a value indicating whether the specified user is in the specified role. The API is only intended to be called within the context of an ASP.NET request thread, and in that sanctioned use case it is thread-safe.</summary>
		/// <param name="username">The name of the user to search for. </param>
		/// <param name="roleName">The name of the role to search in. </param>
		/// <returns>
		///     <see langword="true" /> if the specified user is in the specified role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="username" /> contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CEC RID: 19692 RVA: 0x00107164 File Offset: 0x00105364
		public static bool IsUserInRole(string username, string roleName)
		{
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			Roles.EnsureEnabled();
			bool flag = false;
			bool flag2 = false;
			bool flag3;
			try
			{
				SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
				SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
				if (username.Length < 1)
				{
					flag3 = false;
				}
				else
				{
					IPrincipal currentUser = Roles.GetCurrentUser();
					if (currentUser != null && currentUser is RolePrincipal && ((RolePrincipal)currentUser).ProviderName == Roles.Provider.Name && StringUtil.EqualsIgnoreCase(username, currentUser.Identity.Name))
					{
						flag = currentUser.IsInRole(roleName);
					}
					else
					{
						flag = Roles.Provider.IsUserInRole(username, roleName);
					}
					flag3 = flag;
				}
			}
			finally
			{
				if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
				{
					if (EtwTrace.IsTraceEnabled(5, 8))
					{
						string @string = SR.Resources.GetString(flag ? "Etw_Success" : "Etw_Failure", CultureInfo.InstalledUICulture);
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_IS_USER_IN_ROLE, HttpContext.Current.WorkerRequest, flag2 ? "RolePrincipal" : Roles.Provider.GetType().FullName, username, roleName, @string);
					}
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, flag2 ? "RolePrincipal" : Roles.Provider.GetType().FullName, username);
				}
			}
			return flag3;
		}

		/// <summary>Gets a value indicating whether the currently logged-on user is in the specified role. The API is only intended to be called within the context of an ASP.NET request thread, and in that sanctioned use case it is thread-safe.</summary>
		/// <param name="roleName">The name of the role to search in. </param>
		/// <returns>
		///     <see langword="true" /> if the currently logged-on user is in the specified role; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-There is no current logged-on user.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CED RID: 19693 RVA: 0x001072E4 File Offset: 0x001054E4
		public static bool IsUserInRole(string roleName)
		{
			return Roles.IsUserInRole(Roles.GetCurrentUserName(), roleName);
		}

		/// <summary>Gets a list of the roles that a user is in.</summary>
		/// <param name="username">The user to return a list of roles for. </param>
		/// <returns>A string array containing the names of all the roles that the specified user is in.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> contains a comma (,). </exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CEE RID: 19694 RVA: 0x001072F4 File Offset: 0x001054F4
		public static string[] GetRolesForUser(string username)
		{
			if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			Roles.EnsureEnabled();
			string[] array = null;
			bool flag = false;
			string[] array2;
			try
			{
				SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
				if (username.Length < 1)
				{
					array = new string[0];
					array2 = array;
				}
				else
				{
					IPrincipal currentUser = Roles.GetCurrentUser();
					if (currentUser != null && currentUser is RolePrincipal && ((RolePrincipal)currentUser).ProviderName == Roles.Provider.Name && StringUtil.EqualsIgnoreCase(username, currentUser.Identity.Name))
					{
						array = ((RolePrincipal)currentUser).GetRoles();
						flag = true;
					}
					else
					{
						array = Roles.Provider.GetRolesForUser(username);
					}
					array2 = array;
				}
			}
			finally
			{
				if (HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8) && HttpContext.Current != null)
				{
					if (EtwTrace.IsTraceEnabled(5, 8))
					{
						string text = null;
						if (array != null && array.Length != 0)
						{
							text = array[0];
						}
						for (int i = 1; i < array.Length; i++)
						{
							text = text + "," + array[i];
						}
						EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_GET_USER_ROLES, HttpContext.Current.WorkerRequest, flag ? "RolePrincipal" : Roles.Provider.GetType().FullName, username, text, null);
					}
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_ROLE_END, HttpContext.Current.WorkerRequest, flag ? "RolePrincipal" : Roles.Provider.GetType().FullName, username);
				}
			}
			return array2;
		}

		/// <summary>Gets a list of the roles that the currently logged-on user is in.</summary>
		/// <returns>A string array containing the names of all the roles that the currently logged-on user is in.</returns>
		/// <exception cref="T:System.ArgumentNullException">There is no current logged-on user.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CEF RID: 19695 RVA: 0x00107484 File Offset: 0x00105684
		public static string[] GetRolesForUser()
		{
			return Roles.GetRolesForUser(Roles.GetCurrentUserName());
		}

		/// <summary>Gets a list of users in the specified role.</summary>
		/// <param name="roleName">The role to get the list of users for. </param>
		/// <returns>A string array containing the names of all the users who are members of the specified role.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF0 RID: 19696 RVA: 0x00107490 File Offset: 0x00105690
		public static string[] GetUsersInRole(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			return Roles.Provider.GetUsersInRole(roleName);
		}

		/// <summary>Adds a new role to the data source.</summary>
		/// <param name="roleName">The name of the role to create. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.-or-
		///         <paramref name="roleName" /> contains a comma.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF1 RID: 19697 RVA: 0x001074B2 File Offset: 0x001056B2
		public static void CreateRole(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			Roles.Provider.CreateRole(roleName);
		}

		/// <summary>Removes a role from the data source.</summary>
		/// <param name="roleName">The name of the role to delete.</param>
		/// <param name="throwOnPopulatedRole">If <see langword="true" />, throws an exception if <paramref name="roleName" /> has one or more members.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="roleName" /> was deleted from the data source; otherwise; <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> has one or more members and <paramref name="throwOnPopulatedRole" /> is <see langword="true" />.-or-Role management is not enabled.</exception>
		// Token: 0x06004CF2 RID: 19698 RVA: 0x001074D4 File Offset: 0x001056D4
		public static bool DeleteRole(string roleName, bool throwOnPopulatedRole)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			bool flag = Roles.Provider.DeleteRole(roleName, throwOnPopulatedRole);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && rolePrincipal.IsInRole(roleName))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
			return flag;
		}

		/// <summary>Removes a role from the data source.</summary>
		/// <param name="roleName">The name of the role to delete. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="roleName" /> was deleted from the data source; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="roleName" /> has one or more members.-or-Role management is not enabled.</exception>
		// Token: 0x06004CF3 RID: 19699 RVA: 0x00107558 File Offset: 0x00105758
		public static bool DeleteRole(string roleName)
		{
			return Roles.DeleteRole(roleName, true);
		}

		/// <summary>Gets a value indicating whether the specified role name already exists in the role data source.</summary>
		/// <param name="roleName">The name of the role to search for in the data source. </param>
		/// <returns>
		///     <see langword="true" /> if the role name already exists in the data source; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF4 RID: 19700 RVA: 0x00107561 File Offset: 0x00105761
		public static bool RoleExists(string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			return Roles.Provider.RoleExists(roleName);
		}

		/// <summary>Adds the specified user to the specified role.</summary>
		/// <param name="username">The user name to add to the specified role.</param>
		/// <param name="roleName">The role to add the specified user name to. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="username" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled. -or-User is already assigned to the specified role.</exception>
		// Token: 0x06004CF5 RID: 19701 RVA: 0x00107584 File Offset: 0x00105784
		public static void AddUserToRole(string username, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			Roles.Provider.AddUsersToRoles(new string[] { username }, new string[] { roleName });
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		/// <summary>Adds the specified user to the specified roles.</summary>
		/// <param name="username">The user name to add to the specified roles. </param>
		/// <param name="roleNames">A string array of roles to add the specified user name to. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles in <paramref name="roleNames" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles in <paramref name="roleNames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="username" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="roleNames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF6 RID: 19702 RVA: 0x00107630 File Offset: 0x00105830
		public static void AddUserToRoles(string username, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			Roles.Provider.AddUsersToRoles(new string[] { username }, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		/// <summary>Adds the specified users to the specified role.</summary>
		/// <param name="usernames">A string array of user names to add to the specified role. </param>
		/// <param name="roleName">The role to add the specified user names to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-One of the elements in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).-or-One of the elements in <paramref name="usernames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF7 RID: 19703 RVA: 0x001076D4 File Offset: 0x001058D4
		public static void AddUsersToRole(string[] usernames, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.AddUsersToRoles(usernames, new string[] { roleName });
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string text in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, text))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>Adds the specified users to the specified roles.</summary>
		/// <param name="usernames">A string array of user names to add to the specified roles. </param>
		/// <param name="roleNames">A string array of role names to add the specified user names to. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles in <paramref name="roleNames" /> is <see langword="null" />.-or-One of the users in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles in <paramref name="roleNames" /> is an empty string or contains a comma (,).-or-One of the users in <paramref name="usernames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="roleNames" /> contains a duplicate element.-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF8 RID: 19704 RVA: 0x0010778C File Offset: 0x0010598C
		public static void AddUsersToRoles(string[] usernames, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.AddUsersToRoles(usernames, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string text in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, text))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>Removes the specified user from the specified role.</summary>
		/// <param name="username">The user to remove from the specified role.</param>
		/// <param name="roleName">The role to remove the specified user from.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,)
		///         <paramref name="username" /> is an empty string or contains a comma (,).</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CF9 RID: 19705 RVA: 0x0010783C File Offset: 0x00105A3C
		public static void RemoveUserFromRole(string username, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			Roles.Provider.RemoveUsersFromRoles(new string[] { username }, new string[] { roleName });
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		/// <summary>Removes the specified user from the specified roles.</summary>
		/// <param name="username">The user to remove from the specified roles. </param>
		/// <param name="roleNames">A string array of role names to remove the specified user from. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles in <paramref name="roleNames" /> is <see langword="null" />.-or-
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles in <paramref name="roleNames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="username" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="roleNames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFA RID: 19706 RVA: 0x001078E8 File Offset: 0x00105AE8
		public static void RemoveUserFromRoles(string username, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			Roles.Provider.RemoveUsersFromRoles(new string[] { username }, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached && StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, username))
				{
					rolePrincipal.SetDirty();
				}
			}
			catch
			{
			}
		}

		/// <summary>Removes the specified users from the specified role.</summary>
		/// <param name="usernames">A string array of user names to remove from the specified roles. </param>
		/// <param name="roleName">The name of the role to remove the specified users from. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" />.-or-One of the user names in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).-or-One of the user names in <paramref name="usernames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFB RID: 19707 RVA: 0x0010798C File Offset: 0x00105B8C
		public static void RemoveUsersFromRole(string[] usernames, string roleName)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.RemoveUsersFromRoles(usernames, new string[] { roleName });
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string text in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, text))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>Removes the specified user names from the specified roles.</summary>
		/// <param name="usernames">A string array of user names to remove from the specified roles. </param>
		/// <param name="roleNames">A string array of role names to remove the specified users from. </param>
		/// <exception cref="T:System.ArgumentNullException">One of the roles specified in <paramref name="roleNames" /> is <see langword="null" />.-or-One of the users specified in <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">One of the roles specified in <paramref name="roleNames" /> is an empty string or contains a comma (,).-or-One of the users specified in <paramref name="usernames" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="roleNames" /> contains a duplicate element.-or-
		///         <paramref name="usernames" /> contains a duplicate element.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFC RID: 19708 RVA: 0x00107A44 File Offset: 0x00105C44
		public static void RemoveUsersFromRoles(string[] usernames, string[] roleNames)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckArrayParameter(ref roleNames, true, true, true, 0, "roleNames");
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			Roles.Provider.RemoveUsersFromRoles(usernames, roleNames);
			try
			{
				RolePrincipal rolePrincipal = Roles.GetCurrentUser() as RolePrincipal;
				if (rolePrincipal != null && rolePrincipal.ProviderName == Roles.Provider.Name && rolePrincipal.IsRoleListCached)
				{
					foreach (string text in usernames)
					{
						if (StringUtil.EqualsIgnoreCase(rolePrincipal.Identity.Name, text))
						{
							rolePrincipal.SetDirty();
							break;
						}
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>Gets a list of all the roles for the application.</summary>
		/// <returns>A string array containing the names of all the roles stored in the data source for the application.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFD RID: 19709 RVA: 0x00107AF4 File Offset: 0x00105CF4
		public static string[] GetAllRoles()
		{
			Roles.EnsureEnabled();
			return Roles.Provider.GetAllRoles();
		}

		/// <summary>Deletes the cookie where role names are cached.</summary>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFE RID: 19710 RVA: 0x00107B08 File Offset: 0x00105D08
		public static void DeleteCookie()
		{
			Roles.EnsureEnabled();
			if (Roles.CookieName == null || Roles.CookieName.Length < 1)
			{
				return;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || !httpContext.Request.Browser.Cookies)
			{
				return;
			}
			string text = string.Empty;
			if (httpContext.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
			{
				text = "NoCookie";
			}
			HttpCookie httpCookie = new HttpCookie(Roles.CookieName, text);
			httpCookie.HttpOnly = true;
			httpCookie.Path = Roles.CookiePath;
			httpCookie.Domain = Roles.Domain;
			httpCookie.Expires = new DateTime(1999, 10, 12);
			httpCookie.Secure = Roles.CookieRequireSSL;
			httpContext.Response.Cookies.RemoveCookie(Roles.CookieName);
			httpContext.Response.Cookies.Add(httpCookie);
		}

		/// <summary>Gets a list of users in a specified role where the user name contains the specified user name to match.</summary>
		/// <param name="roleName">The role to search in.</param>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <returns>A string array containing the names of all the users whose user name matches <paramref name="usernameToMatch" /> and who are members of the specified role.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="roleName" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic).-or-
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="roleName" /> is an empty string or contains a comma (,).-or-
		///         <paramref name="usernameToMatch" /> is an empty string.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">Role management is not enabled.</exception>
		// Token: 0x06004CFF RID: 19711 RVA: 0x00107BE6 File Offset: 0x00105DE6
		public static string[] FindUsersInRole(string roleName, string usernameToMatch)
		{
			Roles.EnsureEnabled();
			SecUtility.CheckParameter(ref roleName, true, true, true, 0, "roleName");
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			return Roles.Provider.FindUsersInRole(roleName, usernameToMatch);
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x00107C19 File Offset: 0x00105E19
		private static void EnsureEnabled()
		{
			Roles.Initialize();
			if (!Roles.s_Enabled)
			{
				throw new ProviderException(SR.GetString("Roles_feature_not_enabled"));
			}
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x00107C38 File Offset: 0x00105E38
		private static void Initialize()
		{
			if (Roles.s_Initialized)
			{
				if (Roles.s_InitializeException != null)
				{
					throw Roles.s_InitializeException;
				}
				if (Roles.s_InitializedDefaultProvider)
				{
					return;
				}
			}
			object obj = Roles.s_lock;
			lock (obj)
			{
				if (Roles.s_Initialized)
				{
					if (Roles.s_InitializeException != null)
					{
						throw Roles.s_InitializeException;
					}
					if (Roles.s_InitializedDefaultProvider)
					{
						return;
					}
				}
				try
				{
					if (HostingEnvironment.IsHosted)
					{
						HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
					}
					RoleManagerSection roleManager = RuntimeConfig.GetAppConfig().RoleManager;
					if (!Roles.s_EnabledSet)
					{
						Roles.s_Enabled = roleManager.Enabled;
					}
					Roles.s_CookieName = roleManager.CookieName;
					Roles.s_CacheRolesInCookie = roleManager.CacheRolesInCookie;
					Roles.s_CookieTimeout = (int)roleManager.CookieTimeout.TotalMinutes;
					Roles.s_CookiePath = roleManager.CookiePath;
					Roles.s_CookieRequireSSL = roleManager.CookieRequireSSL;
					Roles.s_CookieSlidingExpiration = roleManager.CookieSlidingExpiration;
					Roles.s_CookieProtection = roleManager.CookieProtection;
					Roles.s_Domain = roleManager.Domain;
					Roles.s_CreatePersistentCookie = roleManager.CreatePersistentCookie;
					Roles.s_MaxCachedResults = roleManager.MaxCachedResults;
					if (Roles.s_Enabled)
					{
						if (Roles.s_MaxCachedResults < 0)
						{
							throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[] { "maxCachedResults" }));
						}
						Roles.InitializeSettings(roleManager);
						Roles.InitializeDefaultProvider(roleManager);
					}
				}
				catch (Exception ex)
				{
					Roles.s_InitializeException = ex;
				}
				Roles.s_Initialized = true;
			}
			if (Roles.s_InitializeException != null)
			{
				throw Roles.s_InitializeException;
			}
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x00107DD8 File Offset: 0x00105FD8
		private static void InitializeSettings(RoleManagerSection settings)
		{
			if (!Roles.s_Initialized)
			{
				Roles.s_Providers = new RoleProviderCollection();
				if (HostingEnvironment.IsHosted)
				{
					ProvidersHelper.InstantiateProviders(settings.Providers, Roles.s_Providers, typeof(RoleProvider));
					return;
				}
				foreach (object obj in settings.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					Type type = Type.GetType(providerSettings.Type, true, true);
					if (!typeof(RoleProvider).IsAssignableFrom(type))
					{
						throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { typeof(RoleProvider).ToString() }));
					}
					RoleProvider roleProvider = (RoleProvider)Activator.CreateInstance(type);
					NameValueCollection parameters = providerSettings.Parameters;
					NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count, StringComparer.Ordinal);
					foreach (object obj2 in parameters)
					{
						string text = (string)obj2;
						nameValueCollection[text] = parameters[text];
					}
					roleProvider.Initialize(providerSettings.Name, nameValueCollection);
					Roles.s_Providers.Add(roleProvider);
				}
			}
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x00107F48 File Offset: 0x00106148
		private static void InitializeDefaultProvider(RoleManagerSection settings)
		{
			bool flag = !HostingEnvironment.IsHosted || BuildManager.PreStartInitStage == PreStartInitStage.AfterPreStartInit;
			if (!Roles.s_InitializedDefaultProvider && flag)
			{
				Roles.s_Providers.SetReadOnly();
				if (settings.DefaultProvider == null)
				{
					Roles.s_InitializeException = new ProviderException(SR.GetString("Def_role_provider_not_specified"));
				}
				else
				{
					try
					{
						Roles.s_Provider = Roles.s_Providers[settings.DefaultProvider];
					}
					catch
					{
					}
				}
				if (Roles.s_Provider == null)
				{
					Roles.s_InitializeException = new ConfigurationErrorsException(SR.GetString("Def_role_provider_not_found"), settings.ElementInformation.Properties["defaultProvider"].Source, settings.ElementInformation.Properties["defaultProvider"].LineNumber);
				}
				Roles.s_InitializedDefaultProvider = true;
			}
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x00108020 File Offset: 0x00106220
		private static string GetCurrentUserName()
		{
			IPrincipal currentUser = Roles.GetCurrentUser();
			if (currentUser == null || currentUser.Identity == null)
			{
				return string.Empty;
			}
			return currentUser.Identity.Name;
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x00108050 File Offset: 0x00106250
		private static IPrincipal GetCurrentUser()
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return httpContext.User;
				}
			}
			return Thread.CurrentPrincipal;
		}

		// Token: 0x0400291F RID: 10527
		private static RoleProvider s_Provider;

		// Token: 0x04002920 RID: 10528
		private static bool s_Enabled;

		// Token: 0x04002921 RID: 10529
		private static string s_CookieName;

		// Token: 0x04002922 RID: 10530
		private static bool s_CacheRolesInCookie;

		// Token: 0x04002923 RID: 10531
		private static int s_CookieTimeout;

		// Token: 0x04002924 RID: 10532
		private static string s_CookiePath;

		// Token: 0x04002925 RID: 10533
		private static bool s_CookieRequireSSL;

		// Token: 0x04002926 RID: 10534
		private static bool s_CookieSlidingExpiration;

		// Token: 0x04002927 RID: 10535
		private static CookieProtection s_CookieProtection;

		// Token: 0x04002928 RID: 10536
		private static string s_Domain;

		// Token: 0x04002929 RID: 10537
		private static bool s_Initialized;

		// Token: 0x0400292A RID: 10538
		private static bool s_InitializedDefaultProvider;

		// Token: 0x0400292B RID: 10539
		private static bool s_EnabledSet;

		// Token: 0x0400292C RID: 10540
		private static RoleProviderCollection s_Providers;

		// Token: 0x0400292D RID: 10541
		private static Exception s_InitializeException = null;

		// Token: 0x0400292E RID: 10542
		private static bool s_CreatePersistentCookie;

		// Token: 0x0400292F RID: 10543
		private static object s_lock = new object();

		// Token: 0x04002930 RID: 10544
		private static int s_MaxCachedResults = 25;
	}
}
