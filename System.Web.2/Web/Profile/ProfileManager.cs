using System;
using System.Configuration;
using System.Configuration.Provider;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Profile
{
	// Token: 0x0200030B RID: 779
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static class ProfileManager
	{
		// Token: 0x0600266B RID: 9835 RVA: 0x000A4D08 File Offset: 0x000A3D08
		public static bool DeleteProfile(string username)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return ProfileManager.Provider.DeleteProfiles(new string[] { username }) != 0;
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x000A4D44 File Offset: 0x000A3D44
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

		// Token: 0x0600266D RID: 9837 RVA: 0x000A4DF4 File Offset: 0x000A3DF4
		public static int DeleteProfiles(string[] usernames)
		{
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 0, "usernames");
			return ProfileManager.Provider.DeleteProfiles(usernames);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000A4E11 File Offset: 0x000A3E11
		public static int DeleteInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			return ProfileManager.Provider.DeleteInactiveProfiles(authenticationOption, userInactiveSinceDate);
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x000A4E20 File Offset: 0x000A3E20
		public static int GetNumberOfProfiles(ProfileAuthenticationOption authenticationOption)
		{
			return ProfileManager.Provider.GetNumberOfInactiveProfiles(authenticationOption, DateTime.Now.AddDays(1.0));
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x000A4E4E File Offset: 0x000A3E4E
		public static int GetNumberOfInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			return ProfileManager.Provider.GetNumberOfInactiveProfiles(authenticationOption, userInactiveSinceDate);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x000A4E5C File Offset: 0x000A3E5C
		public static ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption)
		{
			int num;
			return ProfileManager.Provider.GetAllProfiles(authenticationOption, 0, int.MaxValue, out num);
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x000A4E7C File Offset: 0x000A3E7C
		public static ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption, int pageIndex, int pageSize, out int totalRecords)
		{
			return ProfileManager.Provider.GetAllProfiles(authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000A4E8C File Offset: 0x000A3E8C
		public static ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			int num;
			return ProfileManager.Provider.GetAllInactiveProfiles(authenticationOption, userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000A4EAD File Offset: 0x000A3EAD
		public static ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			return ProfileManager.Provider.GetAllInactiveProfiles(authenticationOption, userInactiveSinceDate, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000A4EC0 File Offset: 0x000A3EC0
		public static ProfileInfoCollection FindProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num;
			return ProfileManager.Provider.FindProfilesByUserName(authenticationOption, usernameToMatch, 0, int.MaxValue, out num);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000A4EF4 File Offset: 0x000A3EF4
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

		// Token: 0x06002677 RID: 9847 RVA: 0x000A4F54 File Offset: 0x000A3F54
		public static ProfileInfoCollection FindInactiveProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, DateTime userInactiveSinceDate)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num;
			return ProfileManager.Provider.FindInactiveProfilesByUserName(authenticationOption, usernameToMatch, userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000A4F88 File Offset: 0x000A3F88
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

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002679 RID: 9849 RVA: 0x000A4FEA File Offset: 0x000A3FEA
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

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x000A5005 File Offset: 0x000A4005
		// (set) Token: 0x0600267B RID: 9851 RVA: 0x000A5011 File Offset: 0x000A4011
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

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x000A501E File Offset: 0x000A401E
		public static bool AutomaticSaveEnabled
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.InitializeEnabled(false);
				return ProfileManager.s_AutomaticSaveEnabled;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600267D RID: 9853 RVA: 0x000A503A File Offset: 0x000A403A
		public static ProfileProvider Provider
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.Initialize(true);
				return ProfileManager.s_Provider;
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x000A5056 File Offset: 0x000A4056
		public static ProfileProviderCollection Providers
		{
			get
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
				ProfileManager.Initialize(true);
				return ProfileManager.s_Providers;
			}
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000A5074 File Offset: 0x000A4074
		private static void InitializeEnabled(bool initProviders)
		{
			if (!ProfileManager.s_Initialized || !ProfileManager.s_InitializedProviders)
			{
				lock (ProfileManager.s_Lock)
				{
					if (ProfileManager.s_Initialized)
					{
						if (ProfileManager.s_InitializedProviders)
						{
							goto IL_00A0;
						}
					}
					try
					{
						ProfileSection profile = RuntimeConfig.GetAppConfig().Profile;
						if (!ProfileManager.s_InitializedEnabled)
						{
							ProfileManager.s_Enabled = profile.Enabled && HttpRuntime.HasAspNetHostingPermission(AspNetHostingPermissionLevel.Low);
							ProfileManager.s_AutomaticSaveEnabled = ProfileManager.s_Enabled && profile.AutomaticSaveEnabled;
							ProfileManager.s_InitializedEnabled = true;
						}
						if (initProviders && ProfileManager.s_Enabled && !ProfileManager.s_InitializedProviders)
						{
							ProfileManager.InitProviders(profile);
							ProfileManager.s_InitializedProviders = true;
						}
					}
					catch (Exception ex)
					{
						ProfileManager.s_InitException = ex;
					}
					ProfileManager.s_Initialized = true;
					IL_00A0:;
				}
			}
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000A5148 File Offset: 0x000A4148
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

		// Token: 0x06002681 RID: 9857 RVA: 0x000A5178 File Offset: 0x000A4178
		private static void InitProviders(ProfileSection config)
		{
			ProfileManager.s_Providers = new ProfileProviderCollection();
			if (config.Providers != null)
			{
				ProvidersHelper.InstantiateProviders(config.Providers, ProfileManager.s_Providers, typeof(ProfileProvider));
			}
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
		}

		// Token: 0x04001DC2 RID: 7618
		private static ProfileProvider s_Provider;

		// Token: 0x04001DC3 RID: 7619
		private static ProfileProviderCollection s_Providers;

		// Token: 0x04001DC4 RID: 7620
		private static bool s_Enabled;

		// Token: 0x04001DC5 RID: 7621
		private static bool s_Initialized;

		// Token: 0x04001DC6 RID: 7622
		private static bool s_InitializedProviders;

		// Token: 0x04001DC7 RID: 7623
		private static object s_Lock = new object();

		// Token: 0x04001DC8 RID: 7624
		private static Exception s_InitException;

		// Token: 0x04001DC9 RID: 7625
		private static bool s_InitializedEnabled;

		// Token: 0x04001DCA RID: 7626
		private static bool s_AutomaticSaveEnabled;
	}
}
