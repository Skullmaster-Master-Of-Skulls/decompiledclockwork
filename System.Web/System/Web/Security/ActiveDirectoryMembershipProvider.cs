using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.DirectoryServices;
using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Web.DataAccess;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Manages storage of membership information for an ASP.NET application in Active Directory and Active Directory Application Mode servers.</summary>
	// Token: 0x020005C6 RID: 1478
	[DirectoryServicesPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class ActiveDirectoryMembershipProvider : MembershipProvider
	{
		/// <summary>The name of the application using the custom membership provider.</summary>
		/// <returns>The name of the application using the custom membership provider.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.ApplicationName" /> property.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.ApplicationName" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06004ACD RID: 19149 RVA: 0x000F912C File Offset: 0x000F732C
		// (set) Token: 0x06004ACE RID: 19150 RVA: 0x000F914C File Offset: 0x000F734C
		public override string ApplicationName
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.appName;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ADMembership_Setting_ApplicationName_not_supported"));
			}
		}

		/// <summary>Gets the current level of security being used to protect communications with the server.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.ActiveDirectoryConnectionProtection" /> values. </returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.CurrentConnectionProtection" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06004ACF RID: 19151 RVA: 0x000F915D File Offset: 0x000F735D
		public ActiveDirectoryConnectionProtection CurrentConnectionProtection
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.directoryInfo.ConnectionProtection;
			}
		}

		/// <summary>Gets a value indicating the format of passwords in the Active Directory data store.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.MembershipPasswordFormat" /> values. The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordFormat" /> property always returns <see cref="F:System.Web.Security.MembershipPasswordFormat.Hashed" />.</returns>
		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x06004AD0 RID: 19152 RVA: 0x000097B7 File Offset: 0x000079B7
		public override MembershipPasswordFormat PasswordFormat
		{
			get
			{
				return MembershipPasswordFormat.Hashed;
			}
		}

		/// <summary>Gets a value indicating whether the user's password can be retrieved from the Active Directory data store. This property always returns <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="false" /> to indicate that password retrieval is not supported by the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> class.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnablePasswordRetrieval" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06004AD1 RID: 19153 RVA: 0x000F9182 File Offset: 0x000F7382
		public override bool EnablePasswordRetrieval
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.enablePasswordRetrieval;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is configured to allow users to reset their passwords.</summary>
		/// <returns>
		///     <see langword="true" /> if password reset is allowed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnablePasswordReset" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06004AD2 RID: 19154 RVA: 0x000F91A2 File Offset: 0x000F73A2
		public override bool EnablePasswordReset
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.enablePasswordReset;
			}
		}

		/// <summary>Gets a value indicating whether search-oriented <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> methods are available.</summary>
		/// <returns>
		///     <see langword="true" /> if search methods are available; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnableSearchMethods" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06004AD3 RID: 19155 RVA: 0x000F91C2 File Offset: 0x000F73C2
		public bool EnableSearchMethods
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.enableSearchMethods;
			}
		}

		/// <summary>Gets a value indicating whether the membership provider is configured to require a password question and answer when creating a user.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> object is configured to require a password question and answer for a user; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresQuestionAndAnswer" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06004AD4 RID: 19156 RVA: 0x000F91E2 File Offset: 0x000F73E2
		public override bool RequiresQuestionAndAnswer
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.requiresQuestionAndAnswer;
			}
		}

		/// <summary>Gets a value indicating whether an e-mail address stored on the Active Directory server must be unique.</summary>
		/// <returns>
		///     <see langword="true" /> if e-mail addresses must be unique; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresUniqueEmail" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x06004AD5 RID: 19157 RVA: 0x000F9202 File Offset: 0x000F7402
		public override bool RequiresUniqueEmail
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.requiresUniqueEmail;
			}
		}

		/// <summary>Gets the number of failed answer attempts a user is allowed for the password-reset question.</summary>
		/// <returns>The number of failed password answer attempts a user is allowed before the account is locked. The default is 5. </returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.MaxInvalidPasswordAttempts" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x06004AD6 RID: 19158 RVA: 0x000F9222 File Offset: 0x000F7422
		public override int MaxInvalidPasswordAttempts
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.maxInvalidPasswordAttempts;
			}
		}

		/// <summary>Gets the time window during which consecutive failed attempts to provide a valid password or a valid password answer are tracked.</summary>
		/// <returns>The time window, in minutes, during which consecutive failed attempts to provide a valid password or a valid password answer are tracked. The default is 10 minutes. If the interval between each failed attempt is greater than the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordAttemptWindow" /> property setting, the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance treats each failed attempt as if it were the first failed attempt.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordAttemptWindow" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06004AD7 RID: 19159 RVA: 0x000F9242 File Offset: 0x000F7442
		public override int PasswordAttemptWindow
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.passwordAttemptWindow;
			}
		}

		/// <summary>Get the length of time for which a user account is locked out after the user makes too many bad password-answer attempts.</summary>
		/// <returns>The time, in minutes, that a user is locked out after providing too many incorrect password answers.</returns>
		/// <exception cref="T:System.InvalidOperationException">An attempt to access the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordAnswerAttemptLockoutDuration" /> property was made before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance was initialized.</exception>
		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06004AD8 RID: 19160 RVA: 0x000F9262 File Offset: 0x000F7462
		public int PasswordAnswerAttemptLockoutDuration
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.passwordAnswerAttemptLockoutDuration;
			}
		}

		/// <summary>Gets the minimum length required for a password.</summary>
		/// <returns>The minimum length required for a password. </returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.MinRequiredPasswordLength" /> property is accessed before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x06004AD9 RID: 19161 RVA: 0x000F9282 File Offset: 0x000F7482
		public override int MinRequiredPasswordLength
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.minRequiredPasswordLength;
			}
		}

		/// <summary>Gets the minimum number of special characters that must be present in a valid password.</summary>
		/// <returns>The minimum number of special characters that must be present in a valid password.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.MinRequiredNonAlphanumericCharacters" /> property is accessed before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x06004ADA RID: 19162 RVA: 0x000F92A2 File Offset: 0x000F74A2
		public override int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.minRequiredNonalphanumericCharacters;
			}
		}

		/// <summary>Gets the regular expression used to evaluate a password.</summary>
		/// <returns>A regular expression used to evaluate a password.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordStrengthRegularExpression" /> property is accessed before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x06004ADB RID: 19163 RVA: 0x000F92C2 File Offset: 0x000F74C2
		public override string PasswordStrengthRegularExpression
		{
			get
			{
				if (!this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
				}
				return this.passwordStrengthRegularExpression;
			}
		}

		/// <summary>Initializes the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance with the property values from the application's configuration files. This method is not intended to be called from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance to initialize.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> containing the names and values of the configuration options for the membership provider.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="applicationName" /> attribute specified in the application configuration exceeds 256 characters.- or -The <see langword="connectionStringName" /> attribute is empty or does not exist in the application configuration.- or -The connection string specified in the <see langword="connectionStringName" /> attribute in the application configuration file is empty or does not exist.- or -The <see langword="connectionProtection" /> attribute is set to a value other than <see cref="F:System.Web.Security.ActiveDirectoryConnectionProtection.SignAndSeal" /> or <see cref="F:System.Web.Security.ActiveDirectoryConnectionProtection.None" /> in the application configuration file.- or -The <see langword="connectionUsername" /> attribute is specified in the application configuration file but its value is empty.- or -The <see langword="connectionPassword" /> attribute is specified in the application configuration file but its value is empty.- or -Either the <see langword="connectionUsername" /> attribute or the <see langword="connectionPassword" /> attribute is specified in the application configuration file, but not both.- or -The <see langword="clientSearchTimeout" /> attribute is specified but is not a positive integer.- or -The <see langword="serverSearchTimeout" /> attribute is specified but is not a positive integer.- or -The <see langword="enableSearchMethods" /> attribute is specified, but is not a Boolean value.- or -The <see langword="requiresUniqueEmail" /> attribute is specified, but is not a Boolean value.- or -The <see langword="enablePasswordReset" /> attribute is specified, but is not a Boolean value.- or -The <see langword="requiresQuestionAndAnswer" /> attribute is specified, but is not a Boolean value.- or -The <see langword="minRequiredPasswordLength" /> attribute is specified and it is either negative or greater than 128.- or -The <see langword="minRequiredNonalphanumericCharacters" /> attribute is specified and it is either negative or greater than 128.- or -The regular expression specified in the <see langword="passwordStrengthRegularExpression" /> attribute in the application configuration file is not a valid regular expression- or -The <see langword="attributeMapUsername" /> attribute is specified, but it is an empty string.- or -The <see langword="connectionString" /> attribute does not begin with "LDAP".- or -The connection string specified in the <see langword="connectionString" /> attribute is invalid.- or -The connection string in the <see langword="connectionString" /> attribute specifies a server-less bind.- or -The <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> could not establish a connection with the domain or directory server.- or -The <see langword="connectionProtection" /> attribute is set to <see cref="F:System.Web.Security.ActiveDirectoryConnectionProtection.SignAndSeal" />, but neither an SSL nor a signed and sealed connection can be established with the server.- or -The <see langword="connectionProtection" /> attribute is set to <see cref="F:System.Web.Security.ActiveDirectoryConnectionProtection.None" /> but the <see langword="connectionUsername" /> and <see langword="connectionPassword" /> attributes are not set.- or -The <see langword="connectionProtection" /> attribute is set to <see cref="F:System.Web.Security.ActiveDirectoryConnectionProtection.SignAndSeal" /> but the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> could not establish an SSL connection with an ADAM server.- or -The <see langword="connectionString" /> attribute specifies either the global catalog (GC) or an SSL global catalog port.- or -The <see langword="connectionString" /> attribute specifies an Active Directory server or domain, but the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> could not retrieve the default naming context for the domain.- or -The <see langword="connectionString" /> attribute specifies an Active Directory server or domain, but the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> could not retrieve the default users container.- or -The <see langword="connectionString" /> attribute specifies an ADAM server, but it does not specify an application partition or container.- or -The <see langword="connectionString" /> attribute specifies an application partition or container, but the specified container does not exist.- or -The <see langword="connectionString" /> attribute specifies a container that is not allowed to contain user instances.An attribute mapping is specified but its value was empty.- or -An attribute mapping is specified twice.- or -An attribute mapping is specified but the attribute does not exist on the user instance.- or -An attribute mapping is specified but the directory attribute is not of the correct data type.- or -An attribute mapping is specified but the directory attribute is multi-valued.- or -The <see langword="attributeMapUserName" /> attribute is specified but was mapped to neither the sAMAccountName nor the userPrincipalName directory attribute when connecting to an Active Directory.- or -The <see langword="attributeMapUserName" /> attribute is specified but was not mapped to the userPrincipalName directory attribute when connecting to an ADAM server.- or -The <see langword="enablePasswordReset" /> attribute is <see langword="true" /> and the <see langword="requiresQuestionAndAnswer" /> attribute is <see langword="false" /> in the application configuration file.- or -The <see langword="maxInvalidPasswordAttempts" /> attribute was specified but is not a non-zero positive integer.- or -The <see langword="passwordAttemptWindow" /> attribute was specified but is not a non-zero positive integer.- or -The <see langword="passwordAnswerAttemptLockoutDuration" /> attribute was specified but is not a non-zero positive integer.- or -The <see langword="enablePasswordReset" /> attribute is <see langword="true" /> and any of the <see langword="attributeMapFailedPasswordAnswerCount" />, <see langword="attributeMapFailedPasswordAnswerTime" />, and <see langword="attributeMapFailedPasswordAnswerLockoutTime" /> attributes are empty.- or -The <see langword="requiresQuestionAndAnswer" /> attribute is <see langword="true" /> but either the <see langword="attributeMapPasswordQuestion" /> or the <see langword="attributeMapPasswordAnswer" /> attribute is empty.- or -An attribute specified in the application configuration file is not valid.</exception>
		/// <exception cref="T:System.Web.HttpException">The application is running in a hosted environment and the <see cref="T:System.Web.AspNetHostingPermissionLevel" /> is set to <see cref="F:System.Web.AspNetHostingPermissionLevel.Minimal" />.</exception>
		/// <exception cref="T:System.Runtime.InteropServices.COMException">An error occurred while querying the directory.</exception>
		// Token: 0x06004ADC RID: 19164 RVA: 0x000F92E4 File Offset: 0x000F74E4
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override void Initialize(string name, NameValueCollection config)
		{
			if (HostingEnvironment.IsHosted)
			{
				HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			}
			if (this.initialized)
			{
				return;
			}
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (string.IsNullOrEmpty(name))
			{
				name = "AspNetActiveDirectoryMembershipProvider";
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("ADMembership_Description"));
			}
			base.Initialize(name, config);
			this.appName = config["applicationName"];
			if (string.IsNullOrEmpty(this.appName))
			{
				this.appName = SecUtility.GetDefaultAppName();
			}
			if (this.appName.Length > 256)
			{
				throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
			}
			string text = config["connectionStringName"];
			if (string.IsNullOrEmpty(text))
			{
				throw new ProviderException(SR.GetString("Connection_name_not_specified"));
			}
			this.adConnectionString = this.GetConnectionString(text, true);
			if (string.IsNullOrEmpty(this.adConnectionString))
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[] { text }));
			}
			string text2 = config["connectionProtection"];
			if (text2 == null)
			{
				text2 = "Secure";
			}
			else if (string.Compare(text2, "Secure", StringComparison.Ordinal) != 0 && string.Compare(text2, "None", StringComparison.Ordinal) != 0)
			{
				throw new ProviderException(SR.GetString("ADMembership_InvalidConnectionProtection", new object[] { text2 }));
			}
			string text3 = config["connectionUsername"];
			if (text3 != null && text3.Length == 0)
			{
				throw new ProviderException(SR.GetString("ADMembership_Connection_username_must_not_be_empty"));
			}
			string text4 = config["connectionPassword"];
			if (text4 != null && text4.Length == 0)
			{
				throw new ProviderException(SR.GetString("ADMembership_Connection_password_must_not_be_empty"));
			}
			if ((text3 != null && text4 == null) || (text4 != null && text3 == null))
			{
				throw new ProviderException(SR.GetString("ADMembership_Username_and_password_reqd"));
			}
			NetworkCredential networkCredential = new NetworkCredential(text3, text4);
			int intValue = SecUtility.GetIntValue(config, "clientSearchTimeout", -1, false, 0);
			int intValue2 = SecUtility.GetIntValue(config, "serverSearchTimeout", -1, false, 0);
			TimeUnit timeoutUnit = SecUtility.GetTimeoutUnit(config, "timeoutUnit", TimeUnit.Minutes);
			this.passwordStrengthRegexTimeout = SecUtility.GetNullableIntValue(config, "passwordStrengthRegexTimeout");
			this.enableSearchMethods = SecUtility.GetBooleanValue(config, "enableSearchMethods", false);
			this.requiresUniqueEmail = SecUtility.GetBooleanValue(config, "requiresUniqueEmail", false);
			this.enablePasswordReset = SecUtility.GetBooleanValue(config, "enablePasswordReset", false);
			this.requiresQuestionAndAnswer = SecUtility.GetBooleanValue(config, "requiresQuestionAndAnswer", false);
			this.minRequiredPasswordLength = SecUtility.GetIntValue(config, "minRequiredPasswordLength", 7, false, 128);
			this.minRequiredNonalphanumericCharacters = SecUtility.GetIntValue(config, "minRequiredNonalphanumericCharacters", 1, true, 128);
			this.passwordStrengthRegularExpression = config["passwordStrengthRegularExpression"];
			if (this.passwordStrengthRegularExpression != null)
			{
				this.passwordStrengthRegularExpression = this.passwordStrengthRegularExpression.Trim();
				if (this.passwordStrengthRegularExpression.Length == 0)
				{
					goto IL_02F3;
				}
				try
				{
					Regex regex = new Regex(this.passwordStrengthRegularExpression);
					goto IL_02F3;
				}
				catch (ArgumentException ex)
				{
					throw new ProviderException(ex.Message, ex);
				}
			}
			this.passwordStrengthRegularExpression = string.Empty;
			IL_02F3:
			if (this.minRequiredNonalphanumericCharacters > this.minRequiredPasswordLength)
			{
				throw new HttpException(SR.GetString("MinRequiredNonalphanumericCharacters_can_not_be_more_than_MinRequiredPasswordLength"));
			}
			using (new ApplicationImpersonationContext())
			{
				this.directoryInfo = new DirectoryInformation(this.adConnectionString, networkCredential, text2, intValue, intValue2, this.enablePasswordReset, timeoutUnit);
				this.syntaxes.Add("attributeMapUsername", "DirectoryString");
				this.syntaxes.Add("attributeMapEmail", "DirectoryString");
				this.syntaxes.Add("attributeMapPasswordQuestion", "DirectoryString");
				this.syntaxes.Add("attributeMapPasswordAnswer", "DirectoryString");
				this.syntaxes.Add("attributeMapFailedPasswordAnswerCount", "Integer");
				this.syntaxes.Add("attributeMapFailedPasswordAnswerTime", "Integer8");
				this.syntaxes.Add("attributeMapFailedPasswordAnswerLockoutTime", "Integer8");
				this.attributesInUse.Add("objectclass", null);
				this.attributesInUse.Add("objectsid", null);
				this.attributesInUse.Add("comment", null);
				this.attributesInUse.Add("whencreated", null);
				this.attributesInUse.Add("pwdlastset", null);
				this.attributesInUse.Add("msds-user-account-control-computed", null);
				this.attributesInUse.Add("lockouttime", null);
				if (this.directoryInfo.DirectoryType == DirectoryType.AD)
				{
					this.attributesInUse.Add("useraccountcontrol", null);
				}
				else
				{
					this.attributesInUse.Add("msds-useraccountdisabled", null);
				}
				this.userObjectAttributes = this.GetUserObjectAttributes();
				int rangeUpperForSchemaAttribute;
				string text5 = this.GetAttributeMapping(config, "attributeMapUsername", out rangeUpperForSchemaAttribute);
				if (text5 != null)
				{
					this.attributeMapUsername = text5;
					if (rangeUpperForSchemaAttribute != -1)
					{
						if (rangeUpperForSchemaAttribute < this.maxUsernameLength)
						{
							this.maxUsernameLength = rangeUpperForSchemaAttribute;
						}
						if (rangeUpperForSchemaAttribute < this.maxUsernameLengthForCreation)
						{
							this.maxUsernameLengthForCreation = rangeUpperForSchemaAttribute;
						}
					}
				}
				this.attributesInUse.Add(this.attributeMapUsername, null);
				if (StringUtil.EqualsIgnoreCase(this.attributeMapUsername, "sAMAccountName"))
				{
					this.usernameIsSAMAccountName = true;
					this.usernameIsUPN = false;
				}
				text5 = this.GetAttributeMapping(config, "attributeMapEmail", out rangeUpperForSchemaAttribute);
				if (text5 != null)
				{
					this.attributeMapEmail = text5;
					if (rangeUpperForSchemaAttribute != -1 && rangeUpperForSchemaAttribute < this.maxEmailLength)
					{
						this.maxEmailLength = rangeUpperForSchemaAttribute;
					}
				}
				this.attributesInUse.Add(this.attributeMapEmail, null);
				rangeUpperForSchemaAttribute = this.GetRangeUpperForSchemaAttribute("comment");
				if (rangeUpperForSchemaAttribute != -1 && rangeUpperForSchemaAttribute < this.maxCommentLength)
				{
					this.maxCommentLength = rangeUpperForSchemaAttribute;
				}
				if (this.enablePasswordReset)
				{
					if (!this.requiresQuestionAndAnswer)
					{
						throw new ProviderException(SR.GetString("ADMembership_PasswordReset_without_question_not_supported"));
					}
					this.maxInvalidPasswordAttempts = SecUtility.GetIntValue(config, "maxInvalidPasswordAttempts", 5, false, 0);
					this.passwordAttemptWindow = SecUtility.GetIntValue(config, "passwordAttemptWindow", 10, false, 0);
					this.passwordAnswerAttemptLockoutDuration = SecUtility.GetIntValue(config, "passwordAnswerAttemptLockoutDuration", 30, false, 0);
					this.attributeMapFailedPasswordAnswerCount = this.GetAttributeMapping(config, "attributeMapFailedPasswordAnswerCount", out rangeUpperForSchemaAttribute);
					if (this.attributeMapFailedPasswordAnswerCount != null)
					{
						this.attributesInUse.Add(this.attributeMapFailedPasswordAnswerCount, null);
					}
					this.attributeMapFailedPasswordAnswerTime = this.GetAttributeMapping(config, "attributeMapFailedPasswordAnswerTime", out rangeUpperForSchemaAttribute);
					if (this.attributeMapFailedPasswordAnswerTime != null)
					{
						this.attributesInUse.Add(this.attributeMapFailedPasswordAnswerTime, null);
					}
					this.attributeMapFailedPasswordAnswerLockoutTime = this.GetAttributeMapping(config, "attributeMapFailedPasswordAnswerLockoutTime", out rangeUpperForSchemaAttribute);
					if (this.attributeMapFailedPasswordAnswerLockoutTime != null)
					{
						this.attributesInUse.Add(this.attributeMapFailedPasswordAnswerLockoutTime, null);
					}
					if (this.attributeMapFailedPasswordAnswerCount == null || this.attributeMapFailedPasswordAnswerTime == null || this.attributeMapFailedPasswordAnswerLockoutTime == null)
					{
						throw new ProviderException(SR.GetString("ADMembership_BadPasswordAnswerMappings_not_specified"));
					}
				}
				this.attributeMapPasswordQuestion = this.GetAttributeMapping(config, "attributeMapPasswordQuestion", out rangeUpperForSchemaAttribute);
				if (this.attributeMapPasswordQuestion != null)
				{
					if (rangeUpperForSchemaAttribute != -1 && rangeUpperForSchemaAttribute < this.maxPasswordQuestionLength)
					{
						this.maxPasswordQuestionLength = rangeUpperForSchemaAttribute;
					}
					this.attributesInUse.Add(this.attributeMapPasswordQuestion, null);
				}
				this.attributeMapPasswordAnswer = this.GetAttributeMapping(config, "attributeMapPasswordAnswer", out rangeUpperForSchemaAttribute);
				if (this.attributeMapPasswordAnswer != null)
				{
					if (rangeUpperForSchemaAttribute != -1 && rangeUpperForSchemaAttribute < this.maxPasswordAnswerLength)
					{
						this.maxPasswordAnswerLength = rangeUpperForSchemaAttribute;
					}
					this.attributesInUse.Add(this.attributeMapPasswordAnswer, null);
				}
				if (this.requiresQuestionAndAnswer && (this.attributeMapPasswordQuestion == null || this.attributeMapPasswordAnswer == null))
				{
					throw new ProviderException(SR.GetString("ADMembership_PasswordQuestionAnswerMapping_not_specified"));
				}
				if (this.directoryInfo.DirectoryType == DirectoryType.ADAM)
				{
					this.authTypeForValidation = AuthType.Basic;
				}
				else
				{
					this.authTypeForValidation = this.directoryInfo.GetLdapAuthenticationTypes(this.directoryInfo.ConnectionProtection, CredentialsType.NonWindows);
				}
				if (this.directoryInfo.DirectoryType == DirectoryType.AD)
				{
					if (this.enablePasswordReset)
					{
						this.directoryInfo.SelectServer();
					}
					this.directoryInfo.InitializeDomainAndForestName();
				}
			}
			this.connection = this.directoryInfo.CreateNewLdapConnection(this.authTypeForValidation);
			text = config["passwordCompatMode"];
			if (!string.IsNullOrEmpty(text))
			{
				this._LegacyPasswordCompatibilityMode = (MembershipPasswordCompatibilityMode)Enum.Parse(typeof(MembershipPasswordCompatibilityMode), text);
			}
			config.Remove("name");
			config.Remove("applicationName");
			config.Remove("connectionStringName");
			config.Remove("requiresUniqueEmail");
			config.Remove("enablePasswordReset");
			config.Remove("requiresQuestionAndAnswer");
			config.Remove("attributeMapPasswordQuestion");
			config.Remove("attributeMapPasswordAnswer");
			config.Remove("attributeMapUsername");
			config.Remove("attributeMapEmail");
			config.Remove("connectionProtection");
			config.Remove("connectionUsername");
			config.Remove("connectionPassword");
			config.Remove("clientSearchTimeout");
			config.Remove("serverSearchTimeout");
			config.Remove("timeoutUnit");
			config.Remove("enableSearchMethods");
			config.Remove("maxInvalidPasswordAttempts");
			config.Remove("passwordAttemptWindow");
			config.Remove("passwordAnswerAttemptLockoutDuration");
			config.Remove("attributeMapFailedPasswordAnswerCount");
			config.Remove("attributeMapFailedPasswordAnswerTime");
			config.Remove("attributeMapFailedPasswordAnswerLockoutTime");
			config.Remove("minRequiredPasswordLength");
			config.Remove("minRequiredNonalphanumericCharacters");
			config.Remove("passwordStrengthRegularExpression");
			config.Remove("passwordCompatMode");
			config.Remove("passwordStrengthRegexTimeout");
			if (config.Count > 0)
			{
				string key = config.GetKey(0);
				if (!string.IsNullOrEmpty(key))
				{
					throw new ProviderException(SR.GetString("Provider_unrecognized_attribute", new object[] { key }));
				}
			}
			this.initialized = true;
		}

		/// <summary>Adds a new user to the Active Directory data store.</summary>
		/// <param name="username">The user name for the new user.</param>
		/// <param name="password">The password for the new user.</param>
		/// <param name="email">The e-mail address of the new user.</param>
		/// <param name="passwordQuestion">The password question for the new user.</param>
		/// <param name="passwordAnswer">The password answer for the new user.</param>
		/// <param name="isApproved">Whether or not the new user is approved to be validated.</param>
		/// <param name="providerUserKey">The unique identifier from the membership data source for the user. This parameter must be <see langword="null" /> when using the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> class.</param>
		/// <param name="status">When this method returns, contains one of the <see cref="T:System.Web.Security.MembershipCreateStatus" /> enumeration values indicating whether the user was created successfully.</param>
		/// <returns>An <see cref="T:System.Web.Security.ActiveDirectoryMembershipUser" /> instance containing the information for the newly created user, or <see langword="null" /> if the user was not successfully created.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="providerUserKey" /> parameter is not <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The administrator has not mapped the password question-and-answer fields to attributes of the Active Directory schema, and either the <paramref name="passwordQuestion" /> or <paramref name="passwordAnswer" /> parameter is not <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The machineKey Element (ASP.NET Settings Schema) configuration element indicates an auto-generated machine encryption key. You must explicitly set the <see langword="decriptionKey" /> attribute of the machineKey Element (ASP.NET Settings Schema) element to store password answers with the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" />.- or -The <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> was unable to establish a secure connection to the directory when attempting to set the password for the new user.</exception>
		/// <exception cref="T:System.Runtime.InteropServices.COMException">An error occurred while attempting to create the user.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.CreateUser(System.String,System.String,System.String,System.String,System.String,System.Boolean,System.Object,System.Web.Security.MembershipCreateStatus@)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004ADD RID: 19165 RVA: 0x000F9C70 File Offset: 0x000F7E70
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
		{
			status = MembershipCreateStatus.Success;
			MembershipUser membershipUser = null;
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (providerUserKey != null)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_Setting_UserId_not_supported"));
			}
			if (passwordQuestion != null && this.attributeMapPasswordQuestion == null)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_PasswordQ_not_supported"));
			}
			if (passwordAnswer != null && this.attributeMapPasswordAnswer == null)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_PasswordA_not_supported"));
			}
			if (!SecUtility.ValidateParameter(ref username, true, true, true, this.maxUsernameLengthForCreation))
			{
				status = MembershipCreateStatus.InvalidUserName;
				return null;
			}
			if (this.usernameIsUPN && username.IndexOf('\\') != -1)
			{
				status = MembershipCreateStatus.InvalidUserName;
				return null;
			}
			if (!this.ValidatePassword(password, this.maxPasswordLength))
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref email, this.RequiresUniqueEmail, true, false, this.maxEmailLength))
			{
				status = MembershipCreateStatus.InvalidEmail;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordQuestion, this.RequiresQuestionAndAnswer, true, false, this.maxPasswordQuestionLength))
			{
				status = MembershipCreateStatus.InvalidQuestion;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordAnswer, this.RequiresQuestionAndAnswer, true, false, this.maxPasswordAnswerLength))
			{
				status = MembershipCreateStatus.InvalidAnswer;
				return null;
			}
			string text;
			if (!string.IsNullOrEmpty(passwordAnswer))
			{
				text = this.Encrypt(passwordAnswer);
				if (this.maxPasswordAnswerLength > 0 && text.Length > this.maxPasswordAnswerLength)
				{
					status = MembershipCreateStatus.InvalidAnswer;
					return null;
				}
			}
			else
			{
				text = passwordAnswer;
			}
			if (password.Length < this.MinRequiredPasswordLength)
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			int num = 0;
			for (int i = 0; i < password.Length; i++)
			{
				if (!char.IsLetterOrDigit(password, i))
				{
					num++;
				}
			}
			if (num < this.MinRequiredNonAlphanumericCharacters)
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			if (this.PasswordStrengthRegularExpression.Length > 0 && !RegexUtil.IsMatch(password, this.PasswordStrengthRegularExpression, RegexOptions.None, this.passwordStrengthRegexTimeout))
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			ValidatePasswordEventArgs e = new ValidatePasswordEventArgs(username, password, true);
			this.OnValidatingPassword(e);
			if (e.Cancel)
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.CreationContainerDN, true);
				DirectoryEntry directoryEntry2 = null;
				DirectoryEntry directoryEntry3 = null;
				try
				{
					directoryEntry2 = directoryEntry.DirectoryEntry;
					directoryEntry2.AuthenticationType |= AuthenticationTypes.FastBind;
					directoryEntry3 = directoryEntry2.Children.Add(this.GetEscapedRdn("CN=" + username), "user");
					if (this.directoryInfo.DirectoryType == DirectoryType.AD)
					{
						string text2 = null;
						bool flag = false;
						if (this.usernameIsSAMAccountName)
						{
							text2 = username;
							flag = true;
						}
						else
						{
							int domainControllerLevel = this.GetDomainControllerLevel(directoryEntry2.Options.GetCurrentServerName());
							if (domainControllerLevel != 2)
							{
								text2 = this.GenerateAccountName();
								flag = true;
							}
						}
						if (flag)
						{
							directoryEntry3.Properties["sAMAccountName"].Value = text2;
						}
					}
					if (this.usernameIsUPN)
					{
						if (this.directoryInfo.DirectoryType == DirectoryType.AD && !this.IsUpnUnique(username))
						{
							status = MembershipCreateStatus.DuplicateUserName;
							return null;
						}
						directoryEntry3.Properties["userPrincipalName"].Value = username;
					}
					if (email != null)
					{
						if (this.RequiresUniqueEmail && !this.IsEmailUnique(directoryEntry2, username, email, false))
						{
							status = MembershipCreateStatus.DuplicateEmail;
							return null;
						}
						directoryEntry3.Properties[this.attributeMapEmail].Value = email;
					}
					if (passwordQuestion != null)
					{
						directoryEntry3.Properties[this.attributeMapPasswordQuestion].Value = passwordQuestion;
					}
					if (passwordAnswer != null)
					{
						directoryEntry3.Properties[this.attributeMapPasswordAnswer].Value = text;
					}
					try
					{
						directoryEntry3.CommitChanges();
					}
					catch (COMException ex)
					{
						if (ex.ErrorCode == -2147019886 || ex.ErrorCode == -2147016691)
						{
							status = MembershipCreateStatus.DuplicateUserName;
							return null;
						}
						if (ex.ErrorCode != -2147024865 || !(ex is DirectoryServicesCOMException))
						{
							throw;
						}
						DirectoryServicesCOMException ex2 = ex as DirectoryServicesCOMException;
						if (ex2.ExtendedError == 1315)
						{
							status = MembershipCreateStatus.InvalidUserName;
							return null;
						}
						throw;
					}
					try
					{
						this.SetPasswordPortIfApplicable(directoryEntry3);
						directoryEntry3.Invoke("SetPassword", new object[] { password });
						if (isApproved)
						{
							if (this.directoryInfo.DirectoryType == DirectoryType.AD)
							{
								int num2 = (int)PropertyManager.GetPropertyValue(directoryEntry3, "userAccountControl");
								num2 &= -35;
								directoryEntry3.Properties["userAccountControl"].Value = num2;
							}
							else
							{
								directoryEntry3.Properties["msDS-UserAccountDisabled"].Value = false;
							}
							directoryEntry3.CommitChanges();
						}
						else if (this.directoryInfo.DirectoryType == DirectoryType.ADAM)
						{
							directoryEntry3.Properties["msDS-UserAccountDisabled"].Value = true;
							directoryEntry3.CommitChanges();
						}
						if (this.directoryInfo.DirectoryType == DirectoryType.ADAM)
						{
							DirectoryEntry directoryEntry4 = new DirectoryEntry(this.directoryInfo.GetADsPath("CN=Readers,CN=Roles," + this.directoryInfo.ADAMPartitionDN), this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
							directoryEntry4.Properties["member"].Add(PropertyManager.GetPropertyValue(directoryEntry3, "distinguishedName"));
							directoryEntry4.CommitChanges();
						}
					}
					catch (COMException)
					{
						directoryEntry2.Children.Remove(directoryEntry3);
						throw;
					}
					catch (ProviderException)
					{
						directoryEntry2.Children.Remove(directoryEntry3);
						throw;
					}
					catch (TargetInvocationException ex3)
					{
						directoryEntry2.Children.Remove(directoryEntry3);
						if (!(ex3.InnerException is COMException))
						{
							throw;
						}
						COMException ex4 = (COMException)ex3.InnerException;
						int errorCode = ex4.ErrorCode;
						if (errorCode == -2147022651 || errorCode == -2147016657 || errorCode == -2147023571 || errorCode == -2147023569)
						{
							status = MembershipCreateStatus.InvalidPassword;
							return null;
						}
						if (errorCode == -2147463155 && this.directoryInfo.DirectoryType == DirectoryType.ADAM)
						{
							throw new ProviderException(SR.GetString("ADMembership_No_secure_conn_for_password"));
						}
						throw;
					}
					DirectoryEntry directoryEntry5 = null;
					bool flag2 = false;
					string text3;
					membershipUser = this.FindUser(directoryEntry3, "(objectClass=*)", global::System.DirectoryServices.SearchScope.Base, false, out directoryEntry5, out flag2, out text3);
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return membershipUser;
		}

		/// <summary>Updates the password question and answer for a user in the Active Directory store.</summary>
		/// <param name="username">The user to change the password question and answer for.</param>
		/// <param name="password">The password for the specified user.</param>
		/// <param name="newPasswordQuestion">The new password question for the specified user.</param>
		/// <param name="newPasswordAnswer">The new password answer for the specified user.</param>
		/// <returns>
		///     <see langword="true" /> if the update was successful; otherwise, <see langword="false" />. A value of <see langword="false" /> is also returned if the password is incorrect, the user is locked out, or the user does not exist in the Active Directory data store.</returns>
		/// <exception cref="T:System.NotSupportedException">The administrator has not mapped the password question-and-answer fields to attributes of the Active Directory schema.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is empty, or exceeds the maximum length for the user name (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to the <see langword="userPrincipalName" /> attribute and the <paramref name="username" /> parameter contains backslashes.- or -
		///         <paramref name="password" /> is a zero-length string.- or -
		///         <paramref name="password" /> exceeds the maximum password length (usually 128 characters).- or -
		///         <paramref name="newPasswordQuestion" /> is empty and the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresQuestionAndAnswer" /> property value is <see langword="true" />.- or -
		///         <paramref name="newPasswordQuestion" /> exceeds 256 characters.- or -
		///         <paramref name="newPasswordAnswer" /> exceeds 128 characters after the answer is encrypted.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="password" /> is <see langword="null" />.- or -
		///         <paramref name="newPasswordQuestion" /> is <see langword="null" /> and <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresQuestionAndAnswer" /> property is <see langword="true" />.- or -
		///         <paramref name="newPasswordAnswer" /> is <see langword="null" /> and <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresQuestionAndAnswer" /> property is <see langword="true" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The machineKey Element (ASP.NET Settings Schema) configuration element indicates an auto-generated machine encryption key. You must explicitly set the <see langword="decriptionKey" /> attribute of the machineKey Element (ASP.NET Settings Schema) element to store password answers with the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.ChangePasswordQuestionAndAnswer(System.String,System.String,System.String,System.String)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004ADE RID: 19166 RVA: 0x000FA2F0 File Offset: 0x000F84F0
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (newPasswordQuestion != null && this.attributeMapPasswordQuestion == null)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_PasswordQ_not_supported"));
			}
			if (newPasswordAnswer != null && this.attributeMapPasswordAnswer == null)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_PasswordA_not_supported"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			this.CheckPassword(password, this.maxPasswordLength, "password");
			SecUtility.CheckParameter(ref newPasswordQuestion, this.RequiresQuestionAndAnswer, true, false, this.maxPasswordQuestionLength, "newPasswordQuestion");
			this.CheckPasswordAnswer(ref newPasswordAnswer, this.RequiresQuestionAndAnswer, this.maxPasswordAnswerLength, "newPasswordAnswer");
			string text;
			if (!string.IsNullOrEmpty(newPasswordAnswer))
			{
				text = this.Encrypt(newPasswordAnswer);
				if (this.maxPasswordAnswerLength > 0 && text.Length > this.maxPasswordAnswerLength)
				{
					throw new ArgumentException(SR.GetString("ADMembership_Parameter_too_long", new object[] { "newPasswordAnswer" }), "newPasswordAnswer");
				}
			}
			else
			{
				text = newPasswordAnswer;
			}
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				DirectoryEntry directoryEntry3 = null;
				bool flag = false;
				try
				{
					string text3;
					if (this.EnablePasswordReset)
					{
						MembershipUser membershipUser;
						if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
						{
							string text2 = null;
							membershipUser = this.FindUserAndSAMAccountName(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out directoryEntry3, out flag, out text2);
							text3 = this.directoryInfo.DomainName + "\\" + text2;
						}
						else
						{
							membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out directoryEntry3, out flag);
							text3 = username;
						}
						if (membershipUser == null)
						{
							return false;
						}
						if (membershipUser.IsLockedOut)
						{
							return false;
						}
					}
					else
					{
						if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
						{
							string text4 = null;
							directoryEntry3 = this.FindUserEntryAndSAMAccountName(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out text4);
							text3 = this.directoryInfo.DomainName + "\\" + text4;
						}
						else
						{
							directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}));
							text3 = username;
						}
						if (directoryEntry3 == null)
						{
							return false;
						}
					}
					if (!this.ValidateCredentials(text3, password))
					{
						return false;
					}
					if (this.EnablePasswordReset && flag)
					{
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerCount].Value = 0;
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerTime].Value = 0;
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerLockoutTime].Value = 0;
					}
					if (newPasswordQuestion == null)
					{
						if (this.attributeMapPasswordQuestion != null && directoryEntry3.Properties.Contains(this.attributeMapPasswordQuestion))
						{
							directoryEntry3.Properties[this.attributeMapPasswordQuestion].Clear();
						}
					}
					else
					{
						directoryEntry3.Properties[this.attributeMapPasswordQuestion].Value = newPasswordQuestion;
					}
					if (newPasswordAnswer == null)
					{
						if (this.attributeMapPasswordAnswer != null && directoryEntry3.Properties.Contains(this.attributeMapPasswordAnswer))
						{
							directoryEntry3.Properties[this.attributeMapPasswordAnswer].Clear();
						}
					}
					else
					{
						directoryEntry3.Properties[this.attributeMapPasswordAnswer].Value = text;
					}
					directoryEntry3.CommitChanges();
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return true;
		}

		/// <summary>Returns the password of the specified user from the database. The <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> class does not support this method.</summary>
		/// <param name="username">The user to retrieve the password for.</param>
		/// <param name="passwordAnswer">The password answer for the user.</param>
		/// <returns>Always throws a <see cref="T:System.NotSupportedException" /> exception.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> does not support password retrieval.</exception>
		// Token: 0x06004ADF RID: 19167 RVA: 0x000FA740 File Offset: 0x000F8940
		public override string GetPassword(string username, string passwordAnswer)
		{
			throw new NotSupportedException(SR.GetString("ADMembership_PasswordRetrieval_not_supported_AD"));
		}

		/// <summary>Changes the password for the specified user.</summary>
		/// <param name="username">The name of the user to update the password for.</param>
		/// <param name="oldPassword">The current password for the specified user.</param>
		/// <param name="newPassword">The new password for the specified user.</param>
		/// <returns>
		///     <see langword="true" /> if the password was updated successfully; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is empty, or exceeds the maximum length for the user name (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to the <see langword="userPrincipalName" /> attribute and the <paramref name="username" /> parameter contains backslashes.- or -
		///         <paramref name="oldPassword" /> or <paramref name="newPassword" /> is a zero-length string.- or -
		///         <paramref name="oldPassword" /> or <paramref name="newPassword" /> exceeds the maximum password length (usually 128 characters).- or -
		///         <paramref name="newPassword" /> is less than the minimum password size specified in the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.MinRequiredPasswordLength" /> property - or -
		///         <paramref name="newPassword" /> contains fewer than the number of non-alphabetic characters specified in the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.MinRequiredNonAlphanumericCharacters" /> property.- or -
		///         <paramref name="newPassword" /> fails validation by the regular expression defined in the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.PasswordStrengthRegularExpression" /> property.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="oldPassword" /> is <see langword="null" />.- or -
		///         <paramref name="newPassword" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.Security.MembershipPasswordException">
		///         <paramref name="newPassword" /> does not meet the complexity requirements defined by the Active Directory server.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">A secure connection could not be made to an Active Directory Application Mode server.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.ChangePassword(System.String,System.String,System.String)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.Exception">An unhandled exception occurred.</exception>
		// Token: 0x06004AE0 RID: 19168 RVA: 0x000FA754 File Offset: 0x000F8954
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override bool ChangePassword(string username, string oldPassword, string newPassword)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			this.CheckPassword(oldPassword, this.maxPasswordLength, "oldPassword");
			this.CheckPassword(newPassword, this.maxPasswordLength, "newPassword");
			if (newPassword.Length < this.MinRequiredPasswordLength)
			{
				throw new ArgumentException(SR.GetString("Password_too_short", new object[]
				{
					"newPassword",
					this.MinRequiredPasswordLength.ToString(CultureInfo.InvariantCulture)
				}));
			}
			int num = 0;
			for (int i = 0; i < newPassword.Length; i++)
			{
				if (!char.IsLetterOrDigit(newPassword, i))
				{
					num++;
				}
			}
			if (num < this.MinRequiredNonAlphanumericCharacters)
			{
				throw new ArgumentException(SR.GetString("Password_need_more_non_alpha_numeric_chars", new object[]
				{
					"newPassword",
					this.MinRequiredNonAlphanumericCharacters.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (this.PasswordStrengthRegularExpression.Length > 0 && !RegexUtil.IsMatch(newPassword, this.PasswordStrengthRegularExpression, RegexOptions.None, this.passwordStrengthRegexTimeout))
			{
				throw new ArgumentException(SR.GetString("Password_does_not_match_regular_expression", new object[] { "newPassword" }));
			}
			ValidatePasswordEventArgs e = new ValidatePasswordEventArgs(username, newPassword, false);
			this.OnValidatingPassword(e);
			if (!e.Cancel)
			{
				try
				{
					DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
					DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
					DirectoryEntry directoryEntry3 = null;
					bool flag = false;
					try
					{
						string text2;
						if (this.EnablePasswordReset)
						{
							MembershipUser membershipUser;
							if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
							{
								string text = null;
								membershipUser = this.FindUserAndSAMAccountName(directoryEntry2, string.Concat(new string[]
								{
									"(",
									this.attributeMapUsername,
									"=",
									this.GetEscapedFilterValue(username),
									")"
								}), out directoryEntry3, out flag, out text);
								text2 = this.directoryInfo.DomainName + "\\" + text;
							}
							else
							{
								membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
								{
									"(",
									this.attributeMapUsername,
									"=",
									this.GetEscapedFilterValue(username),
									")"
								}), out directoryEntry3, out flag);
								text2 = username;
							}
							if (membershipUser == null)
							{
								return false;
							}
							if (membershipUser.IsLockedOut)
							{
								return false;
							}
						}
						else
						{
							if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
							{
								string text3 = null;
								directoryEntry3 = this.FindUserEntryAndSAMAccountName(directoryEntry2, string.Concat(new string[]
								{
									"(",
									this.attributeMapUsername,
									"=",
									this.GetEscapedFilterValue(username),
									")"
								}), out text3);
								text2 = this.directoryInfo.DomainName + "\\" + text3;
							}
							else
							{
								directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
								{
									"(",
									this.attributeMapUsername,
									"=",
									this.GetEscapedFilterValue(username),
									")"
								}));
								text2 = username;
							}
							if (directoryEntry3 == null)
							{
								return false;
							}
						}
						directoryEntry3.Username = (this.usernameIsSAMAccountName ? (this.directoryInfo.DomainName + "\\" + text2) : text2);
						directoryEntry3.Password = oldPassword;
						directoryEntry3.AuthenticationType = this.directoryInfo.GetAuthenticationTypes(this.directoryInfo.ConnectionProtection, (this.directoryInfo.DirectoryType == DirectoryType.AD) ? CredentialsType.Windows : CredentialsType.NonWindows);
						try
						{
							this.SetPasswordPortIfApplicable(directoryEntry3);
							directoryEntry3.Invoke("ChangePassword", new object[] { oldPassword, newPassword });
						}
						catch (COMException ex)
						{
							if (ex.ErrorCode == -2147023570)
							{
								return false;
							}
							throw;
						}
						catch (TargetInvocationException ex2)
						{
							if (!(ex2.InnerException is COMException))
							{
								throw;
							}
							COMException ex3 = (COMException)ex2.InnerException;
							int errorCode = ex3.ErrorCode;
							if (errorCode == -2147022651 || errorCode == -2147016657 || errorCode == -2147023571 || errorCode == -2147023569)
							{
								throw new MembershipPasswordException(SR.GetString("Membership_InvalidPassword"), ex3);
							}
							if (errorCode == -2147463155 && this.directoryInfo.DirectoryType == DirectoryType.ADAM)
							{
								throw new ProviderException(SR.GetString("ADMembership_No_secure_conn_for_password"));
							}
							throw;
						}
						if (this.EnablePasswordReset && flag)
						{
							directoryEntry3.Username = this.directoryInfo.GetUsername();
							directoryEntry3.Password = this.directoryInfo.GetPassword();
							directoryEntry3.AuthenticationType = this.directoryInfo.AuthenticationTypes;
							this.ResetBadPasswordAnswerAttributes(directoryEntry3);
						}
					}
					finally
					{
						if (directoryEntry3 != null)
						{
							directoryEntry3.Dispose();
						}
						directoryEntry.Close();
					}
				}
				catch
				{
					throw;
				}
				return true;
			}
			if (e.FailureInformation != null)
			{
				throw e.FailureInformation;
			}
			throw new ArgumentException(SR.GetString("Membership_Custom_Password_Validation_Failure"), "newPassword");
		}

		/// <summary>Resets a user's password to a new, automatically generated password.</summary>
		/// <param name="username">The user to reset the password for.</param>
		/// <param name="passwordAnswer">The password answer for the specified user.</param>
		/// <returns>The new password for the specified user.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.ResetPassword(System.String,System.String)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnablePasswordReset" /> property value is <see langword="false" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="passwordAnswer" /> is <see langword="null" />.- or -
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="passwordAnswer" /> is empty after trimming- or -
		///         <paramref name="passwordAnswer" /> exceeds 128 characters.- or -
		///         <paramref name="username" /> is empty, or exceeds the maximum length allowed for user names (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to <see langword="userPrincipalName" /> but the <paramref name="username" /> parameter contains backslashes.</exception>
		/// <exception cref="T:System.Web.Security.MembershipPasswordException">The user is locked out because of too many bad logon attempts or too many attempted password-answer reset attempts.- or -
		///         <paramref name="passwordAnswer" /> does not match the stored password answer.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The user specified in <paramref name="username" /> does not exist in the Active Directory data store.- or -A generated password does not pass a custom validation handler.- or -The generated password is not complex enough to satisfy custom password policies set on the Active Directory server.- or -A secure connection cannot be made to an Active Directory Application Mode server to set the new password.</exception>
		/// <exception cref="T:System.Exception">An unhandled exception occurred.</exception>
		// Token: 0x06004AE1 RID: 19169 RVA: 0x000FACB8 File Offset: 0x000F8EB8
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override string ResetPassword(string username, string passwordAnswer)
		{
			string text = null;
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (!this.EnablePasswordReset)
			{
				throw new NotSupportedException(SR.GetString("Not_configured_to_support_password_resets"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			this.CheckPasswordAnswer(ref passwordAnswer, this.RequiresQuestionAndAnswer, this.maxPasswordAnswerLength, "passwordAnswer");
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				DirectoryEntry directoryEntry3 = null;
				bool flag = false;
				try
				{
					MembershipUser membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(username),
						")"
					}), out directoryEntry3, out flag);
					if (membershipUser == null)
					{
						throw new ProviderException(SR.GetString("Membership_UserNotFound"));
					}
					if (membershipUser.IsLockedOut)
					{
						throw new MembershipPasswordException(SR.GetString("Membership_AccountLockOut"));
					}
					string text2 = this.Decrypt((string)PropertyManager.GetPropertyValue(directoryEntry3, this.attributeMapPasswordAnswer));
					if (!StringUtil.EqualsIgnoreCase(passwordAnswer, text2))
					{
						this.UpdateBadPasswordAnswerAttributes(directoryEntry3);
						throw new MembershipPasswordException(SR.GetString("Membership_WrongAnswer"));
					}
					if (flag)
					{
						this.ResetBadPasswordAnswerAttributes(directoryEntry3);
					}
					this.SetPasswordPortIfApplicable(directoryEntry3);
					text = this.GeneratePassword();
					ValidatePasswordEventArgs e = new ValidatePasswordEventArgs(username, text, false);
					this.OnValidatingPassword(e);
					if (e.Cancel)
					{
						if (e.FailureInformation != null)
						{
							throw e.FailureInformation;
						}
						throw new ProviderException(SR.GetString("Membership_Custom_Password_Validation_Failure"));
					}
					else
					{
						directoryEntry3.Invoke("SetPassword", new object[] { text });
					}
				}
				catch (TargetInvocationException ex)
				{
					if (!(ex.InnerException is COMException))
					{
						throw;
					}
					COMException ex2 = (COMException)ex.InnerException;
					int errorCode = ex2.ErrorCode;
					if (errorCode == -2147022651 || errorCode == -2147016657 || errorCode == -2147023571 || errorCode == -2147023569)
					{
						throw new ProviderException(SR.GetString("ADMembership_Generated_password_not_complex"), ex2);
					}
					if (errorCode == -2147463155 && this.directoryInfo.DirectoryType == DirectoryType.ADAM)
					{
						throw new ProviderException(SR.GetString("ADMembership_No_secure_conn_for_password"));
					}
					throw;
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		/// <summary>Clears a lock so that a membership user can be validated.</summary>
		/// <param name="username">The name of the membership user to clear the lock status for.</param>
		/// <returns>
		///     <see langword="true" /> if the membership user was successfully unlocked; otherwise, <see langword="false" />. The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.UnlockUser(System.String)" /> method also returns <see langword="false" /> when the membership user is not found in the data store.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is empty, or exceeds the maximum length allowed for user names (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to <see langword="userPrincipalName" /> but the <paramref name="username" /> parameter contains backslashes.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.UnlockUser(System.String)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004AE2 RID: 19170 RVA: 0x000FAF50 File Offset: 0x000F9150
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override bool UnlockUser(string username)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				DirectoryEntry directoryEntry3 = null;
				try
				{
					directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(username),
						")"
					}));
					if (directoryEntry3 == null)
					{
						return false;
					}
					directoryEntry3.Properties["lockoutTime"].Value = 0;
					if (this.EnablePasswordReset)
					{
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerCount].Value = 0;
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerTime].Value = 0;
						directoryEntry3.Properties[this.attributeMapFailedPasswordAnswerLockoutTime].Value = 0;
					}
					directoryEntry3.CommitChanges();
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return true;
		}

		/// <summary>Updates information about a user in the Active Directory data store.</summary>
		/// <param name="user">A <see cref="T:System.Web.Security.MembershipUser" /> instance representing the user to update and the updated information for the user.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.UpdateUser(System.Web.Security.MembershipUser)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="user" /> is <see langword="null" />.- or -The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresUniqueEmail" /> property is <see langword="true" /> but the email address from the supplied <see cref="T:System.Web.Security.MembershipUser" /> instance is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.Security.MembershipUser.Email" /> property is empty after trimming.- or -The <see cref="P:System.Web.Security.MembershipUser.Email" /> property exceeds 256 characters.- or -The <see cref="P:System.Web.Security.MembershipUser.Comment" /> property exceeds 1024 characters.- or -The <see cref="P:System.Web.Security.MembershipUser.Comment" /> property is empty.- or -The user name from the supplied <see cref="T:System.Web.Security.MembershipUser" /> instance is empty, or exceeds the maximum length allowed for user names (usually 256 characters).- or -The user name from the supplied <see cref="T:System.Web.Security.MembershipUser" /> instance contains commas.- or -The user name is mapped to <see langword="userPrincipalName" /> but the user name from the supplied <see cref="T:System.Web.Security.MembershipUser" /> instance contains backslashes.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The specified user is not found in the Active Directory data store.- or -The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresUniqueEmail" /> property is <see langword="true" />, and the new value of the <see cref="P:System.Web.Security.MembershipUser.Email" /> property duplicates an existing e-mail address.</exception>
		// Token: 0x06004AE3 RID: 19171 RVA: 0x000FB0A4 File Offset: 0x000F92A4
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override void UpdateUser(MembershipUser user)
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			ActiveDirectoryMembershipUser activeDirectoryMembershipUser = user as ActiveDirectoryMembershipUser;
			if (activeDirectoryMembershipUser != null)
			{
				flag = activeDirectoryMembershipUser.emailModified;
				flag2 = activeDirectoryMembershipUser.commentModified;
				flag3 = activeDirectoryMembershipUser.isApprovedModified;
			}
			string userName = user.UserName;
			this.CheckUserName(ref userName, this.maxUsernameLength, "UserName");
			string email = user.Email;
			if (flag)
			{
				SecUtility.CheckParameter(ref email, this.RequiresUniqueEmail, this.RequiresUniqueEmail, false, this.maxEmailLength, "Email");
			}
			if (flag2 && user.Comment != null)
			{
				if (user.Comment.Length == 0)
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[] { "Comment" }), "Comment");
				}
				if (this.maxCommentLength > 0 && user.Comment.Length > this.maxCommentLength)
				{
					throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
					{
						"Comment",
						this.maxCommentLength.ToString(CultureInfo.InvariantCulture)
					}), "Comment");
				}
			}
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				DirectoryEntry directoryEntry3 = null;
				try
				{
					directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(user.UserName),
						")"
					}));
					if (directoryEntry3 == null)
					{
						throw new ProviderException(SR.GetString("Membership_UserNotFound"));
					}
					if (!flag && !flag2 && !flag3)
					{
						return;
					}
					if (flag)
					{
						if (email == null)
						{
							if (directoryEntry3.Properties.Contains(this.attributeMapEmail))
							{
								directoryEntry3.Properties[this.attributeMapEmail].Clear();
							}
						}
						else
						{
							if (this.RequiresUniqueEmail && !this.IsEmailUnique(null, user.UserName, email, true))
							{
								throw new ProviderException(SR.GetString("Membership_DuplicateEmail"));
							}
							directoryEntry3.Properties[this.attributeMapEmail].Value = email;
						}
					}
					if (flag2)
					{
						if (user.Comment == null)
						{
							if (directoryEntry3.Properties.Contains("comment"))
							{
								directoryEntry3.Properties["comment"].Clear();
							}
						}
						else
						{
							directoryEntry3.Properties["comment"].Value = user.Comment;
						}
					}
					if (flag3)
					{
						if (this.directoryInfo.DirectoryType == DirectoryType.AD)
						{
							int num = (int)PropertyManager.GetPropertyValue(directoryEntry3, "userAccountControl");
							if (user.IsApproved)
							{
								num &= -3;
							}
							else
							{
								num |= 2;
							}
							directoryEntry3.Properties["userAccountControl"].Value = num;
						}
						else
						{
							directoryEntry3.Properties["msDS-UserAccountDisabled"].Value = !user.IsApproved;
						}
					}
					directoryEntry3.CommitChanges();
					if (activeDirectoryMembershipUser != null)
					{
						activeDirectoryMembershipUser.emailModified = false;
						activeDirectoryMembershipUser.commentModified = false;
						activeDirectoryMembershipUser.isApprovedModified = false;
					}
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Verifies that the specified user name and password exist in the Active Directory data store.</summary>
		/// <param name="username">The name of the user to validate.</param>
		/// <param name="password">The password for the specified user.</param>
		/// <returns>
		///     <see langword="true" /> if the specified <paramref name="username" /> and <paramref name="password" /> are valid; otherwise, <see langword="false" />. If the user specified does not exist in the Active Directory data store, the <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.ValidateUser(System.String,System.String)" /> method returns <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.ValidateUser(System.String,System.String)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004AE4 RID: 19172 RVA: 0x000FB414 File Offset: 0x000F9614
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public override bool ValidateUser(string username, string password)
		{
			if (this.ValidateUserCore(username, password))
			{
				PerfCounters.IncrementCounter(AppPerfCounter.MEMBER_SUCCESS);
				WebBaseEvent.RaiseSystemEvent(null, 4002, username);
				return true;
			}
			PerfCounters.IncrementCounter(AppPerfCounter.MEMBER_FAIL);
			WebBaseEvent.RaiseSystemEvent(null, 4006, username);
			return false;
		}

		// Token: 0x06004AE5 RID: 19173 RVA: 0x000FB44C File Offset: 0x000F964C
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		private bool ValidateUserCore(string username, string password)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (!SecUtility.ValidateParameter(ref username, true, true, true, this.maxUsernameLength))
			{
				return false;
			}
			if (this.usernameIsUPN && username.IndexOf('\\') != -1)
			{
				return false;
			}
			if (!this.ValidatePassword(password, this.maxPasswordLength))
			{
				return false;
			}
			bool flag = false;
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				DirectoryEntry directoryEntry3 = null;
				bool flag2 = false;
				try
				{
					string text2;
					if (this.EnablePasswordReset)
					{
						MembershipUser membershipUser;
						if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
						{
							string text = null;
							membershipUser = this.FindUserAndSAMAccountName(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out directoryEntry3, out flag2, out text);
							text2 = this.directoryInfo.DomainName + "\\" + text;
						}
						else
						{
							membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out directoryEntry3, out flag2);
							text2 = username;
						}
						if (membershipUser == null)
						{
							return false;
						}
						if (membershipUser.IsLockedOut)
						{
							return false;
						}
					}
					else
					{
						if (this.directoryInfo.DirectoryType == DirectoryType.AD && this.usernameIsUPN && username.IndexOf('@') == -1)
						{
							string text3 = null;
							directoryEntry3 = this.FindUserEntryAndSAMAccountName(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}), out text3);
							text2 = this.directoryInfo.DomainName + "\\" + text3;
						}
						else
						{
							directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
							{
								"(",
								this.attributeMapUsername,
								"=",
								this.GetEscapedFilterValue(username),
								")"
							}));
							text2 = username;
						}
						if (directoryEntry3 == null)
						{
							return false;
						}
					}
					flag = this.ValidateCredentials(text2, password);
					if (this.EnablePasswordReset && flag && flag2)
					{
						this.ResetBadPasswordAnswerAttributes(directoryEntry3);
					}
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		/// <summary>Gets the membership user information associated with the specified user key.</summary>
		/// <param name="providerUserKey">The unique identifier for the user.</param>
		/// <param name="userIsOnline">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetUser(System.Object,System.Boolean)" /> method ignores this parameter.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> instance representing the user specified. If no user is found in the Active Directory data store for the specified <paramref name="providerUserKey" /> value, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetUser(System.Object,System.Boolean)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerUserKey" /> is not of type <see cref="T:System.Security.Principal.SecurityIdentifier" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerUserKey" /> is <see langword="null" />.</exception>
		// Token: 0x06004AE6 RID: 19174 RVA: 0x000FB700 File Offset: 0x000F9900
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
		{
			MembershipUser membershipUser = null;
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (providerUserKey == null)
			{
				throw new ArgumentNullException("providerUserKey");
			}
			if (!(providerUserKey is SecurityIdentifier))
			{
				throw new ArgumentException(SR.GetString("ADMembership_InvalidProviderUserKey"), "providerUserKey");
			}
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				try
				{
					SecurityIdentifier securityIdentifier = providerUserKey as SecurityIdentifier;
					StringBuilder stringBuilder = new StringBuilder();
					int binaryLength = securityIdentifier.BinaryLength;
					byte[] array = new byte[binaryLength];
					securityIdentifier.GetBinaryForm(array, 0);
					for (int i = 0; i < binaryLength; i++)
					{
						stringBuilder.Append("\\");
						stringBuilder.Append(array[i].ToString("x2", NumberFormatInfo.InvariantInfo));
					}
					bool flag = false;
					DirectoryEntry directoryEntry3;
					membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=*)(objectSid=",
						stringBuilder.ToString(),
						")"
					}), out directoryEntry3, out flag);
				}
				finally
				{
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return membershipUser;
		}

		/// <summary>Gets the membership user information associated with the specified user name.</summary>
		/// <param name="username">The name of the user to get information for.</param>
		/// <param name="userIsOnline">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetUser(System.String,System.Boolean)" /> method ignores this parameter.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> instance representing the user specified. If no user is found in the Active Directory data store for the specified <paramref name="username" /> value, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is empty, or exceeds the maximum length for the user name (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to the <see langword="userPrincipalName" /> attribute and the <paramref name="username" /> parameter contains backslashes.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetUser(System.String,System.Boolean)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004AE7 RID: 19175 RVA: 0x000FB848 File Offset: 0x000F9A48
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUser GetUser(string username, bool userIsOnline)
		{
			MembershipUser membershipUser = null;
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				try
				{
					bool flag = false;
					DirectoryEntry directoryEntry3;
					membershipUser = this.FindUser(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(username),
						")"
					}), out directoryEntry3, out flag);
				}
				finally
				{
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return membershipUser;
		}

		/// <summary>Gets the user name associated with the specified e-mail address.</summary>
		/// <param name="email">The e-mail address to search for.</param>
		/// <returns>The user name associated with the specified e-mail address.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="email" /> exceeds 256 characters- or -after trimming, <paramref name="email" /> is empty.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">More than one user exists in the data store with the same e-mail address and the <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.RequiresUniqueEmail" /> property value is <see langword="true" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The provider is not initialized.</exception>
		// Token: 0x06004AE8 RID: 19176 RVA: 0x000FB914 File Offset: 0x000F9B14
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override string GetUserNameByEmail(string email)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			SecUtility.CheckParameter(ref email, false, true, false, this.maxEmailLength, "email");
			string text = null;
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				SearchResultCollection searchResultCollection = null;
				try
				{
					DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry2);
					if (email != null)
					{
						directorySearcher.Filter = string.Concat(new string[]
						{
							"(&(objectCategory=person)(objectClass=user)(",
							this.attributeMapUsername,
							"=*)(",
							this.attributeMapEmail,
							"=",
							this.GetEscapedFilterValue(email),
							"))"
						});
					}
					else
					{
						directorySearcher.Filter = string.Concat(new string[] { "(&(objectCategory=person)(objectClass=user)(", this.attributeMapUsername, "=*)(!(", this.attributeMapEmail, "=*)))" });
					}
					directorySearcher.SearchScope = global::System.DirectoryServices.SearchScope.Subtree;
					directorySearcher.PropertiesToLoad.Add(this.attributeMapUsername);
					if (this.directoryInfo.ClientSearchTimeout != -1)
					{
						directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
					}
					if (this.directoryInfo.ServerSearchTimeout != -1)
					{
						directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
					}
					searchResultCollection = directorySearcher.FindAll();
					bool flag = false;
					foreach (object obj in searchResultCollection)
					{
						SearchResult searchResult = (SearchResult)obj;
						if (!flag)
						{
							text = (string)PropertyManager.GetSearchResultPropertyValue(searchResult, this.attributeMapUsername);
							flag = true;
							if (!this.RequiresUniqueEmail)
							{
								break;
							}
						}
						else
						{
							if (this.RequiresUniqueEmail)
							{
								throw new ProviderException(SR.GetString("Membership_more_than_one_user_with_email"));
							}
							break;
						}
					}
				}
				finally
				{
					if (searchResultCollection != null)
					{
						searchResultCollection.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		/// <summary>Removes a user's membership information from the Active Directory data store.</summary>
		/// <param name="username">The name of the user to delete.</param>
		/// <param name="deleteAllRelatedData">This parameter is ignored by the <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.DeleteUser(System.String,System.Boolean)" /> method. </param>
		/// <returns>
		///     <see langword="true" /> if the user was deleted; otherwise, <see langword="false" /> if the user was not found in the data store.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is empty, or exceeds the maximum length for the user name (usually 256 characters).- or -
		///         <paramref name="username" /> contains commas.- or -The user name is mapped to the <see langword="userPrincipalName" /> attribute and the <paramref name="userName" /> parameter contains backslashes.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.InteropServices.COMException">An error occurred while attempting to delete the user.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.DeleteUser(System.String,System.Boolean)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		// Token: 0x06004AE9 RID: 19177 RVA: 0x000FBB68 File Offset: 0x000F9D68
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override bool DeleteUser(string username, bool deleteAllRelatedData)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			this.CheckUserName(ref username, this.maxUsernameLength, "username");
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.CreationContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				directoryEntry2.AuthenticationType |= AuthenticationTypes.FastBind;
				DirectoryEntry directoryEntry3 = null;
				try
				{
					string text;
					directoryEntry3 = this.FindUserEntry(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(username),
						")"
					}), global::System.DirectoryServices.SearchScope.OneLevel, false, out text);
					if (directoryEntry3 == null)
					{
						return false;
					}
					directoryEntry2.Children.Remove(directoryEntry3);
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode == -2147016656)
					{
						return false;
					}
					throw;
				}
				finally
				{
					if (directoryEntry3 != null)
					{
						directoryEntry3.Dispose();
					}
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return true;
		}

		/// <summary>Generates a random password.</summary>
		/// <returns>A random password.</returns>
		// Token: 0x06004AEA RID: 19178 RVA: 0x000FBC84 File Offset: 0x000F9E84
		public virtual string GeneratePassword()
		{
			return Membership.GeneratePassword((this.MinRequiredPasswordLength < 14) ? 14 : this.MinRequiredPasswordLength, this.MinRequiredNonAlphanumericCharacters);
		}

		/// <summary>Gets a collection of all the users stored in an Active Directory data source.</summary>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains the total number of records returned in the collection. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> containing <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> instances beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetAllUsers(System.Int32,System.Int32,System.Int32@)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than 0.-or
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageSize" /> multiplied by <paramref name="pageIndex" />, plus <paramref name="pageSize" />, minus 1 is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnableSearchMethods" /> property is <see langword="false" />.</exception>
		// Token: 0x06004AEB RID: 19179 RVA: 0x000FBCA5 File Offset: 0x000F9EA5
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
		{
			return this.FindUsersByName("*", pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</summary>
		/// <returns>A <see cref="T:System.NotSupportedException" /> in all cases.</returns>
		/// <exception cref="T:System.NotSupportedException">Any call to the <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.GetNumberOfUsersOnline" /> method.</exception>
		// Token: 0x06004AEC RID: 19180 RVA: 0x000FBCB5 File Offset: 0x000F9EB5
		public override int GetNumberOfUsersOnline()
		{
			throw new NotSupportedException(SR.GetString("ADMembership_OnlineUsers_not_supported"));
		}

		/// <summary>Returns a collection of users from the Active Directory data store based on the user name.</summary>
		/// <param name="usernameToMatch">The user name or portion of a user name to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains the total number of records returned in the collection. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> containing <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> instances beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.FindUsersByName(System.String,System.Int32,System.Int32,System.Int32@)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is empty, or exceeds the maximum length for the user name (usually 256 characters).- or -
		///         <paramref name="usernameToMatch" /> contains commas.- or -
		///         <paramref name="pageIndex" /> is less than 0.-or
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageSize" /> multiplied by <paramref name="pageIndex" />, plus <paramref name="pageSize" />, minus 1 is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnableSearchMethods" /> property is <see langword="false" />.</exception>
		// Token: 0x06004AED RID: 19181 RVA: 0x000FBCC8 File Offset: 0x000F9EC8
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (!this.EnableSearchMethods)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_Provider_SearchMethods_not_supported"));
			}
			SecUtility.CheckParameter(ref usernameToMatch, true, true, true, this.maxUsernameLength, "usernameToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			long num = (long)pageIndex * (long)pageSize + (long)pageSize - 1L;
			if (num > 2147483647L)
			{
				throw new ArgumentException(SR.GetString("PageIndex_PageSize_bad"), "pageIndex and pageSize");
			}
			MembershipUserCollection membershipUserCollection;
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				try
				{
					totalRecords = 0;
					membershipUserCollection = this.FindUsers(directoryEntry2, string.Concat(new string[]
					{
						"(",
						this.attributeMapUsername,
						"=",
						this.GetEscapedFilterValue(usernameToMatch, false),
						")"
					}), this.attributeMapUsername, pageIndex, pageSize, out totalRecords);
				}
				finally
				{
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return membershipUserCollection;
		}

		/// <summary>Returns a collection of membership users from the Active Directory data store based on the user's e-mail address.</summary>
		/// <param name="emailToMatch">E-mail address or portion of e-mail address to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains the total number of users returned in the collection. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> containing <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> instances beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.Security.ActiveDirectoryMembershipProvider.FindUsersByEmail(System.String,System.Int32,System.Int32,System.Int32@)" /> method is called before the <see cref="T:System.Web.Security.ActiveDirectoryMembershipProvider" /> instance is initialized.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="emailToMatch" /> is empty.- or -
		///         <paramref name="emailToMatch" /> exceeds 256 characters.- or -
		///         <paramref name="pageIndex" /> is less than 0.- or -
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageSize" /> multiplied by <paramref name="pageIndex" />, plus <paramref name="pageSize" />, minus 1 is greater than <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.Security.ActiveDirectoryMembershipProvider.EnableSearchMethods" /> property is <see langword="false" />.</exception>
		// Token: 0x06004AEE RID: 19182 RVA: 0x000FBE0C File Offset: 0x000FA00C
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
		[DirectoryServicesPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
		public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			if (!this.initialized)
			{
				throw new InvalidOperationException(SR.GetString("ADMembership_Provider_not_initialized"));
			}
			if (!this.EnableSearchMethods)
			{
				throw new NotSupportedException(SR.GetString("ADMembership_Provider_SearchMethods_not_supported"));
			}
			SecUtility.CheckParameter(ref emailToMatch, false, true, false, this.maxEmailLength, "emailToMatch");
			if (pageIndex < 0)
			{
				throw new ArgumentException(SR.GetString("PageIndex_bad"), "pageIndex");
			}
			if (pageSize < 1)
			{
				throw new ArgumentException(SR.GetString("PageSize_bad"), "pageSize");
			}
			long num = (long)pageIndex * (long)pageSize + (long)pageSize - 1L;
			if (num > 2147483647L)
			{
				throw new ArgumentException(SR.GetString("PageIndex_PageSize_bad"), "pageIndex and pageSize");
			}
			MembershipUserCollection membershipUserCollection;
			try
			{
				DirectoryEntryHolder directoryEntry = ActiveDirectoryConnectionHelper.GetDirectoryEntry(this.directoryInfo, this.directoryInfo.ContainerDN, true);
				DirectoryEntry directoryEntry2 = directoryEntry.DirectoryEntry;
				try
				{
					totalRecords = 0;
					string text;
					if (emailToMatch != null)
					{
						text = string.Concat(new string[]
						{
							"(",
							this.attributeMapUsername,
							"=*)(",
							this.attributeMapEmail,
							"=",
							this.GetEscapedFilterValue(emailToMatch, false),
							")"
						});
					}
					else
					{
						text = string.Concat(new string[] { "(", this.attributeMapUsername, "=*)(!(", this.attributeMapEmail, "=*))" });
					}
					membershipUserCollection = this.FindUsers(directoryEntry2, text, this.attributeMapEmail, pageIndex, pageSize, out totalRecords);
				}
				finally
				{
					directoryEntry.Close();
				}
			}
			catch
			{
				throw;
			}
			return membershipUserCollection;
		}

		// Token: 0x06004AEF RID: 19183 RVA: 0x000FBFA4 File Offset: 0x000FA1A4
		private bool ValidateCredentials(string username, string password)
		{
			bool flag = false;
			NetworkCredential networkCredential = (this.usernameIsSAMAccountName ? new NetworkCredential(username, password, this.directoryInfo.DomainName) : DirectoryInformation.GetCredentialsWithDomain(new NetworkCredential(username, password)));
			if (this.directoryInfo.ConcurrentBindSupported)
			{
				try
				{
					this.connection.Bind(networkCredential);
					return true;
				}
				catch (LdapException ex)
				{
					if (ex.ErrorCode == 49)
					{
						return false;
					}
					throw;
				}
			}
			LdapConnection ldapConnection = this.directoryInfo.CreateNewLdapConnection(this.authTypeForValidation);
			try
			{
				ldapConnection.Bind(networkCredential);
				flag = true;
			}
			catch (LdapException ex2)
			{
				if (ex2.ErrorCode != 49)
				{
					throw;
				}
				flag = false;
			}
			finally
			{
				ldapConnection.Dispose();
			}
			return flag;
		}

		// Token: 0x06004AF0 RID: 19184 RVA: 0x000FC070 File Offset: 0x000FA270
		private DirectoryEntry FindUserEntryAndSAMAccountName(DirectoryEntry containerEntry, string filter, out string sAMAccountName)
		{
			return this.FindUserEntry(containerEntry, filter, global::System.DirectoryServices.SearchScope.Subtree, true, out sAMAccountName);
		}

		// Token: 0x06004AF1 RID: 19185 RVA: 0x000FC080 File Offset: 0x000FA280
		private DirectoryEntry FindUserEntry(DirectoryEntry containerEntry, string filter)
		{
			string text;
			return this.FindUserEntry(containerEntry, filter, global::System.DirectoryServices.SearchScope.Subtree, false, out text);
		}

		// Token: 0x06004AF2 RID: 19186 RVA: 0x000FC09C File Offset: 0x000FA29C
		private DirectoryEntry FindUserEntry(DirectoryEntry containerEntry, string filter, global::System.DirectoryServices.SearchScope searchScope, bool retrieveSAMAccountName, out string sAMAccountName)
		{
			DirectorySearcher directorySearcher = new DirectorySearcher(containerEntry);
			directorySearcher.SearchScope = searchScope;
			directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user)" + filter + ")";
			if (this.directoryInfo.ClientSearchTimeout != -1)
			{
				directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (this.directoryInfo.ServerSearchTimeout != -1)
			{
				directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (retrieveSAMAccountName)
			{
				directorySearcher.PropertiesToLoad.Add("sAMAccountName");
			}
			SearchResult searchResult = directorySearcher.FindOne();
			sAMAccountName = null;
			if (searchResult != null)
			{
				if (retrieveSAMAccountName)
				{
					sAMAccountName = (string)PropertyManager.GetSearchResultPropertyValue(searchResult, "sAMAccountName");
				}
				return searchResult.GetDirectoryEntry();
			}
			return null;
		}

		// Token: 0x06004AF3 RID: 19187 RVA: 0x000FC16D File Offset: 0x000FA36D
		private MembershipUser FindUserAndSAMAccountName(DirectoryEntry containerEntry, string filter, out DirectoryEntry userEntry, out bool resetBadPasswordAnswerAttributes, out string sAMAccountName)
		{
			return this.FindUser(containerEntry, filter, global::System.DirectoryServices.SearchScope.Subtree, true, out userEntry, out resetBadPasswordAnswerAttributes, out sAMAccountName);
		}

		// Token: 0x06004AF4 RID: 19188 RVA: 0x000FC180 File Offset: 0x000FA380
		private MembershipUser FindUser(DirectoryEntry containerEntry, string filter, out DirectoryEntry userEntry, out bool resetBadPasswordAnswerAttributes)
		{
			string text;
			return this.FindUser(containerEntry, filter, global::System.DirectoryServices.SearchScope.Subtree, false, out userEntry, out resetBadPasswordAnswerAttributes, out text);
		}

		// Token: 0x06004AF5 RID: 19189 RVA: 0x000FC19C File Offset: 0x000FA39C
		private MembershipUser FindUser(DirectoryEntry containerEntry, string filter, global::System.DirectoryServices.SearchScope searchScope, bool retrieveSAMAccountName, out DirectoryEntry userEntry, out bool resetBadPasswordAnswerAttributes, out string sAMAccountName)
		{
			MembershipUser membershipUser = null;
			DirectorySearcher directorySearcher = new DirectorySearcher(containerEntry);
			directorySearcher.SearchScope = searchScope;
			directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user)" + filter + ")";
			if (this.directoryInfo.ClientSearchTimeout != -1)
			{
				directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (this.directoryInfo.ServerSearchTimeout != -1)
			{
				directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			directorySearcher.PropertiesToLoad.Add(this.attributeMapUsername);
			directorySearcher.PropertiesToLoad.Add("objectSid");
			directorySearcher.PropertiesToLoad.Add(this.attributeMapEmail);
			directorySearcher.PropertiesToLoad.Add("comment");
			directorySearcher.PropertiesToLoad.Add("whenCreated");
			directorySearcher.PropertiesToLoad.Add("pwdLastSet");
			directorySearcher.PropertiesToLoad.Add("msDS-User-Account-Control-Computed");
			directorySearcher.PropertiesToLoad.Add("lockoutTime");
			if (retrieveSAMAccountName)
			{
				directorySearcher.PropertiesToLoad.Add("sAMAccountName");
			}
			if (this.attributeMapPasswordQuestion != null)
			{
				directorySearcher.PropertiesToLoad.Add(this.attributeMapPasswordQuestion);
			}
			if (this.directoryInfo.DirectoryType == DirectoryType.AD)
			{
				directorySearcher.PropertiesToLoad.Add("userAccountControl");
			}
			else
			{
				directorySearcher.PropertiesToLoad.Add("msDS-UserAccountDisabled");
			}
			if (this.EnablePasswordReset)
			{
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerCount);
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerTime);
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerLockoutTime);
			}
			SearchResult searchResult = directorySearcher.FindOne();
			resetBadPasswordAnswerAttributes = false;
			sAMAccountName = null;
			if (searchResult != null)
			{
				membershipUser = this.GetMembershipUserFromSearchResult(searchResult);
				userEntry = searchResult.GetDirectoryEntry();
				if (retrieveSAMAccountName)
				{
					sAMAccountName = (string)PropertyManager.GetSearchResultPropertyValue(searchResult, "sAMAccountName");
				}
				if (this.EnablePasswordReset && searchResult.Properties.Contains(this.attributeMapFailedPasswordAnswerCount))
				{
					resetBadPasswordAnswerAttributes = (int)PropertyManager.GetSearchResultPropertyValue(searchResult, this.attributeMapFailedPasswordAnswerCount) > 0;
				}
			}
			else
			{
				userEntry = null;
			}
			return membershipUser;
		}

		// Token: 0x06004AF6 RID: 19190 RVA: 0x000FC3C8 File Offset: 0x000FA5C8
		private MembershipUserCollection FindUsers(DirectoryEntry containerEntry, string filter, string sortKey, int pageIndex, int pageSize, out int totalRecords)
		{
			MembershipUserCollection membershipUserCollection = new MembershipUserCollection();
			int num = (pageIndex + 1) * pageSize;
			int num2 = num - pageSize + 1;
			DirectorySearcher directorySearcher = new DirectorySearcher(containerEntry);
			directorySearcher.SearchScope = global::System.DirectoryServices.SearchScope.Subtree;
			directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user)" + filter + ")";
			if (this.directoryInfo.ClientSearchTimeout != -1)
			{
				directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (this.directoryInfo.ServerSearchTimeout != -1)
			{
				directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			directorySearcher.PropertiesToLoad.Add(this.attributeMapUsername);
			directorySearcher.PropertiesToLoad.Add("objectSid");
			directorySearcher.PropertiesToLoad.Add(this.attributeMapEmail);
			directorySearcher.PropertiesToLoad.Add("comment");
			directorySearcher.PropertiesToLoad.Add("whenCreated");
			directorySearcher.PropertiesToLoad.Add("pwdLastSet");
			directorySearcher.PropertiesToLoad.Add("msDS-User-Account-Control-Computed");
			directorySearcher.PropertiesToLoad.Add("lockoutTime");
			if (this.attributeMapPasswordQuestion != null)
			{
				directorySearcher.PropertiesToLoad.Add(this.attributeMapPasswordQuestion);
			}
			if (this.directoryInfo.DirectoryType == DirectoryType.AD)
			{
				directorySearcher.PropertiesToLoad.Add("userAccountControl");
			}
			else
			{
				directorySearcher.PropertiesToLoad.Add("msDS-UserAccountDisabled");
			}
			if (this.EnablePasswordReset)
			{
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerCount);
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerTime);
				directorySearcher.PropertiesToLoad.Add(this.attributeMapFailedPasswordAnswerLockoutTime);
			}
			directorySearcher.PageSize = 512;
			directorySearcher.Sort = new SortOption(sortKey, SortDirection.Ascending);
			SearchResultCollection searchResultCollection = directorySearcher.FindAll();
			try
			{
				int num3 = 0;
				totalRecords = 0;
				foreach (object obj in searchResultCollection)
				{
					SearchResult searchResult = (SearchResult)obj;
					num3++;
					if (num3 >= num2 && num3 <= num)
					{
						membershipUserCollection.Add(this.GetMembershipUserFromSearchResult(searchResult));
					}
				}
				totalRecords = num3;
			}
			finally
			{
				searchResultCollection.Dispose();
			}
			return membershipUserCollection;
		}

		// Token: 0x06004AF7 RID: 19191 RVA: 0x000FC62C File Offset: 0x000FA82C
		private void CheckPasswordAnswer(ref string passwordAnswer, bool checkForNull, int maxSize, string paramName)
		{
			if (passwordAnswer == null)
			{
				if (checkForNull)
				{
					throw new ArgumentNullException(paramName);
				}
				return;
			}
			else
			{
				passwordAnswer = passwordAnswer.Trim();
				if (passwordAnswer.Length < 1)
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[] { paramName }), paramName);
				}
				if (maxSize > 0 && passwordAnswer.Length > maxSize)
				{
					throw new ArgumentException(SR.GetString("ADMembership_Parameter_too_long", new object[] { paramName }), paramName);
				}
				return;
			}
		}

		// Token: 0x06004AF8 RID: 19192 RVA: 0x000FC6A4 File Offset: 0x000FA8A4
		private bool ValidatePassword(string password, int maxSize)
		{
			return password != null && password.Trim().Length >= 1 && (maxSize <= 0 || password.Length <= maxSize);
		}

		// Token: 0x06004AF9 RID: 19193 RVA: 0x000FC6CC File Offset: 0x000FA8CC
		private void CheckPassword(string password, int maxSize, string paramName)
		{
			if (password == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (password.Trim().Length < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[] { paramName }), paramName);
			}
			if (maxSize > 0 && password.Length > maxSize)
			{
				throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
				{
					paramName,
					maxSize.ToString(CultureInfo.InvariantCulture)
				}), paramName);
			}
		}

		// Token: 0x06004AFA RID: 19194 RVA: 0x000FC743 File Offset: 0x000FA943
		private void CheckUserName(ref string username, int maxSize, string paramName)
		{
			SecUtility.CheckParameter(ref username, true, true, true, maxSize, paramName);
			if (this.usernameIsUPN && username.IndexOf('\\') != -1)
			{
				throw new ArgumentException(SR.GetString("ADMembership_UPN_contains_backslash", new object[] { paramName }), paramName);
			}
		}

		// Token: 0x06004AFB RID: 19195 RVA: 0x000FC780 File Offset: 0x000FA980
		private int GetDomainControllerLevel(string serverName)
		{
			int num = 0;
			DirectoryEntry directoryEntry = new DirectoryEntry("LDAP://" + serverName + "/RootDSE", this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
			string text = (string)directoryEntry.Properties["domainControllerFunctionality"].Value;
			if (text != null)
			{
				num = int.Parse(text, NumberFormatInfo.InvariantInfo);
			}
			return num;
		}

		// Token: 0x06004AFC RID: 19196 RVA: 0x000FC7F4 File Offset: 0x000FA9F4
		private void UpdateBadPasswordAnswerAttributes(DirectoryEntry userEntry)
		{
			bool flag = false;
			DateTime utcNow = DateTime.UtcNow;
			if (userEntry.Properties.Contains(this.attributeMapFailedPasswordAnswerTime))
			{
				DateTime dateTimeFromLargeInteger = this.GetDateTimeFromLargeInteger((NativeComInterfaces.IAdsLargeInteger)PropertyManager.GetPropertyValue(userEntry, this.attributeMapFailedPasswordAnswerTime));
				TimeSpan timeSpan = utcNow.Subtract(dateTimeFromLargeInteger);
				flag = timeSpan <= new TimeSpan(0, this.PasswordAttemptWindow, 0);
			}
			int num = 0;
			if (userEntry.Properties.Contains(this.attributeMapFailedPasswordAnswerCount))
			{
				num = (int)PropertyManager.GetPropertyValue(userEntry, this.attributeMapFailedPasswordAnswerCount);
			}
			int num2;
			if (flag && num > 0)
			{
				num2 = num + 1;
			}
			else
			{
				num2 = 1;
			}
			userEntry.Properties[this.attributeMapFailedPasswordAnswerCount].Value = num2;
			userEntry.Properties[this.attributeMapFailedPasswordAnswerTime].Value = this.GetLargeIntegerFromDateTime(utcNow);
			if (num2 >= this.maxInvalidPasswordAttempts)
			{
				userEntry.Properties[this.attributeMapFailedPasswordAnswerLockoutTime].Value = this.GetLargeIntegerFromDateTime(utcNow);
			}
			userEntry.CommitChanges();
		}

		// Token: 0x06004AFD RID: 19197 RVA: 0x000FC8F4 File Offset: 0x000FAAF4
		private void ResetBadPasswordAnswerAttributes(DirectoryEntry userEntry)
		{
			userEntry.Properties[this.attributeMapFailedPasswordAnswerCount].Value = 0;
			userEntry.Properties[this.attributeMapFailedPasswordAnswerTime].Value = 0;
			userEntry.Properties[this.attributeMapFailedPasswordAnswerLockoutTime].Value = 0;
			userEntry.CommitChanges();
		}

		// Token: 0x06004AFE RID: 19198 RVA: 0x000FC95C File Offset: 0x000FAB5C
		private MembershipUser GetMembershipUserFromSearchResult(SearchResult res)
		{
			string text = (string)PropertyManager.GetSearchResultPropertyValue(res, this.attributeMapUsername);
			byte[] array = (byte[])PropertyManager.GetSearchResultPropertyValue(res, "objectSid");
			object obj = new SecurityIdentifier(array, 0);
			string text2 = (res.Properties.Contains(this.attributeMapEmail) ? ((string)res.Properties[this.attributeMapEmail][0]) : null);
			string text3 = null;
			if (this.attributeMapPasswordQuestion != null && res.Properties.Contains(this.attributeMapPasswordQuestion))
			{
				text3 = (string)PropertyManager.GetSearchResultPropertyValue(res, this.attributeMapPasswordQuestion);
			}
			string text4 = (res.Properties.Contains("comment") ? ((string)res.Properties["comment"][0]) : null);
			bool flag = false;
			bool flag2;
			if (this.directoryInfo.DirectoryType == DirectoryType.AD)
			{
				int num = (int)PropertyManager.GetSearchResultPropertyValue(res, "userAccountControl");
				flag2 = (num & 2) == 0;
				if (res.Properties.Contains("msDS-User-Account-Control-Computed"))
				{
					int num2 = (int)PropertyManager.GetSearchResultPropertyValue(res, "msDS-User-Account-Control-Computed");
					if ((num2 & 16) != 0)
					{
						flag = true;
					}
				}
				else if (res.Properties.Contains("lockoutTime"))
				{
					DateTime dateTime = DateTime.FromFileTimeUtc((long)PropertyManager.GetSearchResultPropertyValue(res, "lockoutTime"));
					TimeSpan timeSpan = DateTime.UtcNow.Subtract(dateTime);
					flag = timeSpan <= this.directoryInfo.ADLockoutDuration;
				}
			}
			else
			{
				flag2 = true;
				if (res.Properties.Contains("msDS-UserAccountDisabled"))
				{
					flag2 = !(bool)PropertyManager.GetSearchResultPropertyValue(res, "msDS-UserAccountDisabled");
				}
				int num3 = (int)PropertyManager.GetSearchResultPropertyValue(res, "msDS-User-Account-Control-Computed");
				if ((num3 & 16) != 0)
				{
					flag = true;
				}
			}
			DateTime dateTime2 = this.DefaultLastLockoutDate;
			if (flag)
			{
				dateTime2 = DateTime.FromFileTime((long)PropertyManager.GetSearchResultPropertyValue(res, "lockoutTime"));
			}
			if (this.EnablePasswordReset && res.Properties.Contains(this.attributeMapFailedPasswordAnswerLockoutTime))
			{
				DateTime dateTime3 = DateTime.FromFileTimeUtc((long)PropertyManager.GetSearchResultPropertyValue(res, this.attributeMapFailedPasswordAnswerLockoutTime));
				TimeSpan timeSpan2 = DateTime.UtcNow.Subtract(dateTime3);
				bool flag3 = timeSpan2 <= new TimeSpan(0, this.PasswordAnswerAttemptLockoutDuration, 0);
				if (flag3)
				{
					if (flag)
					{
						if (DateTime.Compare(dateTime3, DateTime.FromFileTimeUtc((long)PropertyManager.GetSearchResultPropertyValue(res, "lockoutTime"))) > 0)
						{
							dateTime2 = DateTime.FromFileTime((long)PropertyManager.GetSearchResultPropertyValue(res, this.attributeMapFailedPasswordAnswerLockoutTime));
						}
					}
					else
					{
						flag = true;
						dateTime2 = DateTime.FromFileTime((long)PropertyManager.GetSearchResultPropertyValue(res, this.attributeMapFailedPasswordAnswerLockoutTime));
					}
				}
			}
			DateTime dateTime4 = ((DateTime)PropertyManager.GetSearchResultPropertyValue(res, "whenCreated")).ToLocalTime();
			DateTime minValue = DateTime.MinValue;
			DateTime minValue2 = DateTime.MinValue;
			DateTime dateTime5 = DateTime.FromFileTime((long)PropertyManager.GetSearchResultPropertyValue(res, "pwdLastSet"));
			return new ActiveDirectoryMembershipUser(this.Name, text, array, obj, text2, text3, text4, flag2, flag, dateTime4, minValue, minValue2, dateTime5, dateTime2, true);
		}

		// Token: 0x06004AFF RID: 19199 RVA: 0x000FCC70 File Offset: 0x000FAE70
		private string GetEscapedRdn(string rdn)
		{
			NativeComInterfaces.IAdsPathname adsPathname = (NativeComInterfaces.IAdsPathname)new NativeComInterfaces.Pathname();
			return adsPathname.GetEscapedElement(0, rdn);
		}

		// Token: 0x06004B00 RID: 19200 RVA: 0x000FCC90 File Offset: 0x000FAE90
		internal string GetEscapedFilterValue(string filterValue)
		{
			return this.GetEscapedFilterValue(filterValue, true);
		}

		// Token: 0x06004B01 RID: 19201 RVA: 0x000FCC9C File Offset: 0x000FAE9C
		internal string GetEscapedFilterValue(string filterValue, bool escapeWildChar)
		{
			char[] array = new char[] { '(', ')', '*', '\\' };
			char[] array2 = new char[] { '(', ')', '\\' };
			int num = (escapeWildChar ? filterValue.IndexOfAny(array) : filterValue.IndexOfAny(array2));
			if (num != -1)
			{
				StringBuilder stringBuilder = new StringBuilder(2 * filterValue.Length);
				stringBuilder.Append(filterValue.Substring(0, num));
				for (int i = num; i < filterValue.Length; i++)
				{
					char c = filterValue[i];
					switch (c)
					{
					case '(':
						stringBuilder.Append("\\28");
						break;
					case ')':
						stringBuilder.Append("\\29");
						break;
					case '*':
						if (escapeWildChar)
						{
							stringBuilder.Append("\\2A");
						}
						else
						{
							stringBuilder.Append("*");
						}
						break;
					default:
						if (c != '\\')
						{
							stringBuilder.Append(filterValue[i]);
						}
						else if (escapeWildChar || filterValue.Length - i < 3 || filterValue[i + 1] != '2' || (filterValue[i + 2] != 'A' && filterValue[i + 2] != 'a'))
						{
							stringBuilder.Append("\\5C");
						}
						else
						{
							stringBuilder.Append("\\");
						}
						break;
					}
				}
				return stringBuilder.ToString();
			}
			return filterValue;
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x000FCDFC File Offset: 0x000FAFFC
		private string GenerateAccountName()
		{
			char[] array = new char[]
			{
				'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
				'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
				'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
				'U', 'V'
			};
			char[] array2 = new char[20];
			byte[] array3 = new byte[12];
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			rngcryptoServiceProvider.GetBytes(array3);
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 0U;
			for (int i = 0; i < 4; i++)
			{
				num |= (uint)((uint)array3[i] << 8 * i);
			}
			for (int j = 0; j < 4; j++)
			{
				num2 |= (uint)((uint)array3[4 + j] << 8 * j);
			}
			for (int k = 0; k < 4; k++)
			{
				num3 |= (uint)((uint)array3[8 + k] << 8 * k);
			}
			array2[0] = '$';
			for (int l = 1; l <= 6; l++)
			{
				array2[l] = array[(int)(num & 31U)];
				num >>= 5;
			}
			array2[7] = '-';
			for (int m = 8; m <= 13; m++)
			{
				array2[m] = array[(int)(num2 & 31U)];
				num2 >>= 5;
			}
			for (int n = 13; n <= 19; n++)
			{
				array2[n] = array[(int)(num3 & 31U)];
				num3 >>= 5;
			}
			return new string(array2);
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x000FCF20 File Offset: 0x000FB120
		private void SetPasswordPortIfApplicable(DirectoryEntry userEntry)
		{
			if (this.directoryInfo.DirectoryType == DirectoryType.ADAM)
			{
				try
				{
					if (this.directoryInfo.ConnectionProtection == ActiveDirectoryConnectionProtection.Ssl && this.directoryInfo.PortSpecified)
					{
						userEntry.Options.PasswordPort = this.directoryInfo.Port;
						userEntry.Options.PasswordEncoding = PasswordEncodingMethod.PasswordEncodingSsl;
					}
					else if (this.directoryInfo.ConnectionProtection == ActiveDirectoryConnectionProtection.SignAndSeal || this.directoryInfo.ConnectionProtection == ActiveDirectoryConnectionProtection.None)
					{
						userEntry.Options.PasswordPort = this.directoryInfo.Port;
						userEntry.Options.PasswordEncoding = PasswordEncodingMethod.PasswordEncodingClear;
					}
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode != -2147463160)
					{
						throw;
					}
					if (this.directoryInfo.Port != 636 || this.directoryInfo.ConnectionProtection != ActiveDirectoryConnectionProtection.Ssl)
					{
						throw new ProviderException(SR.GetString("ADMembership_unable_to_set_password_port"));
					}
				}
			}
		}

		// Token: 0x06004B04 RID: 19204 RVA: 0x000FD010 File Offset: 0x000FB210
		private bool IsUpnUnique(string username)
		{
			DirectoryEntry directoryEntry = new DirectoryEntry("GC://" + this.directoryInfo.ForestName, this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
			DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry);
			directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user)(userPrincipalName=" + this.GetEscapedFilterValue(username) + "))";
			directorySearcher.SearchScope = global::System.DirectoryServices.SearchScope.Subtree;
			if (this.directoryInfo.ClientSearchTimeout != -1)
			{
				directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (this.directoryInfo.ServerSearchTimeout != -1)
			{
				directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			bool flag;
			try
			{
				flag = directorySearcher.FindOne() == null;
			}
			finally
			{
				directoryEntry.Dispose();
			}
			return flag;
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x000FD108 File Offset: 0x000FB308
		private bool IsEmailUnique(DirectoryEntry containerEntry, string username, string email, bool existing)
		{
			bool flag = false;
			if (containerEntry == null)
			{
				containerEntry = new DirectoryEntry(this.directoryInfo.GetADsPath(this.directoryInfo.ContainerDN), this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
				flag = true;
			}
			DirectorySearcher directorySearcher = new DirectorySearcher(containerEntry);
			if (existing)
			{
				directorySearcher.Filter = string.Concat(new string[]
				{
					"(&(objectCategory=person)(objectClass=user)(",
					this.attributeMapUsername,
					"=*)(",
					this.attributeMapEmail,
					"=",
					this.GetEscapedFilterValue(email),
					")(!(",
					this.GetEscapedRdn("cn=" + this.GetEscapedFilterValue(username)),
					")))"
				});
			}
			else
			{
				directorySearcher.Filter = string.Concat(new string[]
				{
					"(&(objectCategory=person)(objectClass=user)(",
					this.attributeMapUsername,
					"=*)(",
					this.attributeMapEmail,
					"=",
					this.GetEscapedFilterValue(email),
					"))"
				});
			}
			directorySearcher.SearchScope = global::System.DirectoryServices.SearchScope.Subtree;
			if (this.directoryInfo.ClientSearchTimeout != -1)
			{
				directorySearcher.ClientTimeout = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ClientSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			if (this.directoryInfo.ServerSearchTimeout != -1)
			{
				directorySearcher.ServerPageTimeLimit = DateTimeUtil.GetTimeoutFromTimeUnit(this.directoryInfo.ServerSearchTimeout, this.directoryInfo.TimeoutUnit);
			}
			bool flag2;
			try
			{
				flag2 = directorySearcher.FindOne() == null;
			}
			finally
			{
				if (flag)
				{
					containerEntry.Dispose();
					containerEntry = null;
				}
			}
			return flag2;
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x000FD2B4 File Offset: 0x000FB4B4
		private string GetConnectionString(string connectionStringName, bool appLevel)
		{
			if (string.IsNullOrEmpty(connectionStringName))
			{
				return null;
			}
			RuntimeConfig runtimeConfig = (appLevel ? RuntimeConfig.GetAppConfig() : RuntimeConfig.GetConfig());
			ConnectionStringSettings connectionStringSettings = runtimeConfig.ConnectionStrings.ConnectionStrings[connectionStringName];
			if (connectionStringSettings == null)
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[] { connectionStringName }));
			}
			return connectionStringSettings.ConnectionString;
		}

		// Token: 0x06004B07 RID: 19207 RVA: 0x000FD310 File Offset: 0x000FB510
		private string GetAttributeMapping(NameValueCollection config, string valueName, out int maxLength)
		{
			string text = config[valueName];
			maxLength = -1;
			if (text == null)
			{
				return null;
			}
			text = text.Trim();
			if (text.Length == 0)
			{
				throw new ProviderException(SR.GetString("ADMembership_Schema_mappings_must_not_be_empty", new object[] { valueName }));
			}
			return this.GetValidatedSchemaMapping(valueName, text, out maxLength);
		}

		// Token: 0x06004B08 RID: 19208 RVA: 0x000FD360 File Offset: 0x000FB560
		private string GetValidatedSchemaMapping(string valueName, string attributeName, out int maxLength)
		{
			if (string.Compare(valueName, "attributeMapUsername", StringComparison.Ordinal) == 0)
			{
				if (this.directoryInfo.DirectoryType == DirectoryType.AD)
				{
					if (!StringUtil.EqualsIgnoreCase(attributeName, "sAMAccountName") && !StringUtil.EqualsIgnoreCase(attributeName, "userPrincipalName"))
					{
						throw new ProviderException(SR.GetString("ADMembership_Username_mapping_invalid"));
					}
				}
				else if (!StringUtil.EqualsIgnoreCase(attributeName, "userPrincipalName"))
				{
					throw new ProviderException(SR.GetString("ADMembership_Username_mapping_invalid_ADAM"));
				}
			}
			else
			{
				if (this.attributesInUse.Contains(attributeName))
				{
					throw new ProviderException(SR.GetString("ADMembership_mapping_not_unique", new object[] { valueName, attributeName }));
				}
				if (!this.userObjectAttributes.Contains(attributeName))
				{
					throw new ProviderException(SR.GetString("ADMembership_MappedAttribute_does_not_exist_on_user", new object[] { attributeName, valueName }));
				}
			}
			try
			{
				DirectoryEntry directoryEntry = new DirectoryEntry(this.directoryInfo.GetADsPath("schema") + "/" + attributeName, this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
				string text = (string)directoryEntry.InvokeGet("Syntax");
				if (!StringUtil.EqualsIgnoreCase(text, (string)this.syntaxes[valueName]))
				{
					throw new ProviderException(SR.GetString("ADMembership_Wrong_syntax", new object[]
					{
						valueName,
						(string)this.syntaxes[valueName]
					}));
				}
				maxLength = -1;
				if (StringUtil.EqualsIgnoreCase(text, "DirectoryString"))
				{
					try
					{
						maxLength = (int)directoryEntry.InvokeGet("MaxRange");
					}
					catch (TargetInvocationException ex)
					{
						if (!(ex.InnerException is COMException) || ((COMException)ex.InnerException).ErrorCode != -2147463155)
						{
							throw;
						}
					}
				}
				if (string.Compare(valueName, "attributeMapUsername", StringComparison.Ordinal) != 0)
				{
					bool flag = (bool)directoryEntry.InvokeGet("MultiValued");
					if (flag)
					{
						throw new ProviderException(SR.GetString("ADMembership_attribute_not_single_valued", new object[] { valueName }));
					}
				}
			}
			catch (COMException ex2)
			{
				if (ex2.ErrorCode == -2147463168)
				{
					throw new ProviderException(SR.GetString("ADMembership_MappedAttribute_does_not_exist", new object[] { attributeName, valueName }), ex2);
				}
				throw;
			}
			return attributeName;
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x000FD5BC File Offset: 0x000FB7BC
		private int GetRangeUpperForSchemaAttribute(string attributeName)
		{
			int num = -1;
			DirectoryEntry directoryEntry = new DirectoryEntry(this.directoryInfo.GetADsPath("schema") + "/" + attributeName, this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
			try
			{
				num = (int)directoryEntry.InvokeGet("MaxRange");
			}
			catch (TargetInvocationException ex)
			{
				if (!(ex.InnerException is COMException) || ((COMException)ex.InnerException).ErrorCode != -2147463155)
				{
					throw;
				}
			}
			return num;
		}

		// Token: 0x06004B0A RID: 19210 RVA: 0x000FD65C File Offset: 0x000FB85C
		private Hashtable GetUserObjectAttributes()
		{
			DirectoryEntry directoryEntry = new DirectoryEntry(this.directoryInfo.GetADsPath("schema") + "/user", this.directoryInfo.GetUsername(), this.directoryInfo.GetPassword(), this.directoryInfo.AuthenticationTypes);
			object obj = null;
			bool flag = false;
			Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
			try
			{
				obj = directoryEntry.InvokeGet("MandatoryProperties");
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode != -2147463155)
				{
					throw;
				}
				flag = true;
			}
			if (!flag)
			{
				if (obj is ICollection)
				{
					using (IEnumerator enumerator = ((ICollection)obj).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj2 = enumerator.Current;
							string text = (string)obj2;
							if (!hashtable.Contains(text))
							{
								hashtable.Add(text, null);
							}
						}
						goto IL_00E2;
					}
				}
				if (!hashtable.Contains(obj))
				{
					hashtable.Add(obj, null);
				}
			}
			IL_00E2:
			flag = false;
			try
			{
				obj = directoryEntry.InvokeGet("OptionalProperties");
			}
			catch (COMException ex2)
			{
				if (ex2.ErrorCode != -2147463155)
				{
					throw;
				}
				flag = true;
			}
			if (!flag)
			{
				if (obj is ICollection)
				{
					using (IEnumerator enumerator2 = ((ICollection)obj).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj3 = enumerator2.Current;
							string text2 = (string)obj3;
							if (!hashtable.Contains(text2))
							{
								hashtable.Add(text2, null);
							}
						}
						return hashtable;
					}
				}
				if (!hashtable.Contains(obj))
				{
					hashtable.Add(obj, null);
				}
			}
			return hashtable;
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x000FD814 File Offset: 0x000FBA14
		private DateTime GetDateTimeFromLargeInteger(NativeComInterfaces.IAdsLargeInteger largeIntValue)
		{
			long num = largeIntValue.HighPart * 4294967296L + (long)((ulong)((uint)largeIntValue.LowPart));
			return DateTime.FromFileTimeUtc(num);
		}

		// Token: 0x06004B0C RID: 19212 RVA: 0x000FD844 File Offset: 0x000FBA44
		private NativeComInterfaces.IAdsLargeInteger GetLargeIntegerFromDateTime(DateTime dateTimeValue)
		{
			long num = dateTimeValue.ToFileTimeUtc();
			NativeComInterfaces.IAdsLargeInteger adsLargeInteger = (NativeComInterfaces.IAdsLargeInteger)new NativeComInterfaces.LargeInteger();
			adsLargeInteger.HighPart = (long)((int)(num >> 32));
			adsLargeInteger.LowPart = (long)((int)(num & (long)((ulong)(-1))));
			return adsLargeInteger;
		}

		// Token: 0x06004B0D RID: 19213 RVA: 0x000FD880 File Offset: 0x000FBA80
		private string Encrypt(string clearTextString)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(clearTextString);
			byte[] array = new byte[16];
			new RNGCryptoServiceProvider().GetBytes(array);
			byte[] array2 = new byte[array.Length + bytes.Length];
			Buffer.BlockCopy(array, 0, array2, 0, array.Length);
			Buffer.BlockCopy(bytes, 0, array2, array.Length, bytes.Length);
			return Convert.ToBase64String(this.EncryptPassword(array2, this._LegacyPasswordCompatibilityMode));
		}

		// Token: 0x06004B0E RID: 19214 RVA: 0x000FD8E8 File Offset: 0x000FBAE8
		private string Decrypt(string encryptedString)
		{
			byte[] array = Convert.FromBase64String(encryptedString);
			byte[] array2 = this.DecryptPassword(array);
			return Encoding.Unicode.GetString(array2, 16, array2.Length - 16);
		}

		// Token: 0x0400282E RID: 10286
		private bool initialized;

		// Token: 0x0400282F RID: 10287
		private string adConnectionString;

		// Token: 0x04002830 RID: 10288
		private bool enablePasswordRetrieval;

		// Token: 0x04002831 RID: 10289
		private bool enablePasswordReset;

		// Token: 0x04002832 RID: 10290
		private bool enableSearchMethods;

		// Token: 0x04002833 RID: 10291
		private bool requiresQuestionAndAnswer;

		// Token: 0x04002834 RID: 10292
		private string appName;

		// Token: 0x04002835 RID: 10293
		private bool requiresUniqueEmail;

		// Token: 0x04002836 RID: 10294
		private int maxInvalidPasswordAttempts;

		// Token: 0x04002837 RID: 10295
		private int passwordAttemptWindow;

		// Token: 0x04002838 RID: 10296
		private int passwordAnswerAttemptLockoutDuration;

		// Token: 0x04002839 RID: 10297
		private int minRequiredPasswordLength;

		// Token: 0x0400283A RID: 10298
		private int minRequiredNonalphanumericCharacters;

		// Token: 0x0400283B RID: 10299
		private string passwordStrengthRegularExpression;

		// Token: 0x0400283C RID: 10300
		private MembershipPasswordCompatibilityMode _LegacyPasswordCompatibilityMode;

		// Token: 0x0400283D RID: 10301
		private int? passwordStrengthRegexTimeout;

		// Token: 0x0400283E RID: 10302
		private DirectoryInformation directoryInfo;

		// Token: 0x0400283F RID: 10303
		private string attributeMapUsername = "userPrincipalName";

		// Token: 0x04002840 RID: 10304
		private string attributeMapEmail = "mail";

		// Token: 0x04002841 RID: 10305
		private string attributeMapPasswordQuestion;

		// Token: 0x04002842 RID: 10306
		private string attributeMapPasswordAnswer;

		// Token: 0x04002843 RID: 10307
		private string attributeMapFailedPasswordAnswerCount;

		// Token: 0x04002844 RID: 10308
		private string attributeMapFailedPasswordAnswerTime;

		// Token: 0x04002845 RID: 10309
		private string attributeMapFailedPasswordAnswerLockoutTime;

		// Token: 0x04002846 RID: 10310
		private int maxUsernameLength = 256;

		// Token: 0x04002847 RID: 10311
		private int maxUsernameLengthForCreation = 64;

		// Token: 0x04002848 RID: 10312
		private int maxPasswordLength = 128;

		// Token: 0x04002849 RID: 10313
		private int maxCommentLength = 1024;

		// Token: 0x0400284A RID: 10314
		private int maxEmailLength = 256;

		// Token: 0x0400284B RID: 10315
		private int maxPasswordQuestionLength = 256;

		// Token: 0x0400284C RID: 10316
		private int maxPasswordAnswerLength = 128;

		// Token: 0x0400284D RID: 10317
		private const int UF_ACCOUNT_DISABLED = 2;

		// Token: 0x0400284E RID: 10318
		private const int UF_LOCKOUT = 16;

		// Token: 0x0400284F RID: 10319
		private readonly DateTime DefaultLastLockoutDate = new DateTime(1754, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04002850 RID: 10320
		private const int AD_SALT_SIZE_IN_BYTES = 16;

		// Token: 0x04002851 RID: 10321
		private Hashtable syntaxes = new Hashtable();

		// Token: 0x04002852 RID: 10322
		private Hashtable attributesInUse = new Hashtable(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002853 RID: 10323
		private Hashtable userObjectAttributes;

		// Token: 0x04002854 RID: 10324
		private AuthType authTypeForValidation;

		// Token: 0x04002855 RID: 10325
		private LdapConnection connection;

		// Token: 0x04002856 RID: 10326
		private bool usernameIsSAMAccountName;

		// Token: 0x04002857 RID: 10327
		private bool usernameIsUPN = true;

		// Token: 0x04002858 RID: 10328
		private const int PASSWORD_SIZE = 14;
	}
}
