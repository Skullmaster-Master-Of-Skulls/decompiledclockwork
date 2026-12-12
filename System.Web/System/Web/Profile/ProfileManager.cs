using System;
using System.Configuration;
using System.Configuration.Provider;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Profile
{
	/// <summary>Manages user profile data and settings.</summary>
	// Token: 0x02000163 RID: 355
	public static class ProfileManager
	{
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x0003A8C9 File Offset: 0x00038AC9
		internal static ProfilePropertySettingsCollection DynamicProfileProperties
		{
			get
			{
				return ProfileManager.s_dynamicProperties;
			}
		}

		/// <summary>Adds a profile property programmatically.</summary>
		/// <param name="property">The property settings to be added.</param>
		// Token: 0x06001402 RID: 5122 RVA: 0x0003A8D0 File Offset: 0x00038AD0
		public static void AddDynamicProfileProperty(ProfilePropertySettings property)
		{
			BuildManager.ThrowIfPreAppStartNotRunning();
			ProfileManager.s_dynamicProperties.Add(property);
		}

		/// <summary>Deletes the profile for the specified user name from the data source.</summary>
		/// <param name="username">The user name for the profile to be deleted.</param>
		/// <returns>
		///     <see langword="true" /> if the user profile was found and deleted; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string ("") or contains a comma.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06001403 RID: 5123 RVA: 0x0003A8E2 File Offset: 0x00038AE2
		public static bool DeleteProfile(string username)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return ProfileManager.Provider.DeleteProfiles(new string[] { username }) != 0;
		}

		/// <summary>Deletes profile properties and information from the data source for the supplied list of profiles.</summary>
		/// <param name="profiles">A <see cref="T:System.Web.Profile.ProfileInfoCollection" />  that contains profile information for profiles to be deleted.</param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfoCollection.Count" /> value of zero.- or -One of the <see cref="T:System.Web.Profile.ProfileInfo" /> objects in <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> that is an empty string ("") or contains a comma.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="profiles" /> is <see langword="null" />.- or -One of the <see cref="T:System.Web.Profile.ProfileInfo" /> objects in <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> that is <see langword="null" />.</exception>
		// Token: 0x06001404 RID: 5124 RVA: 0x0003A90C File Offset: 0x00038B0C
		public static int DeleteProfiles(ProfileInfoCollection profiles)
		{
			if (profiles == null)
			{
				throw new ArgumentNullException("profiles");
			}
			if (profiles.Count < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_collection_empty", new object[] { "profiles" }), "profiles");
			}
			foreach (object obj in profiles)
			{
				ProfileInfo profileInfo = (ProfileInfo)obj;
				string userName = profileInfo.UserName;
				SecUtility.CheckParameter(ref userName, true, true, true, 0, "UserName");
			}
			return ProfileManager.Provider.DeleteProfiles(profiles);
		}

		/// <summary>Deletes profile properties and information for the supplied list of user names.</summary>
		/// <param name="usernames">A string array of user names for profiles to be deleted. </param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="usernames" /> is zero.- or -One of the items in <paramref name="usernames" /> is an empty string ("") or contains a comma.- or -Two or more items in <paramref name="usernames" /> have the same value.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernames" /> is <see langword="null" />.- or -One of the items in <paramref name="usernames" /> is <see langword="null" />.</exception>
		// Token: 0x06001405 RID: 5125 RVA: 0x0003A9B8 File Offset: 0x00038BB8
		public static int DeleteProfiles(string[] usernames)
		{
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			return ProfileManager.Provider.DeleteProfiles(usernames);
		}

		/// <summary>Deletes user profile data for which the last activity date and time occurred before the specified date and time.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are deleted.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		// Token: 0x06001406 RID: 5126 RVA: 0x0003A9D5 File Offset: 0x00038BD5
		public static int DeleteInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			return ProfileManager.Provider.DeleteInactiveProfiles(authenticationOption, userInactiveSinceDate);
		}

		/// <summary>Gets the number of profiles in the data source.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <returns>The number of profiles in the data source.</returns>
		// Token: 0x06001407 RID: 5127 RVA: 0x0003A9E4 File Offset: 0x00038BE4
		public static int GetNumberOfProfiles(ProfileAuthenticationOption authenticationOption)
		{
			return ProfileManager.Provider.GetNumberOfInactiveProfiles(authenticationOption, DateTime.Now.AddDays(1.0));
		}

		/// <summary>Gets the number of profiles in which the last activity date occurred on or before the specified date.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> object that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>The number of profiles in the data source for which the last activity date occurred before the specified date and time.</returns>
		// Token: 0x06001408 RID: 5128 RVA: 0x0003AA12 File Offset: 0x00038C12
		public static int GetNumberOfInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			return ProfileManager.Provider.GetNumberOfInactiveProfiles(authenticationOption, userInactiveSinceDate);
		}

		/// <summary>Retrieves user profile data for profiles in the data source.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for all of the profiles in the data source.</returns>
		// Token: 0x06001409 RID: 5129 RVA: 0x0003AA20 File Offset: 0x00038C20
		public static ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption)
		{
			int num;
			return ProfileManager.Provider.GetAllProfiles(authenticationOption, 0, int.MaxValue, out num);
		}

		/// <summary>Retrieves pages of user profile data.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for all of the profiles in the data source.</returns>
		// Token: 0x0600140A RID: 5130 RVA: 0x0003AA40 File Offset: 0x00038C40
		public static ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption, int pageIndex, int pageSize, out int totalRecords)
		{
			return ProfileManager.Provider.GetAllProfiles(authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves all user profile data for profiles in which the last activity date occurred on or before the specified date and time.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information about the inactive profiles.</returns>
		// Token: 0x0600140B RID: 5131 RVA: 0x0003AA50 File Offset: 0x00038C50
		public static ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			int num;
			return ProfileManager.Provider.GetAllInactiveProfiles(authenticationOption, userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		/// <summary>Retrieves a page of <see cref="T:System.Web.Profile.ProfileInfo" /> objects for user profiles in which the last activity date occurred on or before the specified date and time.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information about the inactive profiles.</returns>
		// Token: 0x0600140C RID: 5132 RVA: 0x0003AA71 File Offset: 0x00038C71
		public static ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			return ProfileManager.Provider.GetAllInactiveProfiles(authenticationOption, userInactiveSinceDate, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves all profile information for profiles in which the user name matches the specified name.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" />  enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="usernameToMatch">The user name for which to search.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for profiles where the user name matches the supplied <paramref name="usernameToMatch" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("").</exception>
		// Token: 0x0600140D RID: 5133 RVA: 0x0003AA84 File Offset: 0x00038C84
		public static ProfileInfoCollection FindProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num;
			return ProfileManager.Provider.FindProfilesByUserName(authenticationOption, usernameToMatch, 0, int.MaxValue, out num);
		}

		/// <summary>Retrieves profile information in pages of data for profiles in which the user name matches the specified name.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" />  enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="usernameToMatch">The user name for which to search.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for profiles where the user name matches the supplied <paramref name="usernameToMatch" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("").- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x0600140E RID: 5134 RVA: 0x0003AAB8 File Offset: 0x00038CB8
		public static ProfileInfoCollection FindProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			return ProfileManager.Provider.FindProfilesByUserName(authenticationOption, usernameToMatch, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves profile information for all profiles in which the last activity date occurred on or before the specified date and time and the user name for the profile matches the specified name.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" />  enumeration values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="usernameToMatch">The user name for which to search.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for inactive profiles in which the user name matches the supplied <paramref name="usernameToMatch" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("").</exception>
		// Token: 0x0600140F RID: 5135 RVA: 0x0003AB18 File Offset: 0x00038D18
		public static ProfileInfoCollection FindInactiveProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, DateTime userInactiveSinceDate)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num;
			return ProfileManager.Provider.FindInactiveProfilesByUserName(authenticationOption, usernameToMatch, userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		/// <summary>Retrieves profile information in pages of data for profiles in which the last activity date occurred on or before the specified date and time and the user name for the profile matches the specified name.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" />  values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="usernameToMatch">The user name for which to search.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for inactive profiles where the user name matches the supplied <paramref name="usernameToMatch" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("").- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001410 RID: 5136 RVA: 0x0003AB4C File Offset: 0x00038D4C
		public static ProfileInfoCollection FindInactiveProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			return ProfileManager.Provider.FindInactiveProfilesByUserName(authenticationOption, usernameToMatch, userInactiveSinceDate, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Gets a value indicating whether the user profile is enabled for the application.</summary>
		/// <returns>
		///     <see langword="true" /> if the user profile is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x0003ABAE File Offset: 0x00038DAE
		public static bool Enabled
		{
			get
			{
				if (!ProfileManager.s_Initialized && !ProfileManager.s_InitializedEnabled)
				{
					ProfileManager.InitializeEnabled(false);
				}
				return ProfileManager.s_Enabled;
			}
		}

		/// <summary>Gets or sets the name of the application for which to store and retrieve profile information.</summary>
		/// <returns>The name of the application for which to store and retrieve profile information.</returns>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0003ABC9 File Offset: 0x00038DC9
		// (set) Token: 0x06001413 RID: 5139 RVA: 0x0003ABD5 File Offset: 0x00038DD5
		public static string ApplicationName
		{
			get
			{
				return ProfileManager.Provider.ApplicationName;
			}
			set
			{
				ProfileManager.Provider.ApplicationName = value;
			}
		}

		/// <summary>Gets a value indicating whether the user profile will be automatically saved at the end of the execution of an ASP.NET page.</summary>
		/// <returns>
		///     <see langword="true" /> if the user profile will be automatically saved at the end of the execution of an ASP.NET page; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to get the <see cref="P:System.Web.Profile.ProfileManager.AutomaticSaveEnabled" /> property value without at least <see cref="F:System.Web.AspNetHostingPermissionLevel.Medium" /> permission.</exception>
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001414 RID: 5140 RVA: 0x0003ABE2 File Offset: 0x00038DE2
		public static bool AutomaticSaveEnabled
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.InitializeEnabled(false);
				return ProfileManager.s_AutomaticSaveEnabled;
			}
		}

		/// <summary>Gets a reference to the default profile provider for the application.</summary>
		/// <returns>The default profile provider for the application.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to get the <see cref="P:System.Web.Profile.ProfileManager.Provider" /> property value without at least <see cref="F:System.Web.AspNetHostingPermissionLevel.Medium" /> permission.</exception>
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x0003ABFE File Offset: 0x00038DFE
		public static ProfileProvider Provider
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.Initialize(true);
				if (ProfileManager.s_Provider == null)
				{
					throw new InvalidOperationException(SR.GetString("Profile_default_provider_not_found"));
				}
				return ProfileManager.s_Provider;
			}
		}

		/// <summary>Gets a collection of the profile providers for the ASP.NET application.</summary>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileProviderCollection" /> of the profile providers configured for the ASP.NET application.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to get the <see cref="P:System.Web.Profile.ProfileManager.Providers" /> property value without at least <see cref="F:System.Web.AspNetHostingPermissionLevel.Medium" /> permission.</exception>
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001416 RID: 5142 RVA: 0x0003AC31 File Offset: 0x00038E31
		public static ProfileProviderCollection Providers
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.Initialize(true);
				return ProfileManager.s_Providers;
			}
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0003AC50 File Offset: 0x00038E50
		private static void InitializeEnabled(bool initProviders)
		{
			if (!ProfileManager.s_Initialized || !ProfileManager.s_InitializedProviders || !ProfileManager.s_InitializeDefaultProvider)
			{
				object obj = ProfileManager.s_Lock;
				lock (obj)
				{
					if (!ProfileManager.s_Initialized || !ProfileManager.s_InitializedProviders || !ProfileManager.s_InitializeDefaultProvider)
					{
						try
						{
							ProfileSection profileAppConfig = MTConfigUtil.GetProfileAppConfig();
							if (!ProfileManager.s_InitializedEnabled)
							{
								ProfileManager.s_Enabled = profileAppConfig.Enabled && HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low);
								ProfileManager.s_AutomaticSaveEnabled = ProfileManager.s_Enabled && profileAppConfig.AutomaticSaveEnabled;
								ProfileManager.s_InitializedEnabled = true;
							}
							if (initProviders && ProfileManager.s_Enabled && (!ProfileManager.s_InitializedProviders || !ProfileManager.s_InitializeDefaultProvider))
							{
								ProfileManager.InitProviders(profileAppConfig);
							}
						}
						catch (Exception ex)
						{
							ProfileManager.s_InitException = ex;
						}
						ProfileManager.s_Initialized = true;
					}
				}
			}
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0003AD34 File Offset: 0x00038F34
		private static void Initialize(bool throwIfNotEnabled)
		{
			ProfileManager.InitializeEnabled(true);
			if (ProfileManager.s_InitException != null)
			{
				throw ProfileManager.s_InitException;
			}
			if (throwIfNotEnabled && !ProfileManager.s_Enabled)
			{
				throw new ProviderException(SR.GetString("Profile_not_enabled"));
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0003AD64 File Offset: 0x00038F64
		private static void InitProviders(ProfileSection config)
		{
			if (!ProfileManager.s_InitializedProviders)
			{
				ProfileManager.s_Providers = new ProfileProviderCollection();
				if (config.Providers != null)
				{
					ProvidersHelper.InstantiateProviders(config.Providers, ProfileManager.s_Providers, typeof(ProfileProvider));
				}
				ProfileManager.s_InitializedProviders = true;
			}
			bool flag = !HostingEnvironment.IsHosted || BuildManager.PreStartInitStage == PreStartInitStage.AfterPreStartInit;
			if (!ProfileManager.s_InitializeDefaultProvider && flag)
			{
				ProfileManager.s_Providers.SetReadOnly();
				if (config.DefaultProvider == null)
				{
					throw new ProviderException(SR.GetString("Profile_default_provider_not_specified"));
				}
				ProfileManager.s_Provider = ProfileManager.s_Providers[config.DefaultProvider];
				if (ProfileManager.s_Provider == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Profile_default_provider_not_found"), config.ElementInformation.Properties["providers"].Source, config.ElementInformation.Properties["providers"].LineNumber);
				}
				ProfileManager.s_InitializeDefaultProvider = true;
			}
		}

		// Token: 0x04001513 RID: 5395
		private static ProfilePropertySettingsCollection s_dynamicProperties = new ProfilePropertySettingsCollection();

		// Token: 0x04001514 RID: 5396
		private static ProfileProvider s_Provider;

		// Token: 0x04001515 RID: 5397
		private static ProfileProviderCollection s_Providers;

		// Token: 0x04001516 RID: 5398
		private static bool s_Enabled;

		// Token: 0x04001517 RID: 5399
		private static bool s_Initialized;

		// Token: 0x04001518 RID: 5400
		private static bool s_InitializedProviders;

		// Token: 0x04001519 RID: 5401
		private static bool s_InitializeDefaultProvider;

		// Token: 0x0400151A RID: 5402
		private static object s_Lock = new object();

		// Token: 0x0400151B RID: 5403
		private static Exception s_InitException;

		// Token: 0x0400151C RID: 5404
		private static bool s_InitializedEnabled;

		// Token: 0x0400151D RID: 5405
		private static bool s_AutomaticSaveEnabled;
	}
}
