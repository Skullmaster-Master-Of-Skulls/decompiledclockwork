using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Implements management and administrative functionality for Web Parts personalization. This class cannot be inherited. </summary>
	// Token: 0x02000556 RID: 1366
	public static class PersonalizationAdministration
	{
		/// <summary>Gets or sets the name of the application specified by the provider.</summary>
		/// <returns>The application name. </returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x0600455F RID: 17759 RVA: 0x000E4CE7 File Offset: 0x000E2EE7
		// (set) Token: 0x06004560 RID: 17760 RVA: 0x000E4CF3 File Offset: 0x000E2EF3
		public static string ApplicationName
		{
			get
			{
				return PersonalizationAdministration.Provider.ApplicationName;
			}
			set
			{
				PersonalizationAdministration.Provider.ApplicationName = value;
			}
		}

		/// <summary>Returns an instance of the default personalization provider.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationProvider" /> of the default provider.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06004561 RID: 17761 RVA: 0x000E4D00 File Offset: 0x000E2F00
		public static PersonalizationProvider Provider
		{
			get
			{
				PersonalizationAdministration.Initialize();
				return PersonalizationAdministration._provider;
			}
		}

		/// <summary>Returns a collection of personalization providers indexed by name.</summary>
		/// <returns>A read-only <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationProviderCollection" /> that contains the personalization providers available to the application.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x000E4D0C File Offset: 0x000E2F0C
		public static PersonalizationProviderCollection Providers
		{
			get
			{
				PersonalizationAdministration.Initialize();
				return PersonalizationAdministration._providers;
			}
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x000E4D18 File Offset: 0x000E2F18
		private static void Initialize()
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (PersonalizationAdministration._initialized)
			{
				return;
			}
			object initializationLock = PersonalizationAdministration._initializationLock;
			lock (initializationLock)
			{
				if (!PersonalizationAdministration._initialized)
				{
					WebPartsSection webParts = RuntimeConfig.GetAppConfig().WebParts;
					WebPartsPersonalization personalization = webParts.Personalization;
					PersonalizationAdministration._providers = new PersonalizationProviderCollection();
					ProvidersHelper.InstantiateProviders(personalization.Providers, PersonalizationAdministration._providers, typeof(PersonalizationProvider));
					PersonalizationAdministration._providers.SetReadOnly();
					PersonalizationAdministration._provider = PersonalizationAdministration._providers[personalization.DefaultProvider];
					if (PersonalizationAdministration._provider == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_provider_must_exist", new object[] { personalization.DefaultProvider }), personalization.ElementInformation.Properties["defaultProvider"].Source, personalization.ElementInformation.Properties["defaultProvider"].LineNumber);
					}
					PersonalizationAdministration._initialized = true;
				}
			}
		}

		/// <summary>Resets all personalization data in the underlying data store by deleting all rows associated with the specified scope.</summary>
		/// <param name="scope">The scope associated with the personalization data to be deleted.</param>
		/// <returns>The number of items that were reset.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count of affected rows.</exception>
		// Token: 0x06004564 RID: 17764 RVA: 0x000E4E2C File Offset: 0x000E302C
		public static int ResetAllState(PersonalizationScope scope)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			return PersonalizationAdministration.ResetStatePrivate(scope, null, null);
		}

		/// <summary>Resets personalization data in the underlying data store, based on the items contained in the collection.</summary>
		/// <param name="data">A collection of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" /> objects indicating what data should be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="data" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="data" /> is an empty collection.-or-An element of the collection is <see langword="null" />.-or-The path value of a <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> instance in the collection is <see langword="null" /> or an empty string ("").-or-The <paramref name="user" /> value of a <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> instance in the collection is <see langword="null" />, an empty string, or contains commas.-or-The provider for a personalization provider defined in configuration is not of the correct type.-or-The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.-or-The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x06004565 RID: 17765 RVA: 0x000E4E3C File Offset: 0x000E303C
		public static int ResetState(PersonalizationStateInfoCollection data)
		{
			int num = 0;
			PersonalizationProviderHelper.CheckNullEntries(data, "data");
			StringCollection stringCollection = null;
			foreach (object obj in data)
			{
				PersonalizationStateInfo personalizationStateInfo = (PersonalizationStateInfo)obj;
				UserPersonalizationStateInfo userPersonalizationStateInfo = personalizationStateInfo as UserPersonalizationStateInfo;
				if (userPersonalizationStateInfo != null)
				{
					if (PersonalizationAdministration.ResetUserState(userPersonalizationStateInfo.Path, userPersonalizationStateInfo.Username))
					{
						num++;
					}
				}
				else
				{
					if (stringCollection == null)
					{
						stringCollection = new StringCollection();
					}
					stringCollection.Add(personalizationStateInfo.Path);
				}
			}
			if (stringCollection != null)
			{
				string[] array = new string[stringCollection.Count];
				stringCollection.CopyTo(array, 0);
				num += PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.Shared, array, null);
			}
			return num;
		}

		/// <summary>Resets shared state in the underlying data store for the specified path.</summary>
		/// <param name="path">The path to the page associated with the personalization state information to be reset.</param>
		/// <returns>
		///     <see langword="true" /> if personalization shared state was reset; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an empty string ("") after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was either a negative number or was greater than one.</exception>
		// Token: 0x06004566 RID: 17766 RVA: 0x000E4F00 File Offset: 0x000E3100
		public static bool ResetSharedState(string path)
		{
			path = StringUtil.CheckAndTrimString(path, "path");
			string[] array = new string[] { path };
			int num = PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.Shared, array, null);
			if (num > 1)
			{
				throw new HttpException(SR.GetString("PersonalizationAdmin_UnexpectedResetSharedStateReturnValue", new object[] { num.ToString(CultureInfo.CurrentCulture) }));
			}
			return num == 1;
		}

		/// <summary>Resets shared state in the underlying data store for the specified paths.</summary>
		/// <param name="paths">The paths to the pages associated with the personalization state information to be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="paths" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="paths" /> is a zero-length array.- or -A member of <paramref name="paths" /> is either <see langword="null" /> or an empty string ("") after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x06004567 RID: 17767 RVA: 0x000E4F5B File Offset: 0x000E315B
		public static int ResetSharedState(string[] paths)
		{
			paths = PersonalizationProviderHelper.CheckAndTrimNonEmptyStringEntries(paths, "paths", true, false, -1);
			return PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.Shared, paths, null);
		}

		/// <summary>Resets all per-user state in the underlying data store for the specified path.</summary>
		/// <param name="path">The path to the page associated with the personalization state information to be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an empty string ("").- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x06004568 RID: 17768 RVA: 0x000E4F78 File Offset: 0x000E3178
		public static int ResetUserState(string path)
		{
			path = StringUtil.CheckAndTrimString(path, "path");
			string[] array = new string[] { path };
			return PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.User, array, null);
		}

		/// <summary>Resets all per-user state in the underlying data store for the specified paths.</summary>
		/// <param name="usernames">An array of user names whose per-user data should be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernames" /> is a zero-length array.- or -A member of <paramref name="usernames" /> is either <see langword="null" />, contains commas, or is an empty string ("") after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x06004569 RID: 17769 RVA: 0x000E4FA5 File Offset: 0x000E31A5
		public static int ResetUserState(string[] usernames)
		{
			usernames = PersonalizationProviderHelper.CheckAndTrimNonEmptyStringEntries(usernames, "usernames", true, true, -1);
			return PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.User, null, usernames);
		}

		/// <summary>Resets per-user state in the underlying data store for the specified combination of user name and path.</summary>
		/// <param name="path">The path to the page associated with the personalization state information to be reset.</param>
		/// <param name="username">The user name associated with the personalization data to be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> or <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> or <paramref name="username" /> is an empty string ("") after trimming.- or -
		///         <paramref name="username" /> contains commas.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x0600456A RID: 17770 RVA: 0x000E4FC0 File Offset: 0x000E31C0
		public static bool ResetUserState(string path, string username)
		{
			path = StringUtil.CheckAndTrimString(path, "path");
			username = PersonalizationProviderHelper.CheckAndTrimStringWithoutCommas(username, "username");
			string[] array = new string[] { path };
			string[] array2 = new string[] { username };
			int num = PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.User, array, array2);
			if (num > 1)
			{
				throw new HttpException(SR.GetString("PersonalizationAdmin_UnexpectedResetUserStateReturnValue", new object[] { num.ToString(CultureInfo.CurrentCulture) }));
			}
			return num == 1;
		}

		/// <summary>Resets per-user state in the underlying data store for the page and users specified.</summary>
		/// <param name="path">The path to the page associated with the personalization state information to be reset.</param>
		/// <param name="usernames">The user names associated with the personalization data to be reset.</param>
		/// <returns>The number of rows that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> or <paramref name="usernames" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an empty string ("") after trimming.- or -A member of <paramref name="usernames" /> is <see langword="null" />, an empty string after trimming, or contains commas.- or -
		///         <paramref name="usernames" /> is a zero-length array.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider indicated that the number of deleted rows was a negative number.</exception>
		// Token: 0x0600456B RID: 17771 RVA: 0x000E5034 File Offset: 0x000E3234
		public static int ResetUserState(string path, string[] usernames)
		{
			path = StringUtil.CheckAndTrimString(path, "path");
			usernames = PersonalizationProviderHelper.CheckAndTrimNonEmptyStringEntries(usernames, "usernames", true, true, -1);
			string[] array = new string[] { path };
			return PersonalizationAdministration.ResetStatePrivate(PersonalizationScope.User, array, usernames);
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x000E5074 File Offset: 0x000E3274
		private static int ResetStatePrivate(PersonalizationScope scope, string[] paths, string[] usernames)
		{
			PersonalizationAdministration.Initialize();
			int num = PersonalizationAdministration._provider.ResetState(scope, paths, usernames);
			PersonalizationProviderHelper.CheckNegativeReturnedInteger(num, "ResetState");
			return num;
		}

		/// <summary>Resets all per-user personalization state information in the underlying data store, based on the specified parameter.</summary>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <returns>The number of rows in the underlying data store that were reset.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x0600456D RID: 17773 RVA: 0x000E50A0 File Offset: 0x000E32A0
		public static int ResetInactiveUserState(DateTime userInactiveSinceDate)
		{
			return PersonalizationAdministration.ResetInactiveUserStatePrivate(null, userInactiveSinceDate);
		}

		/// <summary>Resets all per-user state information in the underlying data store for inactive users, based on the specified parameters.</summary>
		/// <param name="path">The path to the page associated with the personalization state information to be reset.</param>
		/// <param name="userInactiveSinceDate">The last active date to be used in resetting user state personalization items.</param>
		/// <returns>The number of rows in the underlying data store that were reset.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an empty string ("") after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x0600456E RID: 17774 RVA: 0x000E50A9 File Offset: 0x000E32A9
		public static int ResetInactiveUserState(string path, DateTime userInactiveSinceDate)
		{
			path = StringUtil.CheckAndTrimString(path, "path");
			return PersonalizationAdministration.ResetInactiveUserStatePrivate(path, userInactiveSinceDate);
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x000E50C0 File Offset: 0x000E32C0
		private static int ResetInactiveUserStatePrivate(string path, DateTime userInactiveSinceDate)
		{
			PersonalizationAdministration.Initialize();
			int num = PersonalizationAdministration._provider.ResetUserState(path, userInactiveSinceDate);
			PersonalizationProviderHelper.CheckNegativeReturnedInteger(num, "ResetUserState");
			return num;
		}

		/// <summary>Returns a count of the personalization state items in the underlying data store that exist for the specified scope.</summary>
		/// <param name="scope">The scope of the personalization state items to retrieve.</param>
		/// <returns>The number of personalization state items for the specified scope.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x06004570 RID: 17776 RVA: 0x000E50EB File Offset: 0x000E32EB
		public static int GetCountOfState(PersonalizationScope scope)
		{
			return PersonalizationAdministration.GetCountOfState(scope, null);
		}

		/// <summary>Returns a count of the personalization state items in the underlying data store that exist for the specified parameters.</summary>
		/// <param name="scope">The scope of the personalization state items to retrieve.</param>
		/// <param name="pathToMatch">The path to the page with personalization state items to retrieve.</param>
		/// <returns>The number of personalization state items for the specified scope.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.- or -
		///         <paramref name="pathToMatch" />, after trimming, is an empty string ("").- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x06004571 RID: 17777 RVA: 0x000E50F4 File Offset: 0x000E32F4
		public static int GetCountOfState(PersonalizationScope scope, string pathToMatch)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			pathToMatch = StringUtil.CheckAndTrimString(pathToMatch, "pathToMatch", false);
			return PersonalizationAdministration.GetCountOfStatePrivate(scope, new PersonalizationStateQuery
			{
				PathToMatch = pathToMatch
			});
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x000E512C File Offset: 0x000E332C
		private static int GetCountOfStatePrivate(PersonalizationScope scope, PersonalizationStateQuery stateQuery)
		{
			PersonalizationAdministration.Initialize();
			int countOfState = PersonalizationAdministration._provider.GetCountOfState(scope, stateQuery);
			PersonalizationProviderHelper.CheckNegativeReturnedInteger(countOfState, "GetCountOfState");
			return countOfState;
		}

		/// <summary>Returns a count of the personalization state items in the underlying data store that exist for the specified user.</summary>
		/// <param name="usernameToMatch">The user name associated with the personalization state information to retrieve.</param>
		/// <returns>The number of personalization state items for the specified user.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("") after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x06004573 RID: 17779 RVA: 0x000E5158 File Offset: 0x000E3358
		public static int GetCountOfUserState(string usernameToMatch)
		{
			usernameToMatch = StringUtil.CheckAndTrimString(usernameToMatch, "usernameToMatch", false);
			return PersonalizationAdministration.GetCountOfStatePrivate(PersonalizationScope.User, new PersonalizationStateQuery
			{
				UsernameToMatch = usernameToMatch
			});
		}

		/// <summary>Returns a count of the per-user personalization items in the underlying data store for inactive users, based on the parameter specified.</summary>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <returns>The number of personalization items for inactive users.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x06004574 RID: 17780 RVA: 0x000E5187 File Offset: 0x000E3387
		public static int GetCountOfInactiveUserState(DateTime userInactiveSinceDate)
		{
			return PersonalizationAdministration.GetCountOfInactiveUserState(null, userInactiveSinceDate);
		}

		/// <summary>Returns a count of the per-user personalization items in the underlying data store for inactive users, based on the specified parameters.</summary>
		/// <param name="pathToMatch">The path to the page with personalization state items to retrieve.</param>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <returns>The count of the per-user personalization items in the underlying data store for inactive users.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" />, after trimming, is an empty string ("").- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.Web.HttpException">The default provider returned a negative number for the count.</exception>
		// Token: 0x06004575 RID: 17781 RVA: 0x000E5190 File Offset: 0x000E3390
		public static int GetCountOfInactiveUserState(string pathToMatch, DateTime userInactiveSinceDate)
		{
			pathToMatch = StringUtil.CheckAndTrimString(pathToMatch, "pathToMatch", false);
			return PersonalizationAdministration.GetCountOfStatePrivate(PersonalizationScope.User, new PersonalizationStateQuery
			{
				PathToMatch = pathToMatch,
				UserInactiveSinceDate = userInactiveSinceDate
			});
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x000E51C6 File Offset: 0x000E33C6
		private static PersonalizationStateInfoCollection FindStatePrivate(PersonalizationScope scope, PersonalizationStateQuery stateQuery, int pageIndex, int pageSize, out int totalRecords)
		{
			PersonalizationAdministration.Initialize();
			return PersonalizationAdministration._provider.FindState(scope, stateQuery, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Returns a collection of all personalization state information from the underlying data store for the requested personalization scope.</summary>
		/// <param name="scope">The scope of the personalization information to be retrieved.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> containing state information for the specified scope.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x06004577 RID: 17783 RVA: 0x000E51E0 File Offset: 0x000E33E0
		public static PersonalizationStateInfoCollection GetAllState(PersonalizationScope scope)
		{
			int num;
			return PersonalizationAdministration.GetAllState(scope, 0, int.MaxValue, out num);
		}

		/// <summary>Returns a subset of all personalization state information from the underlying data store, based on the specified parameters.</summary>
		/// <param name="scope">The scope of the personalization information to be retrieved.</param>
		/// <param name="pageIndex">The zero-based index of the page of results to return. </param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> containing state information for the specified scope and parameters.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> exceeds <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is not a valid member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x06004578 RID: 17784 RVA: 0x000E51FB File Offset: 0x000E33FB
		public static PersonalizationStateInfoCollection GetAllState(PersonalizationScope scope, int pageIndex, int pageSize, out int totalRecords)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			return PersonalizationAdministration.FindStatePrivate(scope, null, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Returns a collection of all per-user personalization state information associated with inactive users, based on the specified date.</summary>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <returns>A collection of <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> instances.</returns>
		/// <exception cref="T:System.ArgumentException">The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x06004579 RID: 17785 RVA: 0x000E5214 File Offset: 0x000E3414
		public static PersonalizationStateInfoCollection GetAllInactiveUserState(DateTime userInactiveSinceDate)
		{
			int num;
			return PersonalizationAdministration.GetAllInactiveUserState(userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		/// <summary>Returns a subset of all per-user personalization state information associated with inactive users, based on the specified parameters.</summary>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <param name="pageIndex">The zero-based index of the page of results to return. </param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A collection of <see cref="T:System.Web.UI.WebControls.WebParts.UserPersonalizationStateInfo" /> instances.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.- or -The combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> exceeds <see cref="F:System.Int32.MaxValue" />.- or -The provider for a personalization provider defined in configuration is not of the correct type.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457A RID: 17786 RVA: 0x000E5230 File Offset: 0x000E3430
		public static PersonalizationStateInfoCollection GetAllInactiveUserState(DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			return PersonalizationAdministration.FindStatePrivate(PersonalizationScope.User, new PersonalizationStateQuery
			{
				UserInactiveSinceDate = userInactiveSinceDate
			}, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Returns a collection of shared personalization state information based on the specified path.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains shared personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> is an empty string ("") either before or after trimming.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457B RID: 17787 RVA: 0x000E525C File Offset: 0x000E345C
		public static PersonalizationStateInfoCollection FindSharedState(string pathToMatch)
		{
			int num;
			return PersonalizationAdministration.FindSharedState(pathToMatch, 0, int.MaxValue, out num);
		}

		/// <summary>Returns a collection of shared personalization state information based on the specified parameters.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <param name="pageIndex">The zero-based index of the page of results to return. </param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains shared personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> before or after trimming is an empty string ("").- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.- or -The combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> exceeds <see cref="F:System.Int32.MaxValue" />.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457C RID: 17788 RVA: 0x000E5278 File Offset: 0x000E3478
		public static PersonalizationStateInfoCollection FindSharedState(string pathToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			pathToMatch = StringUtil.CheckAndTrimString(pathToMatch, "pathToMatch", false);
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			return PersonalizationAdministration.FindStatePrivate(PersonalizationScope.Shared, new PersonalizationStateQuery
			{
				PathToMatch = pathToMatch
			}, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Returns a collection of per-user personalization state information based on the user name and page path.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <param name="usernameToMatch">The user name to match that has personalization data associated with the page.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains per-user personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> or <paramref name="usernameToMatch" /> before or after trimming is an empty string ("").- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457D RID: 17789 RVA: 0x000E52B4 File Offset: 0x000E34B4
		public static PersonalizationStateInfoCollection FindUserState(string pathToMatch, string usernameToMatch)
		{
			int num;
			return PersonalizationAdministration.FindUserState(pathToMatch, usernameToMatch, 0, int.MaxValue, out num);
		}

		/// <summary>Returns a collection of per-user personalization state information based on the specified parameters.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <param name="usernameToMatch">The user name to match that has personalization data associated with the page.</param>
		/// <param name="pageIndex">The zero-based index of the page of results to return. </param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number or records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains per-user personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> or <paramref name="usernameToMatch" /> before or after trimming is an empty string ("").- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.-or-The combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> exceeds <see cref="F:System.Int32.MaxValue" />.- or - The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457E RID: 17790 RVA: 0x000E52D0 File Offset: 0x000E34D0
		public static PersonalizationStateInfoCollection FindUserState(string pathToMatch, string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			pathToMatch = StringUtil.CheckAndTrimString(pathToMatch, "pathToMatch", false);
			usernameToMatch = StringUtil.CheckAndTrimString(usernameToMatch, "usernameToMatch", false);
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			return PersonalizationAdministration.FindStatePrivate(PersonalizationScope.User, new PersonalizationStateQuery
			{
				PathToMatch = pathToMatch,
				UsernameToMatch = usernameToMatch
			}, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Returns a collection of per-user personalization state information for inactive users, based on the specified parameters.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <param name="usernameToMatch">The user name to match that has personalization data associated with the page.</param>
		/// <param name="userInactiveSinceDate">The last date a user's personalization information was accessed.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains per-user personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> or <paramref name="usernameToMatch" /> before or after trimming is an empty string ("").- or -The provider for a personalization provider defined in configuration is not of the correct type.- or - The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x0600457F RID: 17791 RVA: 0x000E5320 File Offset: 0x000E3520
		public static PersonalizationStateInfoCollection FindInactiveUserState(string pathToMatch, string usernameToMatch, DateTime userInactiveSinceDate)
		{
			int num;
			return PersonalizationAdministration.FindInactiveUserState(pathToMatch, usernameToMatch, userInactiveSinceDate, 0, int.MaxValue, out num);
		}

		/// <summary>Returns a collection of per-user personalization state information for inactive users, based on the specified parameters.</summary>
		/// <param name="pathToMatch">The path of the page to match.</param>
		/// <param name="usernameToMatch">The user name to match that has personalization data associated with the page.</param>
		/// <param name="userInactiveSinceDate">The last date personalization information was accessed.</param>
		/// <param name="pageIndex">The zero-based index of the page of results to return. </param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> that contains per-user personalization state information.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pathToMatch" /> or <paramref name="usernameToMatch" /> before or after trimming is an empty string ("").- or -
		///         <paramref name="pageIndex" /> is less than zero- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.- or -the combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> exceeds <see cref="F:System.Int32.MaxValue" />.- or -The provider for a personalization provider defined in configuration is not of the correct type.- or -The length of the string of any parameter is greater than 256 characters.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">A configuration exception occurred while attempting to create and initialize an instance of one of the configured personalization providers.- or -The default personalization provider defined in configuration could not be found.</exception>
		// Token: 0x06004580 RID: 17792 RVA: 0x000E5340 File Offset: 0x000E3540
		public static PersonalizationStateInfoCollection FindInactiveUserState(string pathToMatch, string usernameToMatch, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			pathToMatch = StringUtil.CheckAndTrimString(pathToMatch, "pathToMatch", false);
			usernameToMatch = StringUtil.CheckAndTrimString(usernameToMatch, "usernameToMatch", false);
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			return PersonalizationAdministration.FindStatePrivate(PersonalizationScope.User, new PersonalizationStateQuery
			{
				PathToMatch = pathToMatch,
				UsernameToMatch = usernameToMatch,
				UserInactiveSinceDate = userInactiveSinceDate
			}, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x04002667 RID: 9831
		private static readonly object _initializationLock = new object();

		// Token: 0x04002668 RID: 9832
		private static bool _initialized;

		// Token: 0x04002669 RID: 9833
		private static PersonalizationProvider _provider;

		// Token: 0x0400266A RID: 9834
		private static PersonalizationProviderCollection _providers;

		// Token: 0x0400266B RID: 9835
		internal static readonly DateTime DefaultInactiveSinceDate = DateTime.MaxValue;

		// Token: 0x0400266C RID: 9836
		private const int _defaultPageIndex = 0;

		// Token: 0x0400266D RID: 9837
		private const int _defaultPageSize = 2147483647;
	}
}
