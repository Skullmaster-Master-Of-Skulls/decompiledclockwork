using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Validates user credentials and manages user settings. This class cannot be inherited.</summary>
	// Token: 0x020005E7 RID: 1511
	public static class Membership
	{
		/// <summary>Gets a value indicating whether the current membership provider is configured to allow users to retrieve their passwords.</summary>
		/// <returns>
		///     <see langword="true" /> if the membership provider supports password retrieval; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06004C24 RID: 19492 RVA: 0x00104075 File Offset: 0x00102275
		public static bool EnablePasswordRetrieval
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.EnablePasswordRetrieval;
			}
		}

		/// <summary>Gets a value indicating whether the current membership provider is configured to allow users to reset their passwords.</summary>
		/// <returns>
		///     <see langword="true" /> if the membership provider supports password reset; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06004C25 RID: 19493 RVA: 0x00104086 File Offset: 0x00102286
		public static bool EnablePasswordReset
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.EnablePasswordReset;
			}
		}

		/// <summary>Gets a value indicating whether the default membership provider requires the user to answer a password question for password reset and retrieval.</summary>
		/// <returns>
		///     <see langword="true" /> if a password answer is required for password reset and retrieval; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06004C26 RID: 19494 RVA: 0x00104097 File Offset: 0x00102297
		public static bool RequiresQuestionAndAnswer
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.RequiresQuestionAndAnswer;
			}
		}

		/// <summary>Specifies the number of minutes after the last-activity date/time stamp for a user during which the user is considered online.</summary>
		/// <returns>The number of minutes after the last-activity date/time stamp for a user during which the user is considered online.</returns>
		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06004C27 RID: 19495 RVA: 0x001040A8 File Offset: 0x001022A8
		public static int UserIsOnlineTimeWindow
		{
			get
			{
				Membership.Initialize();
				return Membership.s_UserIsOnlineTimeWindow;
			}
		}

		/// <summary>Gets a collection of the membership providers for the ASP.NET application.</summary>
		/// <returns>A <see cref="T:System.Web.Security.MembershipProviderCollection" /> of the membership providers configured for the ASP.NET application.</returns>
		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06004C28 RID: 19496 RVA: 0x001040B4 File Offset: 0x001022B4
		public static MembershipProviderCollection Providers
		{
			get
			{
				Membership.Initialize();
				return Membership.s_Providers;
			}
		}

		/// <summary>Gets a reference to the default membership provider for the application.</summary>
		/// <returns>The default membership provider for the application exposed using the <see cref="T:System.Web.Security.MembershipProvider" /> abstract base class.</returns>
		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06004C29 RID: 19497 RVA: 0x001040C0 File Offset: 0x001022C0
		public static MembershipProvider Provider
		{
			get
			{
				Membership.Initialize();
				if (Membership.s_Provider == null)
				{
					throw new InvalidOperationException(SR.GetString("Def_membership_provider_not_found"));
				}
				return Membership.s_Provider;
			}
		}

		/// <summary>The identifier of the algorithm used to hash passwords.</summary>
		/// <returns>The identifier of the algorithm used to hash passwords, or blank to use the default hash algorithm.</returns>
		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06004C2A RID: 19498 RVA: 0x001040E3 File Offset: 0x001022E3
		public static string HashAlgorithmType
		{
			get
			{
				Membership.Initialize();
				return Membership.s_HashAlgorithmType;
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06004C2B RID: 19499 RVA: 0x001040EF File Offset: 0x001022EF
		internal static bool IsHashAlgorithmFromMembershipConfig
		{
			get
			{
				Membership.Initialize();
				return Membership.s_HashAlgorithmFromConfig;
			}
		}

		/// <summary>Gets the number of invalid password or password-answer attempts allowed before the membership user is locked out.</summary>
		/// <returns>The number of invalid password or password-answer attempts allowed before the membership user is locked out.</returns>
		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06004C2C RID: 19500 RVA: 0x001040FB File Offset: 0x001022FB
		public static int MaxInvalidPasswordAttempts
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MaxInvalidPasswordAttempts;
			}
		}

		/// <summary>Gets the time window between which consecutive failed attempts to provide a valid password or password answer are tracked.</summary>
		/// <returns>The time window, in minutes, during which consecutive failed attempts to provide a valid password or password answer are tracked. The default is 10 minutes. If the interval between the current failed attempt and the last failed attempt is greater than the <see cref="P:System.Web.Security.Membership.PasswordAttemptWindow" /> property setting, each failed attempt is treated as if it were the first failed attempt.</returns>
		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06004C2D RID: 19501 RVA: 0x0010410C File Offset: 0x0010230C
		public static int PasswordAttemptWindow
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.PasswordAttemptWindow;
			}
		}

		/// <summary>Gets the minimum length required for a password.</summary>
		/// <returns>The minimum length required for a password. </returns>
		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06004C2E RID: 19502 RVA: 0x0010411D File Offset: 0x0010231D
		public static int MinRequiredPasswordLength
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MinRequiredPasswordLength;
			}
		}

		/// <summary>Gets the minimum number of special characters that must be present in a valid password.</summary>
		/// <returns>The minimum number of special characters that must be present in a valid password.</returns>
		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06004C2F RID: 19503 RVA: 0x0010412E File Offset: 0x0010232E
		public static int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.MinRequiredNonAlphanumericCharacters;
			}
		}

		/// <summary>Gets the regular expression used to evaluate a password.</summary>
		/// <returns>A regular expression used to evaluate a password.</returns>
		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06004C30 RID: 19504 RVA: 0x0010413F File Offset: 0x0010233F
		public static string PasswordStrengthRegularExpression
		{
			get
			{
				Membership.Initialize();
				return Membership.Provider.PasswordStrengthRegularExpression;
			}
		}

		/// <summary>Gets or sets the name of the application.</summary>
		/// <returns>The name of the application.</returns>
		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06004C31 RID: 19505 RVA: 0x00104150 File Offset: 0x00102350
		// (set) Token: 0x06004C32 RID: 19506 RVA: 0x0010415C File Offset: 0x0010235C
		public static string ApplicationName
		{
			get
			{
				return Membership.Provider.ApplicationName;
			}
			set
			{
				Membership.Provider.ApplicationName = value;
			}
		}

		/// <summary>Adds a new user to the data store.</summary>
		/// <param name="username">The user name for the new user. </param>
		/// <param name="password">The password for the new user. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object for the newly created user.</returns>
		/// <exception cref="T:System.Web.Security.MembershipCreateUserException">The user was not created. Check the <see cref="P:System.Web.Security.MembershipCreateUserException.StatusCode" /> property for a <see cref="T:System.Web.Security.MembershipCreateStatus" /> value. </exception>
		// Token: 0x06004C33 RID: 19507 RVA: 0x00104169 File Offset: 0x00102369
		public static MembershipUser CreateUser(string username, string password)
		{
			return Membership.CreateUser(username, password, null);
		}

		/// <summary>Adds a new user with a specified e-mail address to the data store.</summary>
		/// <param name="username">The user name for the new user. </param>
		/// <param name="password">The password for the new user. </param>
		/// <param name="email">The e-mail address for the new user. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object for the newly created user.</returns>
		/// <exception cref="T:System.Web.Security.MembershipCreateUserException">The user was not created. Check the <see cref="P:System.Web.Security.MembershipCreateUserException.StatusCode" /> property for a <see cref="T:System.Web.Security.MembershipCreateStatus" /> value. </exception>
		// Token: 0x06004C34 RID: 19508 RVA: 0x00104174 File Offset: 0x00102374
		public static MembershipUser CreateUser(string username, string password, string email)
		{
			MembershipCreateStatus membershipCreateStatus;
			MembershipUser membershipUser = Membership.CreateUser(username, password, email, null, null, true, out membershipCreateStatus);
			if (membershipUser == null)
			{
				throw new MembershipCreateUserException(membershipCreateStatus);
			}
			return membershipUser;
		}

		/// <summary>Adds a new user with specified property values to the data store and returns a status parameter indicating that the user was successfully created or the reason the user creation failed.</summary>
		/// <param name="username">The user name for the new user. </param>
		/// <param name="password">The password for the new user. </param>
		/// <param name="email">The e-mail address for the new user. </param>
		/// <param name="passwordQuestion">The password-question value for the membership user.</param>
		/// <param name="passwordAnswer">The password-answer value for the membership user.</param>
		/// <param name="isApproved">A Boolean that indicates whether the new user is approved to log on.</param>
		/// <param name="status">A <see cref="T:System.Web.Security.MembershipCreateStatus" /> indicating that the user was created successfully or the reason that creation failed. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object for the newly created user. If no user was created, this method returns <see langword="null" />.</returns>
		// Token: 0x06004C35 RID: 19509 RVA: 0x0010419A File Offset: 0x0010239A
		public static MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, out MembershipCreateStatus status)
		{
			return Membership.CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, null, out status);
		}

		/// <summary>Adds a new user with specified property values and a unique identifier to the data store and returns a status parameter indicating that the user was successfully created or the reason the user creation failed.</summary>
		/// <param name="username">The user name for the new user.</param>
		/// <param name="password">The password for the new user.</param>
		/// <param name="email">The e-mail address for the new user.</param>
		/// <param name="passwordQuestion">The password-question value for the membership user.</param>
		/// <param name="passwordAnswer">The password-answer value for the membership user.</param>
		/// <param name="isApproved">A Boolean that indicates whether the new user is approved to log on.</param>
		/// <param name="providerUserKey">The user identifier for the user that should be stored in the membership data store.</param>
		/// <param name="status">A <see cref="T:System.Web.Security.MembershipCreateStatus" /> indicating that the user was created successfully or the reason creation failed.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object for the newly created user. If no user was created, this method returns <see langword="null" />.</returns>
		// Token: 0x06004C36 RID: 19510 RVA: 0x001041AC File Offset: 0x001023AC
		public static MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
		{
			if (!SecUtility.ValidateParameter(ref username, true, true, true, 0))
			{
				status = MembershipCreateStatus.InvalidUserName;
				return null;
			}
			if (!SecUtility.ValidatePasswordParameter(ref password, 0))
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref email, false, false, false, 0))
			{
				status = MembershipCreateStatus.InvalidEmail;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordQuestion, false, true, false, 0))
			{
				status = MembershipCreateStatus.InvalidQuestion;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordAnswer, false, true, false, 0))
			{
				status = MembershipCreateStatus.InvalidAnswer;
				return null;
			}
			return Membership.Provider.CreateUser(username, password, email, passwordQuestion, passwordAnswer, isApproved, providerUserKey, out status);
		}

		/// <summary>Verifies that the supplied user name and password are valid.</summary>
		/// <param name="username">The name of the user to be validated. </param>
		/// <param name="password">The password for the specified user. </param>
		/// <returns>
		///     <see langword="true" /> if the supplied user name and password are valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004C37 RID: 19511 RVA: 0x0010422B File Offset: 0x0010242B
		public static bool ValidateUser(string username, string password)
		{
			return Membership.Provider.ValidateUser(username, password);
		}

		/// <summary>Gets the information from the data source and updates the last-activity date/time stamp for the current logged-on membership user.</summary>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the current logged-on user.</returns>
		/// <exception cref="T:System.ArgumentException">No membership user is currently logged in.</exception>
		// Token: 0x06004C38 RID: 19512 RVA: 0x00104239 File Offset: 0x00102439
		public static MembershipUser GetUser()
		{
			return Membership.GetUser(Membership.GetCurrentUserName(), true);
		}

		/// <summary>Gets the information from the data source for the current logged-on membership user. Updates the last-activity date/time stamp for the current logged-on membership user, if specified.</summary>
		/// <param name="userIsOnline">If <see langword="true" />, updates the last-activity date/time stamp for the specified user. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the current logged-on user.</returns>
		/// <exception cref="T:System.ArgumentException">No membership user is currently logged in.</exception>
		// Token: 0x06004C39 RID: 19513 RVA: 0x00104246 File Offset: 0x00102446
		public static MembershipUser GetUser(bool userIsOnline)
		{
			return Membership.GetUser(Membership.GetCurrentUserName(), userIsOnline);
		}

		/// <summary>Gets the information from the data source for the specified membership user.</summary>
		/// <param name="username">The name of the user to retrieve.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the specified user. If the <paramref name="username" /> parameter does not correspond to an existing user, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> contains a comma (,). </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004C3A RID: 19514 RVA: 0x00104253 File Offset: 0x00102453
		public static MembershipUser GetUser(string username)
		{
			return Membership.GetUser(username, false);
		}

		/// <summary>Gets the information from the data source for the specified membership user. Updates the last-activity date/time stamp for the user, if specified.</summary>
		/// <param name="username">The name of the user to retrieve. </param>
		/// <param name="userIsOnline">If <see langword="true" />, updates the last-activity date/time stamp for the specified user. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the specified user. If the <paramref name="username" /> parameter does not correspond to an existing user, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> contains a comma (,). </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004C3B RID: 19515 RVA: 0x0010425C File Offset: 0x0010245C
		public static MembershipUser GetUser(string username, bool userIsOnline)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 0, "username");
			return Membership.Provider.GetUser(username, userIsOnline);
		}

		/// <summary>Gets the information from the data source for the membership user associated with the specified unique identifier.</summary>
		/// <param name="providerUserKey">The unique user identifier from the membership data source for the user.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the user associated with the specified unique identifier.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerUserKey" /> is <see langword="null" />. </exception>
		// Token: 0x06004C3C RID: 19516 RVA: 0x0010427A File Offset: 0x0010247A
		public static MembershipUser GetUser(object providerUserKey)
		{
			return Membership.GetUser(providerUserKey, false);
		}

		/// <summary>Gets the information from the data source for the membership user associated with the specified unique identifier. Updates the last-activity date/time stamp for the user, if specified.</summary>
		/// <param name="providerUserKey">The unique user identifier from the membership data source for the user.</param>
		/// <param name="userIsOnline">If <see langword="true" />, updates the last-activity date/time stamp for the specified user.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the user associated with the specified unique identifier.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerUserKey" /> is <see langword="null" />. </exception>
		// Token: 0x06004C3D RID: 19517 RVA: 0x00104283 File Offset: 0x00102483
		public static MembershipUser GetUser(object providerUserKey, bool userIsOnline)
		{
			if (providerUserKey == null)
			{
				throw new ArgumentNullException("providerUserKey");
			}
			return Membership.Provider.GetUser(providerUserKey, userIsOnline);
		}

		/// <summary>Gets a user name where the e-mail address for the user matches the specified e-mail address.</summary>
		/// <param name="emailToMatch">The e-mail address to search for. </param>
		/// <returns>The user name where the e-mail address for the user matches the specified e-mail address. If no match is found, <see langword="null" /> is returned.</returns>
		// Token: 0x06004C3E RID: 19518 RVA: 0x0010429F File Offset: 0x0010249F
		public static string GetUserNameByEmail(string emailToMatch)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			return Membership.Provider.GetUserNameByEmail(emailToMatch);
		}

		/// <summary>Deletes a user and any related user data from the database.</summary>
		/// <param name="username">The name of the user to delete. </param>
		/// <returns>
		///     <see langword="true" /> if the user was deleted; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string or contains a comma (,). </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null." /></exception>
		// Token: 0x06004C3F RID: 19519 RVA: 0x001042BC File Offset: 0x001024BC
		public static bool DeleteUser(string username)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return Membership.Provider.DeleteUser(username, true);
		}

		/// <summary>Deletes a user from the database.</summary>
		/// <param name="username">The name of the user to delete.</param>
		/// <param name="deleteAllRelatedData">
		///       <see langword="true" /> to delete data related to the user from the database; <see langword="false" /> to leave data related to the user in the database.</param>
		/// <returns>
		///     <see langword="true" /> if the user was deleted; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string or contains a comma (,). </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004C40 RID: 19520 RVA: 0x001042DA File Offset: 0x001024DA
		public static bool DeleteUser(string username, bool deleteAllRelatedData)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 0, "username");
			return Membership.Provider.DeleteUser(username, deleteAllRelatedData);
		}

		/// <summary>Updates the database with the information for the specified user.</summary>
		/// <param name="user">A <see cref="T:System.Web.Security.MembershipUser" /> object that represents the user to be updated and the updated information for the user. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="user" /> is <see langword="null" />.</exception>
		// Token: 0x06004C41 RID: 19521 RVA: 0x001042F8 File Offset: 0x001024F8
		public static void UpdateUser(MembershipUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			user.Update();
		}

		/// <summary>Gets a collection of all the users in the database.</summary>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> of <see cref="T:System.Web.Security.MembershipUser" /> objects representing all of the users in the database.</returns>
		// Token: 0x06004C42 RID: 19522 RVA: 0x00104310 File Offset: 0x00102510
		public static MembershipUserCollection GetAllUsers()
		{
			int num = 0;
			return Membership.GetAllUsers(0, int.MaxValue, out num);
		}

		/// <summary>Gets a collection of all the users in the database in pages of data.</summary>
		/// <param name="pageIndex">The index of the page of results to return. Use 0 to indicate the first page.</param>
		/// <param name="pageSize">The size of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="totalRecords">The total number of users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> of <see cref="T:System.Web.Security.MembershipUser" /> objects representing all the users in the database for the configured <see langword="applicationName" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.-or-
		///         <paramref name="pageSize" /> is less than 1.</exception>
		// Token: 0x06004C43 RID: 19523 RVA: 0x0010432C File Offset: 0x0010252C
		public static MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
		{
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.GetAllUsers(pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Gets the number of users currently accessing an application.</summary>
		/// <returns>The number of users currently accessing an application.</returns>
		// Token: 0x06004C44 RID: 19524 RVA: 0x00104378 File Offset: 0x00102578
		public static int GetNumberOfUsersOnline()
		{
			return Membership.Provider.GetNumberOfUsersOnline();
		}

		/// <summary>Generates a random password of the specified length.</summary>
		/// <param name="length">The number of characters in the generated password. The length must be between 1 and 128 characters. </param>
		/// <param name="numberOfNonAlphanumericCharacters">The minimum number of non-alphanumeric characters (such as @, #, !, %, &amp;, and so on) in the generated password.</param>
		/// <returns>A random password of the specified length.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="length" /> is less than 1 or greater than 128 -or-
		///         <paramref name="numberOfNonAlphanumericCharacters" /> is less than 0 or greater than <paramref name="length" />. </exception>
		// Token: 0x06004C45 RID: 19525 RVA: 0x00104384 File Offset: 0x00102584
		public static string GeneratePassword(int length, int numberOfNonAlphanumericCharacters)
		{
			if (length < 1 || length > 128)
			{
				throw new ArgumentException(SR.GetString("Membership_password_length_incorrect"));
			}
			if (numberOfNonAlphanumericCharacters > length || numberOfNonAlphanumericCharacters < 0)
			{
				throw new ArgumentException(SR.GetString("Membership_min_required_non_alphanumeric_characters_incorrect", new object[] { "numberOfNonAlphanumericCharacters" }));
			}
			string text;
			int num4;
			do
			{
				byte[] array = new byte[length];
				char[] array2 = new char[length];
				int num = 0;
				new RNGCryptoServiceProvider().GetBytes(array);
				for (int i = 0; i < length; i++)
				{
					int num2 = (int)(array[i] % 87);
					if (num2 < 10)
					{
						array2[i] = (char)(48 + num2);
					}
					else if (num2 < 36)
					{
						array2[i] = (char)(65 + num2 - 10);
					}
					else if (num2 < 62)
					{
						array2[i] = (char)(97 + num2 - 36);
					}
					else
					{
						array2[i] = Membership.punctuations[num2 - 62];
						num++;
					}
				}
				if (num < numberOfNonAlphanumericCharacters)
				{
					Random random = new Random();
					for (int j = 0; j < numberOfNonAlphanumericCharacters - num; j++)
					{
						int num3;
						do
						{
							num3 = random.Next(0, length);
						}
						while (!char.IsLetterOrDigit(array2[num3]));
						array2[num3] = Membership.punctuations[random.Next(0, Membership.punctuations.Length)];
					}
				}
				text = new string(array2);
			}
			while (CrossSiteScriptingValidation.IsDangerousString(text, out num4));
			return text;
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x001044BC File Offset: 0x001026BC
		private static void Initialize()
		{
			if (Membership.s_Initialized && Membership.s_InitializedDefaultProvider)
			{
				return;
			}
			if (Membership.s_InitializeException != null)
			{
				throw Membership.s_InitializeException;
			}
			if (HostingEnvironment.IsHosted)
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			}
			object obj = Membership.s_lock;
			lock (obj)
			{
				if (!Membership.s_Initialized || !Membership.s_InitializedDefaultProvider)
				{
					if (Membership.s_InitializeException != null)
					{
						throw Membership.s_InitializeException;
					}
					bool flag2 = !Membership.s_Initialized;
					bool flag3 = !Membership.s_InitializedDefaultProvider && (!HostingEnvironment.IsHosted || BuildManager.PreStartInitStage == PreStartInitStage.AfterPreStartInit);
					if (flag3 || flag2)
					{
						bool flag4 = false;
						bool flag5;
						try
						{
							RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
							MembershipSection membership = appConfig.Membership;
							flag5 = Membership.InitializeSettings(flag2, appConfig, membership);
							flag4 = Membership.InitializeDefaultProvider(flag3, membership);
							if (AppSettings.LogMembershipPasswordFormatWarning)
							{
								Membership.CheckedPasswordFormat(membership);
							}
						}
						catch (Exception ex)
						{
							Membership.s_InitializeException = ex;
							throw;
						}
						if (flag5)
						{
							Membership.s_Initialized = true;
						}
						if (flag4)
						{
							Membership.s_InitializedDefaultProvider = true;
						}
					}
				}
			}
		}

		// Token: 0x06004C47 RID: 19527 RVA: 0x001045DC File Offset: 0x001027DC
		private static void CheckedPasswordFormat(MembershipSection settings)
		{
			try
			{
				if (settings != null && settings.Providers != null)
				{
					foreach (object obj in settings.Providers)
					{
						ProviderSettings providerSettings = (ProviderSettings)obj;
						if (providerSettings != null && providerSettings.Parameters != null)
						{
							string text = providerSettings.Parameters["passwordFormat"];
							if (StringUtil.EqualsIgnoreCase(text, "Clear") || StringUtil.EqualsIgnoreCase(text, "Encrypted"))
							{
								string text2 = providerSettings.Name ?? string.Empty;
								WebBaseEvent.RaiseRuntimeError(new ConfigurationErrorsException(SR.GetString("MembershipPasswordFormat_Obsoleted", new object[] { text2, text })), typeof(MembershipProvider));
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004C48 RID: 19528 RVA: 0x001046C8 File Offset: 0x001028C8
		private static bool InitializeSettings(bool initializeGeneralSettings, RuntimeConfig appConfig, MembershipSection settings)
		{
			if (!initializeGeneralSettings)
			{
				return false;
			}
			Membership.s_HashAlgorithmType = settings.HashAlgorithmType;
			Membership.s_HashAlgorithmFromConfig = !string.IsNullOrEmpty(Membership.s_HashAlgorithmType);
			if (!Membership.s_HashAlgorithmFromConfig)
			{
				MachineKeyValidation validation = appConfig.MachineKey.Validation;
				if (validation != MachineKeyValidation.AES && validation != MachineKeyValidation.TripleDES)
				{
					Membership.s_HashAlgorithmType = appConfig.MachineKey.ValidationAlgorithm;
				}
				else
				{
					Membership.s_HashAlgorithmType = "SHA1";
				}
			}
			Membership.s_Providers = new MembershipProviderCollection();
			if (HostingEnvironment.IsHosted)
			{
				ProvidersHelper.InstantiateProviders(settings.Providers, Membership.s_Providers, typeof(MembershipProvider));
			}
			else
			{
				foreach (object obj in settings.Providers)
				{
					ProviderSettings providerSettings = (ProviderSettings)obj;
					Type type = Type.GetType(providerSettings.Type, true, true);
					if (!typeof(MembershipProvider).IsAssignableFrom(type))
					{
						throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[] { typeof(MembershipProvider).ToString() }));
					}
					MembershipProvider membershipProvider = (MembershipProvider)Activator.CreateInstance(type);
					NameValueCollection parameters = providerSettings.Parameters;
					NameValueCollection nameValueCollection = new NameValueCollection(parameters.Count, StringComparer.Ordinal);
					foreach (object obj2 in parameters)
					{
						string text = (string)obj2;
						nameValueCollection[text] = parameters[text];
					}
					membershipProvider.Initialize(providerSettings.Name, nameValueCollection);
					Membership.s_Providers.Add(membershipProvider);
				}
			}
			Membership.s_UserIsOnlineTimeWindow = (int)settings.UserIsOnlineTimeWindow.TotalMinutes;
			return true;
		}

		// Token: 0x06004C49 RID: 19529 RVA: 0x001048A8 File Offset: 0x00102AA8
		private static bool InitializeDefaultProvider(bool initializeDefaultProvider, MembershipSection settings)
		{
			if (!initializeDefaultProvider)
			{
				return false;
			}
			Membership.s_Providers.SetReadOnly();
			if (settings.DefaultProvider == null || Membership.s_Providers.Count < 1)
			{
				throw new ProviderException(SR.GetString("Def_membership_provider_not_specified"));
			}
			Membership.s_Provider = Membership.s_Providers[settings.DefaultProvider];
			if (Membership.s_Provider == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Def_membership_provider_not_found"), settings.ElementInformation.Properties["defaultProvider"].Source, settings.ElementInformation.Properties["defaultProvider"].LineNumber);
			}
			return true;
		}

		/// <summary>Gets a collection of membership users, in a page of data, where the user name contains the specified user name to match.</summary>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">The total number of matched users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains a page of <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> objects beginning at the page specified by <paramref name="pageIndex" />.Leading and trailing spaces are trimmed from the <paramref name="usernameToMatch" /> parameter value.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string.-or-
		///         <paramref name="pageIndex" /> is less than zero.-or-
		///         <paramref name="pageSize" /> is less than 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		// Token: 0x06004C4A RID: 19530 RVA: 0x0010494C File Offset: 0x00102B4C
		public static MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.FindUsersByName(usernameToMatch, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Gets a collection of membership users where the user name contains the specified user name to match.</summary>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains all users that match the <paramref name="usernameToMatch" /> parameter.Leading and trailing spaces are trimmed from the <paramref name="usernameToMatch" /> parameter value.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		// Token: 0x06004C4B RID: 19531 RVA: 0x001049AC File Offset: 0x00102BAC
		public static MembershipUserCollection FindUsersByName(string usernameToMatch)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 0, "usernameToMatch");
			int num = 0;
			return Membership.Provider.FindUsersByName(usernameToMatch, 0, int.MaxValue, out num);
		}

		/// <summary>Gets a collection of membership users, in a page of data, where the e-mail address contains the specified e-mail address to match.</summary>
		/// <param name="emailToMatch">The e-mail address to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">The total number of matched users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains a page of <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> objects beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.-or-
		///         <paramref name="pageSize" /> is less than 1.</exception>
		// Token: 0x06004C4C RID: 19532 RVA: 0x001049E0 File Offset: 0x00102BE0
		public static MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			return Membership.Provider.FindUsersByEmail(emailToMatch, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Gets a collection of membership users where the e-mail address contains the specified e-mail address to match.</summary>
		/// <param name="emailToMatch">The e-mail address to search for.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains all users that match the <paramref name="emailToMatch" /> parameter.Leading and trailing spaces are trimmed from the <paramref name="emailToMatch" /> parameter value.</returns>
		// Token: 0x06004C4D RID: 19533 RVA: 0x00104A40 File Offset: 0x00102C40
		public static MembershipUserCollection FindUsersByEmail(string emailToMatch)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 0, "emailToMatch");
			int num = 0;
			return Membership.FindUsersByEmail(emailToMatch, 0, int.MaxValue, out num);
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x00104A70 File Offset: 0x00102C70
		private static string GetCurrentUserName()
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return httpContext.User.Identity.Name;
				}
			}
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal == null || currentPrincipal.Identity == null)
			{
				return string.Empty;
			}
			return currentPrincipal.Identity.Name;
		}

		/// <summary>Occurs when a user is created, a password is changed, or a password is reset.</summary>
		// Token: 0x14000129 RID: 297
		// (add) Token: 0x06004C4F RID: 19535 RVA: 0x00104AC0 File Offset: 0x00102CC0
		// (remove) Token: 0x06004C50 RID: 19536 RVA: 0x00104ACD File Offset: 0x00102CCD
		public static event MembershipValidatePasswordEventHandler ValidatingPassword
		{
			add
			{
				Membership.Provider.ValidatingPassword += value;
			}
			remove
			{
				Membership.Provider.ValidatingPassword -= value;
			}
		}

		// Token: 0x040028F7 RID: 10487
		private static char[] punctuations = "!@#$%^&*()_-+=[{]};:>|./?".ToCharArray();

		// Token: 0x040028F8 RID: 10488
		private static MembershipProviderCollection s_Providers;

		// Token: 0x040028F9 RID: 10489
		private static MembershipProvider s_Provider;

		// Token: 0x040028FA RID: 10490
		private static int s_UserIsOnlineTimeWindow = 15;

		// Token: 0x040028FB RID: 10491
		private static object s_lock = new object();

		// Token: 0x040028FC RID: 10492
		private static bool s_Initialized = false;

		// Token: 0x040028FD RID: 10493
		private static bool s_InitializedDefaultProvider;

		// Token: 0x040028FE RID: 10494
		private static Exception s_InitializeException = null;

		// Token: 0x040028FF RID: 10495
		private static string s_HashAlgorithmType;

		// Token: 0x04002900 RID: 10496
		private static bool s_HashAlgorithmFromConfig;
	}
}
