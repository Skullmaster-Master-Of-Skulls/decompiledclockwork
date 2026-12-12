using System;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Web.DataAccess;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Manages storage of membership information for an ASP.NET application in a SQL Server database.</summary>
	// Token: 0x020005F6 RID: 1526
	public class SqlMembershipProvider : MembershipProvider
	{
		/// <summary>Gets a value indicating whether the SQL Server membership provider is configured to allow users to retrieve their passwords.</summary>
		/// <returns>
		///     <see langword="true" /> if the membership provider supports password retrieval; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170016AE RID: 5806
		// (get) Token: 0x06004D0B RID: 19723 RVA: 0x00108113 File Offset: 0x00106313
		public override bool EnablePasswordRetrieval
		{
			get
			{
				return this._EnablePasswordRetrieval;
			}
		}

		/// <summary>Gets a value indicating whether the SQL Server membership provider is configured to allow users to reset their passwords.</summary>
		/// <returns>
		///     <see langword="true" /> if the membership provider supports password reset; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170016AF RID: 5807
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x0010811B File Offset: 0x0010631B
		public override bool EnablePasswordReset
		{
			get
			{
				return this._EnablePasswordReset;
			}
		}

		/// <summary>Gets a value indicating whether the SQL Server membership provider is configured to require the user to answer a password question for password reset and retrieval.</summary>
		/// <returns>
		///     <see langword="true" /> if a password answer is required for password reset and retrieval; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170016B0 RID: 5808
		// (get) Token: 0x06004D0D RID: 19725 RVA: 0x00108123 File Offset: 0x00106323
		public override bool RequiresQuestionAndAnswer
		{
			get
			{
				return this._RequiresQuestionAndAnswer;
			}
		}

		/// <summary>Gets a value indicating whether the SQL Server membership provider is configured to require a unique e-mail address for each user name.</summary>
		/// <returns>
		///     <see langword="true" /> if the membership provider requires a unique e-mail address; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170016B1 RID: 5809
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x0010812B File Offset: 0x0010632B
		public override bool RequiresUniqueEmail
		{
			get
			{
				return this._RequiresUniqueEmail;
			}
		}

		/// <summary>Gets a value indicating the format for storing passwords in the SQL Server membership database.</summary>
		/// <returns>One of the <see cref="T:System.Web.Security.MembershipPasswordFormat" /> values, indicating the format for storing passwords in the SQL Server database.</returns>
		// Token: 0x170016B2 RID: 5810
		// (get) Token: 0x06004D0F RID: 19727 RVA: 0x00108133 File Offset: 0x00106333
		public override MembershipPasswordFormat PasswordFormat
		{
			get
			{
				return this._PasswordFormat;
			}
		}

		/// <summary>Gets the number of invalid password or password-answer attempts allowed before the membership user is locked out.</summary>
		/// <returns>The number of invalid password or password-answer attempts allowed before the membership user is locked out.</returns>
		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x0010813B File Offset: 0x0010633B
		public override int MaxInvalidPasswordAttempts
		{
			get
			{
				return this._MaxInvalidPasswordAttempts;
			}
		}

		/// <summary>Gets the time window between which consecutive failed attempts to provide a valid password or password answers are tracked.</summary>
		/// <returns>The time window, in minutes, during which consecutive failed attempts to provide a valid password or password answers are tracked. The default is 10 minutes. If the interval between the current failed attempt and the last failed attempt is greater than the <see cref="P:System.Web.Security.SqlMembershipProvider.PasswordAttemptWindow" /> property setting, each failed attempt is treated as if it were the first failed attempt.</returns>
		// Token: 0x170016B4 RID: 5812
		// (get) Token: 0x06004D11 RID: 19729 RVA: 0x00108143 File Offset: 0x00106343
		public override int PasswordAttemptWindow
		{
			get
			{
				return this._PasswordAttemptWindow;
			}
		}

		/// <summary>Gets the minimum length required for a password.</summary>
		/// <returns>The minimum length required for a password. </returns>
		// Token: 0x170016B5 RID: 5813
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x0010814B File Offset: 0x0010634B
		public override int MinRequiredPasswordLength
		{
			get
			{
				return this._MinRequiredPasswordLength;
			}
		}

		/// <summary>Gets the minimum number of special characters that must be present in a valid password.</summary>
		/// <returns>The minimum number of special characters that must be present in a valid password.</returns>
		// Token: 0x170016B6 RID: 5814
		// (get) Token: 0x06004D13 RID: 19731 RVA: 0x00108153 File Offset: 0x00106353
		public override int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				return this._MinRequiredNonalphanumericCharacters;
			}
		}

		/// <summary>Gets the regular expression used to evaluate a password.</summary>
		/// <returns>A regular expression used to evaluate a password.</returns>
		// Token: 0x170016B7 RID: 5815
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x0010815B File Offset: 0x0010635B
		public override string PasswordStrengthRegularExpression
		{
			get
			{
				return this._PasswordStrengthRegularExpression;
			}
		}

		/// <summary>Gets or sets the name of the application to store and retrieve membership information for.</summary>
		/// <returns>The name of the application to store and retrieve membership information for. The default is the <see cref="P:System.Web.HttpRequest.ApplicationPath" /> property value for the current <see cref="P:System.Web.HttpContext.Request" />.</returns>
		/// <exception cref="T:System.ArgumentException">An attempt was made to set the <see cref="P:System.Web.Security.SqlMembershipProvider.ApplicationName" /> property to an empty string or <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An attempt was made to set the <see cref="P:System.Web.Security.SqlMembershipProvider.ApplicationName" /> property to a string that is longer than 256 characters.</exception>
		// Token: 0x170016B8 RID: 5816
		// (get) Token: 0x06004D15 RID: 19733 RVA: 0x00108163 File Offset: 0x00106363
		// (set) Token: 0x06004D16 RID: 19734 RVA: 0x0010816B File Offset: 0x0010636B
		public override string ApplicationName
		{
			get
			{
				return this._AppName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw ExceptionUtil.PropertyNullOrEmpty("ApplicationName");
				}
				if (value.Length > 256)
				{
					throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
				}
				this._AppName = value;
			}
		}

		/// <summary>Initializes the SQL Server membership provider with the property values specified in the ASP.NET application's configuration file. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Security.SqlMembershipProvider" /> instance to initialize. </param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the names and values of configuration options for the membership provider. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="enablePasswordRetrieval" />, <see langword="enablePasswordReset" />, <see langword="requiresQuestionAndAnswer" />, or <see langword="requiresUniqueEmail" /> attribute is set to a value other than a <see langword="Boolean" />.- or -The <see langword="maxInvalidPasswordAttempts" /> or the <see langword="passwordAttemptWindow" /> attribute is set to a value other than a positive integer.- or -The <see langword="minRequiredPasswordLength" /> attribute is set to a value other than a positive integer, or the value is greater than 128.- or -The <see langword="minRequiredNonalphanumericCharacters" /> attribute is set to a value other than zero or a positive integer, or the value is greater than 128.- or -The value for the <see langword="passwordStrengthRegularExpression" /> attribute is not a valid regular expression.- or -The <see langword="applicationName" /> attribute is set to a value that is greater than 256 characters.- or -The <see langword="passwordFormat" /> attribute specified in the application configuration file is an invalid <see cref="T:System.Web.Security.MembershipPasswordFormat" /> enumeration.- or -The <see langword="passwordFormat" /> attribute is set to <see cref="F:System.Web.Security.MembershipPasswordFormat.Hashed" /> and the <see langword="enablePasswordRetrieval" /> attribute is set to <see langword="true" /> in the application configuration.- or -The <see langword="passwordFormat" /> attribute is set to <see langword="Encrypted" /> and the  configuration element specifies <see langword="AutoGenerate" /> for the <see langword="decryptionKey" /> attribute.- or -The <see langword="connectionStringName" /> attribute is empty or does not exist in the application configuration.- or - The value of the connection string for the <see langword="connectionStringName" /> attribute value is empty, or the specified <see langword="connectionStringName" /> does not exist in the application configuration file.- or - The value for the <see langword="commandTimeout" /> attribute is set to a value other than zero or a positive integer.- or -The application configuration file for this <see cref="T:System.Web.Security.SqlMembershipProvider" /> instance contains an unrecognized attribute.</exception>
		/// <exception cref="T:System.Web.HttpException">The current trust level is less than <see langword="Low" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The provider has already been initialized prior to the current call to the <see cref="M:System.Web.Security.SqlMembershipProvider.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" /> method.</exception>
		// Token: 0x06004D17 RID: 19735 RVA: 0x001081A4 File Offset: 0x001063A4
		public override void Initialize(string name, NameValueCollection config)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (string.IsNullOrEmpty(name))
			{
				name = "SqlMembershipProvider";
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("MembershipSqlProvider_description"));
			}
			base.Initialize(name, config);
			this._SchemaVersionCheck = 0;
			this._EnablePasswordRetrieval = SecUtility.GetBooleanValue(config, "enablePasswordRetrieval", false);
			this._EnablePasswordReset = SecUtility.GetBooleanValue(config, "enablePasswordReset", true);
			this._RequiresQuestionAndAnswer = SecUtility.GetBooleanValue(config, "requiresQuestionAndAnswer", true);
			this._RequiresUniqueEmail = SecUtility.GetBooleanValue(config, "requiresUniqueEmail", true);
			this._MaxInvalidPasswordAttempts = SecUtility.GetIntValue(config, "maxInvalidPasswordAttempts", 5, false, 0);
			this._PasswordAttemptWindow = SecUtility.GetIntValue(config, "passwordAttemptWindow", 10, false, 0);
			this._MinRequiredPasswordLength = SecUtility.GetIntValue(config, "minRequiredPasswordLength", 7, false, 128);
			this._MinRequiredNonalphanumericCharacters = SecUtility.GetIntValue(config, "minRequiredNonalphanumericCharacters", 1, true, 128);
			this._passwordStrengthRegexTimeout = SecUtility.GetNullableIntValue(config, "passwordStrengthRegexTimeout");
			this._PasswordStrengthRegularExpression = config["passwordStrengthRegularExpression"];
			if (this._PasswordStrengthRegularExpression != null)
			{
				this._PasswordStrengthRegularExpression = this._PasswordStrengthRegularExpression.Trim();
				if (this._PasswordStrengthRegularExpression.Length == 0)
				{
					goto IL_017D;
				}
				try
				{
					Regex regex = new Regex(this._PasswordStrengthRegularExpression);
					goto IL_017D;
				}
				catch (ArgumentException ex)
				{
					throw new ProviderException(ex.Message, ex);
				}
			}
			this._PasswordStrengthRegularExpression = string.Empty;
			IL_017D:
			if (this._MinRequiredNonalphanumericCharacters > this._MinRequiredPasswordLength)
			{
				throw new HttpException(SR.GetString("MinRequiredNonalphanumericCharacters_can_not_be_more_than_MinRequiredPasswordLength"));
			}
			this._CommandTimeout = SecUtility.GetIntValue(config, "commandTimeout", 30, true, 0);
			this._AppName = config["applicationName"];
			if (string.IsNullOrEmpty(this._AppName))
			{
				this._AppName = SecUtility.GetDefaultAppName();
			}
			if (this._AppName.Length > 256)
			{
				throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
			}
			string text = config["passwordFormat"];
			if (text == null)
			{
				text = "Hashed";
			}
			if (!(text == "Clear"))
			{
				if (!(text == "Encrypted"))
				{
					if (!(text == "Hashed"))
					{
						throw new ProviderException(SR.GetString("Provider_bad_password_format"));
					}
					this._PasswordFormat = MembershipPasswordFormat.Hashed;
				}
				else
				{
					this._PasswordFormat = MembershipPasswordFormat.Encrypted;
				}
			}
			else
			{
				this._PasswordFormat = MembershipPasswordFormat.Clear;
			}
			if (this.PasswordFormat == MembershipPasswordFormat.Hashed && this.EnablePasswordRetrieval)
			{
				throw new ProviderException(SR.GetString("Provider_can_not_retrieve_hashed_password"));
			}
			this._sqlConnectionString = SecUtility.GetConnectionString(config);
			string text2 = config["passwordCompatMode"];
			if (!string.IsNullOrEmpty(text2))
			{
				this._LegacyPasswordCompatibilityMode = (MembershipPasswordCompatibilityMode)Enum.Parse(typeof(MembershipPasswordCompatibilityMode), text2);
			}
			config.Remove("connectionStringName");
			config.Remove("connectionString");
			config.Remove("enablePasswordRetrieval");
			config.Remove("enablePasswordReset");
			config.Remove("requiresQuestionAndAnswer");
			config.Remove("applicationName");
			config.Remove("requiresUniqueEmail");
			config.Remove("maxInvalidPasswordAttempts");
			config.Remove("passwordAttemptWindow");
			config.Remove("commandTimeout");
			config.Remove("passwordFormat");
			config.Remove("name");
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
		}

		// Token: 0x06004D18 RID: 19736 RVA: 0x00108574 File Offset: 0x00106774
		private void CheckSchemaVersion(SqlConnection connection)
		{
			string[] array = new string[] { "Common", "Membership" };
			string text = "1";
			SecUtility.CheckSchemaVersion(this, connection, array, text, ref this._SchemaVersionCheck);
		}

		// Token: 0x170016B9 RID: 5817
		// (get) Token: 0x06004D19 RID: 19737 RVA: 0x001085AD File Offset: 0x001067AD
		private int CommandTimeout
		{
			get
			{
				return this._CommandTimeout;
			}
		}

		/// <summary>Adds a new user to the SQL Server membership database.</summary>
		/// <param name="username">The user name for the new user. </param>
		/// <param name="password">The password for the new user. </param>
		/// <param name="email">The e-mail address for the new user. </param>
		/// <param name="passwordQuestion">The password question for the new user.</param>
		/// <param name="passwordAnswer">The password answer for the new user.</param>
		/// <param name="isApproved">Whether or not the new user is approved to be validated.</param>
		/// <param name="providerUserKey">A <see cref="T:System.Guid" /> that uniquely identifies the membership user in the SQL Server database.</param>
		/// <param name="status">One of the <see cref="T:System.Web.Security.MembershipCreateStatus" /> values, indicating whether the user was created successfully.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object for the newly created user. If no user was created, this method returns <see langword="null" />.</returns>
		// Token: 0x06004D1A RID: 19738 RVA: 0x001085B8 File Offset: 0x001067B8
		public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
		{
			if (!SecUtility.ValidateParameter(ref password, true, true, false, 128))
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			string text = this.GenerateSalt();
			string text2 = this.EncodePassword(password, (int)this._PasswordFormat, text);
			if (text2.Length > 128)
			{
				status = MembershipCreateStatus.InvalidPassword;
				return null;
			}
			if (passwordAnswer != null)
			{
				passwordAnswer = passwordAnswer.Trim();
			}
			string text3;
			if (!string.IsNullOrEmpty(passwordAnswer))
			{
				if (passwordAnswer.Length > 128)
				{
					status = MembershipCreateStatus.InvalidAnswer;
					return null;
				}
				text3 = this.EncodePassword(passwordAnswer.ToLower(CultureInfo.InvariantCulture), (int)this._PasswordFormat, text);
			}
			else
			{
				text3 = passwordAnswer;
			}
			if (!SecUtility.ValidateParameter(ref text3, this.RequiresQuestionAndAnswer, true, false, 128))
			{
				status = MembershipCreateStatus.InvalidAnswer;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref username, true, true, true, 256))
			{
				status = MembershipCreateStatus.InvalidUserName;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref email, this.RequiresUniqueEmail, this.RequiresUniqueEmail, false, 256))
			{
				status = MembershipCreateStatus.InvalidEmail;
				return null;
			}
			if (!SecUtility.ValidateParameter(ref passwordQuestion, this.RequiresQuestionAndAnswer, true, false, 256))
			{
				status = MembershipCreateStatus.InvalidQuestion;
				return null;
			}
			if (providerUserKey != null && !(providerUserKey is Guid))
			{
				status = MembershipCreateStatus.InvalidProviderUserKey;
				return null;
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
			if (this.PasswordStrengthRegularExpression.Length > 0 && !RegexUtil.IsMatch(password, this.PasswordStrengthRegularExpression, RegexOptions.None, this._passwordStrengthRegexTimeout))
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
			MembershipUser membershipUser;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					DateTime dateTime = this.RoundToSeconds(DateTime.UtcNow);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_CreateUser", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@Password", SqlDbType.NVarChar, text2));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordSalt", SqlDbType.NVarChar, text));
					sqlCommand.Parameters.Add(this.CreateInputParam("@Email", SqlDbType.NVarChar, email));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordQuestion", SqlDbType.NVarChar, passwordQuestion));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAnswer", SqlDbType.NVarChar, text3));
					sqlCommand.Parameters.Add(this.CreateInputParam("@IsApproved", SqlDbType.Bit, isApproved));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UniqueEmail", SqlDbType.Int, this.RequiresUniqueEmail ? 1 : 0));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordFormat", SqlDbType.Int, (int)this.PasswordFormat));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, dateTime));
					SqlParameter sqlParameter = this.CreateInputParam("@UserId", SqlDbType.UniqueIdentifier, providerUserKey);
					sqlParameter.Direction = ParameterDirection.InputOutput;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					try
					{
						sqlCommand.ExecuteNonQuery();
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627 || ex.Number == 2601 || ex.Number == 2512)
						{
							status = MembershipCreateStatus.DuplicateUserName;
							return null;
						}
						throw;
					}
					int num2 = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					if (num2 < 0 || num2 > 11)
					{
						num2 = 11;
					}
					status = (MembershipCreateStatus)num2;
					if (num2 != 0)
					{
						membershipUser = null;
					}
					else
					{
						providerUserKey = new Guid(sqlCommand.Parameters["@UserId"].Value.ToString());
						dateTime = dateTime.ToLocalTime();
						membershipUser = new MembershipUser(this.Name, username, providerUserKey, email, passwordQuestion, null, isApproved, false, dateTime, dateTime, dateTime, dateTime, new DateTime(1754, 1, 1));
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
			return membershipUser;
		}

		/// <summary>Updates the password question and answer for a user in the SQL Server membership database.</summary>
		/// <param name="username">The user to change the password question and answer for. </param>
		/// <param name="password">The password for the specified user. </param>
		/// <param name="newPasswordQuestion">The new password question for the specified user.</param>
		/// <param name="newPasswordAnswer">The new password answer for the specified user.</param>
		/// <returns>
		///     <see langword="true" /> if the update was successful; otherwise, <see langword="false" />. A value of <see langword="false" /> is also returned if the <paramref name="password" /> is incorrect, the user is locked out, or the user does not exist in the database.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string (""), contains a comma, or is longer than 256 characters.- or -
		///         <paramref name="password" /> is an empty string or is longer than 128 characters.- or -
		///         <paramref name="newPasswordQuestion" /> is an empty string or is longer than 256 characters.- or -
		///         <paramref name="newPasswordAnswer" /> is an empty string or is longer than 128 characters.- or -The encoded version of <paramref name="newPasswordAnswer" /> is longer than 128 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="password" /> is <see langword="null" />.- or -
		///         <paramref name="newPasswordQuestion" /> is <see langword="null" /> and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.- or -
		///         <paramref name="newPasswordAnswer" /> is <see langword="null" /> and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An error occurred when changing the password question and answer in the database.</exception>
		// Token: 0x06004D1B RID: 19739 RVA: 0x00108A90 File Offset: 0x00106C90
		public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			SecUtility.CheckParameter(ref password, true, true, false, 128, "password");
			string text;
			int num;
			if (!this.CheckPassword(username, password, false, false, out text, out num))
			{
				return false;
			}
			SecUtility.CheckParameter(ref newPasswordQuestion, this.RequiresQuestionAndAnswer, this.RequiresQuestionAndAnswer, false, 256, "newPasswordQuestion");
			if (newPasswordAnswer != null)
			{
				newPasswordAnswer = newPasswordAnswer.Trim();
			}
			SecUtility.CheckParameter(ref newPasswordAnswer, this.RequiresQuestionAndAnswer, this.RequiresQuestionAndAnswer, false, 128, "newPasswordAnswer");
			string text2;
			if (!string.IsNullOrEmpty(newPasswordAnswer))
			{
				text2 = this.EncodePassword(newPasswordAnswer.ToLower(CultureInfo.InvariantCulture), num, text);
			}
			else
			{
				text2 = newPasswordAnswer;
			}
			SecUtility.CheckParameter(ref text2, this.RequiresQuestionAndAnswer, this.RequiresQuestionAndAnswer, false, 128, "newPasswordAnswer");
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_ChangePasswordQuestionAndAnswer", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@NewPasswordQuestion", SqlDbType.NVarChar, newPasswordQuestion));
					sqlCommand.Parameters.Add(this.CreateInputParam("@NewPasswordAnswer", SqlDbType.NVarChar, text2));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					int num2 = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					if (num2 != 0)
					{
						throw new ProviderException(SqlMembershipProvider.GetExceptionText(num2));
					}
					flag = num2 == 0;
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

		/// <summary>Returns the password for the specified user name from the SQL Server membership database.</summary>
		/// <param name="username">The user to retrieve the password for. </param>
		/// <param name="passwordAnswer">The password answer for the user. </param>
		/// <returns>The password for the specified user name.</returns>
		/// <exception cref="T:System.Web.Security.MembershipPasswordException">
		///         <paramref name="passwordAnswer" /> is invalid. - or -The membership user identified by <paramref name="username" /> is locked out.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///         <see cref="P:System.Web.Security.SqlMembershipProvider.EnablePasswordRetrieval" /> is set to <see langword="false" />. </exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="username" /> is not found in the membership database.- or -An error occurred while retrieving the password from the database. </exception>
		/// <exception cref="T:System.ArgumentException">One of the parameter values exceeds the maximum allowed length.- or -
		///         <paramref name="username" /> is an empty string (""), contains a comma, or is longer than 256 characters.- or -
		///         <paramref name="passwordAnswer" /> is an empty string and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.- or -
		///         <paramref name="passwordAnswer" /> is greater than 128 characters.- or -The encoded version of <paramref name="passwordAnswer" /> is greater than 128 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="passwordAnswer" /> is <see langword="null" /> and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.</exception>
		// Token: 0x06004D1C RID: 19740 RVA: 0x00108CBC File Offset: 0x00106EBC
		public override string GetPassword(string username, string passwordAnswer)
		{
			if (!this.EnablePasswordRetrieval)
			{
				throw new NotSupportedException(SR.GetString("Membership_PasswordRetrieval_not_supported"));
			}
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			string encodedPasswordAnswer = this.GetEncodedPasswordAnswer(username, passwordAnswer);
			SecUtility.CheckParameter(ref encodedPasswordAnswer, this.RequiresQuestionAndAnswer, this.RequiresQuestionAndAnswer, false, 128, "passwordAnswer");
			int num = 0;
			int num2 = 0;
			string passwordFromDB = this.GetPasswordFromDB(username, encodedPasswordAnswer, this.RequiresQuestionAndAnswer, out num, out num2);
			if (passwordFromDB != null)
			{
				return this.UnEncodePassword(passwordFromDB, num);
			}
			string exceptionText = SqlMembershipProvider.GetExceptionText(num2);
			if (SqlMembershipProvider.IsStatusDueToBadPassword(num2))
			{
				throw new MembershipPasswordException(exceptionText);
			}
			throw new ProviderException(exceptionText);
		}

		/// <summary>Modifies a user's password.</summary>
		/// <param name="username">The user to update the password for. </param>
		/// <param name="oldPassword">The current password for the specified user. </param>
		/// <param name="newPassword">The new password for the specified user. </param>
		/// <returns>
		///     <see langword="true" /> if the password was updated successfully. <see langword="false" /> if the supplied old password is invalid, the user is locked out, or the user does not exist in the database.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string (""), contains a comma, or is longer than 256 characters.- or -
		///         <paramref name="oldPassword" /> is an empty string or longer than 128 characters.- or -
		///         <paramref name="newPassword" /> is an empty string or longer than 128 characters.- or -The encoded version of <paramref name="newPassword" /> is greater than 128 characters.- or -The change-password action was canceled by a subscriber to the <see cref="E:System.Web.Security.Membership.ValidatingPassword" /> event, and the <see cref="P:System.Web.Security.ValidatePasswordEventArgs.FailureInformation" /> property was <see langword="null" />.- or -The length of <paramref name="newPassword" /> is less than the minimum length specified in the <see cref="P:System.Web.Security.SqlMembershipProvider.MinRequiredPasswordLength" /> property.- or -The number of non-alphabetic characters in <paramref name="newPassword" /> is less than the required number of non-alphabetic characters specified in the <see cref="P:System.Web.Security.SqlMembershipProvider.MinRequiredNonAlphanumericCharacters" /> property.- or -
		///         <paramref name="newPassword" /> does not pass the regular expression defined in the <see cref="P:System.Web.Security.SqlMembershipProvider.PasswordStrengthRegularExpression" /> property.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="oldPassword" /> is <see langword="null" />.- or -
		///         <paramref name="newPassword" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.Security.MembershipPasswordException">
		///         <paramref name="username" /> was not found in the database.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An error occurred while setting the new password value at the database. </exception>
		/// <exception cref="T:System.Exception">An unhandled exception occurred.</exception>
		// Token: 0x06004D1D RID: 19741 RVA: 0x00108D60 File Offset: 0x00106F60
		public override bool ChangePassword(string username, string oldPassword, string newPassword)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			SecUtility.CheckParameter(ref oldPassword, true, true, false, 128, "oldPassword");
			SecUtility.CheckParameter(ref newPassword, true, true, false, 128, "newPassword");
			string text = null;
			int num;
			if (!this.CheckPassword(username, oldPassword, false, false, out text, out num))
			{
				return false;
			}
			if (newPassword.Length < this.MinRequiredPasswordLength)
			{
				throw new ArgumentException(SR.GetString("Password_too_short", new object[]
				{
					"newPassword",
					this.MinRequiredPasswordLength.ToString(CultureInfo.InvariantCulture)
				}));
			}
			int num2 = 0;
			for (int i = 0; i < newPassword.Length; i++)
			{
				if (!char.IsLetterOrDigit(newPassword, i))
				{
					num2++;
				}
			}
			if (num2 < this.MinRequiredNonAlphanumericCharacters)
			{
				throw new ArgumentException(SR.GetString("Password_need_more_non_alpha_numeric_chars", new object[]
				{
					"newPassword",
					this.MinRequiredNonAlphanumericCharacters.ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (this.PasswordStrengthRegularExpression.Length > 0 && !RegexUtil.IsMatch(newPassword, this.PasswordStrengthRegularExpression, RegexOptions.None, this._passwordStrengthRegexTimeout))
			{
				throw new ArgumentException(SR.GetString("Password_does_not_match_regular_expression", new object[] { "newPassword" }));
			}
			string text2 = this.EncodePassword(newPassword, num, text);
			if (text2.Length > 128)
			{
				throw new ArgumentException(SR.GetString("Membership_password_too_long"), "newPassword");
			}
			ValidatePasswordEventArgs e = new ValidatePasswordEventArgs(username, newPassword, false);
			this.OnValidatingPassword(e);
			if (!e.Cancel)
			{
				bool flag;
				try
				{
					SqlConnectionHolder sqlConnectionHolder = null;
					try
					{
						sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
						this.CheckSchemaVersion(sqlConnectionHolder.Connection);
						SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_SetPassword", sqlConnectionHolder.Connection);
						sqlCommand.CommandTimeout = this.CommandTimeout;
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
						sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
						sqlCommand.Parameters.Add(this.CreateInputParam("@NewPassword", SqlDbType.NVarChar, text2));
						sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordSalt", SqlDbType.NVarChar, text));
						sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordFormat", SqlDbType.Int, num));
						sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
						SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
						sqlParameter.Direction = ParameterDirection.ReturnValue;
						sqlCommand.Parameters.Add(sqlParameter);
						sqlCommand.ExecuteNonQuery();
						int num3 = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
						if (num3 != 0)
						{
							string exceptionText = SqlMembershipProvider.GetExceptionText(num3);
							if (SqlMembershipProvider.IsStatusDueToBadPassword(num3))
							{
								throw new MembershipPasswordException(exceptionText);
							}
							throw new ProviderException(exceptionText);
						}
						else
						{
							flag = true;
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
			if (e.FailureInformation != null)
			{
				throw e.FailureInformation;
			}
			throw new ArgumentException(SR.GetString("Membership_Custom_Password_Validation_Failure"), "newPassword");
		}

		/// <summary>Resets a user's password to a new, automatically generated password.</summary>
		/// <param name="username">The user to reset the password for. </param>
		/// <param name="passwordAnswer">The password answer for the specified user. </param>
		/// <returns>The new password for the specified user.</returns>
		/// <exception cref="T:System.Web.Security.MembershipPasswordException">
		///         <paramref name="passwordAnswer" /> is invalid. - or -The user account is currently locked.</exception>
		/// <exception cref="T:System.NotSupportedException">
		///         <see cref="P:System.Web.Security.SqlMembershipProvider.EnablePasswordReset" /> is set to <see langword="false" />. </exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">
		///         <paramref name="username" /> is not found in the membership database.- or -The change password action was canceled by a subscriber to the <see cref="E:System.Web.Security.Membership.ValidatingPassword" /> event and the <see cref="P:System.Web.Security.ValidatePasswordEventArgs.FailureInformation" /> property was <see langword="null" />.- or -An error occurred while retrieving the password from the database. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string (""), contains a comma, or is longer than 256 characters.- or -
		///         <paramref name="passwordAnswer" /> is an empty string, or is longer than 128 characters, and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.- or -
		///         <paramref name="passwordAnswer" /> is longer than 128 characters after encoding.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.- or -
		///         <paramref name="passwordAnswer" /> is <see langword="null" /> and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresQuestionAndAnswer" /> is <see langword="true" />.</exception>
		/// <exception cref="T:System.Exception">An unhandled exception occurred.</exception>
		// Token: 0x06004D1E RID: 19742 RVA: 0x001090C4 File Offset: 0x001072C4
		public override string ResetPassword(string username, string passwordAnswer)
		{
			if (!this.EnablePasswordReset)
			{
				throw new NotSupportedException(SR.GetString("Not_configured_to_support_password_resets"));
			}
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			int num;
			string text;
			int num2;
			string text2;
			int num3;
			int num4;
			bool flag;
			DateTime dateTime;
			DateTime dateTime2;
			this.GetPasswordWithFormat(username, false, out num, out text, out num2, out text2, out num3, out num4, out flag, out dateTime, out dateTime2);
			if (num != 0)
			{
				if (SqlMembershipProvider.IsStatusDueToBadPassword(num))
				{
					throw new MembershipPasswordException(SqlMembershipProvider.GetExceptionText(num));
				}
				throw new ProviderException(SqlMembershipProvider.GetExceptionText(num));
			}
			else
			{
				if (passwordAnswer != null)
				{
					passwordAnswer = passwordAnswer.Trim();
				}
				string text3;
				if (!string.IsNullOrEmpty(passwordAnswer))
				{
					text3 = this.EncodePassword(passwordAnswer.ToLower(CultureInfo.InvariantCulture), num2, text2);
				}
				else
				{
					text3 = passwordAnswer;
				}
				SecUtility.CheckParameter(ref text3, this.RequiresQuestionAndAnswer, this.RequiresQuestionAndAnswer, false, 128, "passwordAnswer");
				string text4 = this.GeneratePassword();
				ValidatePasswordEventArgs e = new ValidatePasswordEventArgs(username, text4, false);
				this.OnValidatingPassword(e);
				if (!e.Cancel)
				{
					string text5;
					try
					{
						SqlConnectionHolder sqlConnectionHolder = null;
						try
						{
							sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
							this.CheckSchemaVersion(sqlConnectionHolder.Connection);
							SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_ResetPassword", sqlConnectionHolder.Connection);
							sqlCommand.CommandTimeout = this.CommandTimeout;
							sqlCommand.CommandType = CommandType.StoredProcedure;
							sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
							sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
							sqlCommand.Parameters.Add(this.CreateInputParam("@NewPassword", SqlDbType.NVarChar, this.EncodePassword(text4, num2, text2)));
							sqlCommand.Parameters.Add(this.CreateInputParam("@MaxInvalidPasswordAttempts", SqlDbType.Int, this.MaxInvalidPasswordAttempts));
							sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAttemptWindow", SqlDbType.Int, this.PasswordAttemptWindow));
							sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordSalt", SqlDbType.NVarChar, text2));
							sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordFormat", SqlDbType.Int, num2));
							sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
							if (this.RequiresQuestionAndAnswer)
							{
								sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAnswer", SqlDbType.NVarChar, text3));
							}
							SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
							sqlParameter.Direction = ParameterDirection.ReturnValue;
							sqlCommand.Parameters.Add(sqlParameter);
							sqlCommand.ExecuteNonQuery();
							num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
							if (num != 0)
							{
								string exceptionText = SqlMembershipProvider.GetExceptionText(num);
								if (SqlMembershipProvider.IsStatusDueToBadPassword(num))
								{
									throw new MembershipPasswordException(exceptionText);
								}
								throw new ProviderException(exceptionText);
							}
							else
							{
								text5 = text4;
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
					return text5;
				}
				if (e.FailureInformation != null)
				{
					throw e.FailureInformation;
				}
				throw new ProviderException(SR.GetString("Membership_Custom_Password_Validation_Failure"));
			}
		}

		/// <summary>Updates information about a user in the SQL Server membership database.</summary>
		/// <param name="user">A <see cref="T:System.Web.Security.MembershipUser" /> object that represents the user to update and the updated information for the user. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="user" /> is <see langword="null" />. - or -The <see cref="P:System.Web.Security.MembershipUser.UserName" /> property of <paramref name="user" /> is <see langword="null" />.- or -The <see cref="P:System.Web.Security.MembershipUser.Email" /> property of <paramref name="user" /> is <see langword="null" /> and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresUniqueEmail" /> is set to <see langword="true" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.Security.MembershipUser.UserName" /> property of <paramref name="user" /> is an empty string (""), contains a comma, or is longer than 256 characters.- or -The <see cref="P:System.Web.Security.MembershipUser.Email" /> property of <paramref name="user" /> is longer than 256 characters.- or -The <see cref="P:System.Web.Security.MembershipUser.Email" /> property of <paramref name="user" /> is an empty string and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresUniqueEmail" /> is set to <see langword="true" />.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see cref="P:System.Web.Security.MembershipUser.UserName" /> property of <paramref name="user" /> was not found in the database.- or -The <see cref="P:System.Web.Security.MembershipUser.Email" /> property of <paramref name="user" /> was equal to an existing e-mail address in the database and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresUniqueEmail" /> is set to true.- or -The user update failed.</exception>
		// Token: 0x06004D1F RID: 19743 RVA: 0x001093F0 File Offset: 0x001075F0
		public override void UpdateUser(MembershipUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			string text = user.UserName;
			SecUtility.CheckParameter(ref text, true, true, true, 256, "UserName");
			text = user.Email;
			SecUtility.CheckParameter(ref text, this.RequiresUniqueEmail, this.RequiresUniqueEmail, false, 256, "Email");
			user.Email = text;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_UpdateUser", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, user.UserName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@Email", SqlDbType.NVarChar, user.Email));
					sqlCommand.Parameters.Add(this.CreateInputParam("@Comment", SqlDbType.NText, user.Comment));
					sqlCommand.Parameters.Add(this.CreateInputParam("@IsApproved", SqlDbType.Bit, user.IsApproved ? 1 : 0));
					sqlCommand.Parameters.Add(this.CreateInputParam("@LastLoginDate", SqlDbType.DateTime, user.LastLoginDate.ToUniversalTime()));
					sqlCommand.Parameters.Add(this.CreateInputParam("@LastActivityDate", SqlDbType.DateTime, user.LastActivityDate.ToUniversalTime()));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UniqueEmail", SqlDbType.Int, this.RequiresUniqueEmail ? 1 : 0));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					int num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					if (num != 0)
					{
						throw new ProviderException(SqlMembershipProvider.GetExceptionText(num));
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

		/// <summary>Verifies that the specified user name and password exist in the SQL Server membership database.</summary>
		/// <param name="username">The name of the user to validate. </param>
		/// <param name="password">The password for the specified user. </param>
		/// <returns>
		///     <see langword="true" /> if the specified username and password are valid; otherwise, <see langword="false" />. A value of <see langword="false" /> is also returned if the user does not exist in the database.</returns>
		// Token: 0x06004D20 RID: 19744 RVA: 0x00109670 File Offset: 0x00107870
		public override bool ValidateUser(string username, string password)
		{
			if (SecUtility.ValidateParameter(ref username, true, true, true, 256) && SecUtility.ValidateParameter(ref password, true, true, false, 128) && this.CheckPassword(username, password, true, true))
			{
				PerfCounters.IncrementCounter(AppPerfCounter.MEMBER_SUCCESS);
				WebBaseEvent.RaiseSystemEvent(null, 4002, username);
				return true;
			}
			PerfCounters.IncrementCounter(AppPerfCounter.MEMBER_FAIL);
			WebBaseEvent.RaiseSystemEvent(null, 4006, username);
			return false;
		}

		/// <summary>Clears the user's locked-out status so that the membership user can be validated.</summary>
		/// <param name="username">The name of the membership user to clear the locked-out status for.</param>
		/// <returns>
		///     <see langword="true" /> if the membership user was successfully unlocked; otherwise, <see langword="false" />. A value of <see langword="false" /> is also returned if the user does not exist in the database.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string, is longer than 256 characters, or contains a comma.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004D21 RID: 19745 RVA: 0x001096D4 File Offset: 0x001078D4
		public override bool UnlockUser(string username)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_UnlockUser", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					if (((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1)) == 0)
					{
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

		/// <summary>Gets the information from the data source for the membership user associated with the specified unique identifier and updates the last activity date/time stamp for the user, if specified.</summary>
		/// <param name="providerUserKey">The unique identifier for the user.</param>
		/// <param name="userIsOnline">
		///       <see langword="true" /> to update the last-activity date/time stamp for the specified user; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the user associated with the specified unique identifier. If no user is found in the database for the specified <paramref name="providerUserKey" /> value, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="providerUserKey" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="providerUserKey" /> is not of type <see cref="T:System.Guid" />.</exception>
		// Token: 0x06004D22 RID: 19746 RVA: 0x001097E8 File Offset: 0x001079E8
		public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
		{
			if (providerUserKey == null)
			{
				throw new ArgumentNullException("providerUserKey");
			}
			if (!(providerUserKey is Guid))
			{
				throw new ArgumentException(SR.GetString("Membership_InvalidProviderUserKey"), "providerUserKey");
			}
			SqlDataReader sqlDataReader = null;
			MembershipUser membershipUser;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetUserByUserId", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserId", SqlDbType.UniqueIdentifier, providerUserKey));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UpdateLastActivity", SqlDbType.Bit, userIsOnline));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						string nullableString = this.GetNullableString(sqlDataReader, 0);
						string nullableString2 = this.GetNullableString(sqlDataReader, 1);
						string nullableString3 = this.GetNullableString(sqlDataReader, 2);
						bool boolean = sqlDataReader.GetBoolean(3);
						DateTime dateTime = sqlDataReader.GetDateTime(4).ToLocalTime();
						DateTime dateTime2 = sqlDataReader.GetDateTime(5).ToLocalTime();
						DateTime dateTime3 = sqlDataReader.GetDateTime(6).ToLocalTime();
						DateTime dateTime4 = sqlDataReader.GetDateTime(7).ToLocalTime();
						string nullableString4 = this.GetNullableString(sqlDataReader, 8);
						bool boolean2 = sqlDataReader.GetBoolean(9);
						DateTime dateTime5 = sqlDataReader.GetDateTime(10).ToLocalTime();
						membershipUser = new MembershipUser(this.Name, nullableString4, providerUserKey, nullableString, nullableString2, nullableString3, boolean, boolean2, dateTime, dateTime2, dateTime3, dateTime4, dateTime5);
					}
					else
					{
						membershipUser = null;
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
						sqlDataReader = null;
					}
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
			return membershipUser;
		}

		/// <summary>Returns information from the SQL Server membership database for a user and provides an option to update the last activity date/time stamp for the user.</summary>
		/// <param name="username">The name of the user to get information for. </param>
		/// <param name="userIsOnline">
		///       <see langword="true" /> to update the last activity date/time stamp for the user; <see langword="false" /> to return user information without updating the last activity date/time stamp for the user. </param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUser" /> object representing the specified user. If no user is found in the database for the specified <paramref name="username" /> value, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> exceeds 256 characters.- or -
		///         <paramref name="username" /> contains a comma.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004D23 RID: 19747 RVA: 0x00109A00 File Offset: 0x00107C00
		public override MembershipUser GetUser(string username, bool userIsOnline)
		{
			SecUtility.CheckParameter(ref username, true, false, true, 256, "username");
			SqlDataReader sqlDataReader = null;
			MembershipUser membershipUser;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetUserByName", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UpdateLastActivity", SqlDbType.Bit, userIsOnline));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						string nullableString = this.GetNullableString(sqlDataReader, 0);
						string nullableString2 = this.GetNullableString(sqlDataReader, 1);
						string nullableString3 = this.GetNullableString(sqlDataReader, 2);
						bool boolean = sqlDataReader.GetBoolean(3);
						DateTime dateTime = sqlDataReader.GetDateTime(4).ToLocalTime();
						DateTime dateTime2 = sqlDataReader.GetDateTime(5).ToLocalTime();
						DateTime dateTime3 = sqlDataReader.GetDateTime(6).ToLocalTime();
						DateTime dateTime4 = sqlDataReader.GetDateTime(7).ToLocalTime();
						Guid guid = sqlDataReader.GetGuid(8);
						bool boolean2 = sqlDataReader.GetBoolean(9);
						DateTime dateTime5 = sqlDataReader.GetDateTime(10).ToLocalTime();
						membershipUser = new MembershipUser(this.Name, username, guid, nullableString, nullableString2, nullableString3, boolean, boolean2, dateTime, dateTime2, dateTime3, dateTime4, dateTime5);
					}
					else
					{
						membershipUser = null;
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
						sqlDataReader = null;
					}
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
			return membershipUser;
		}

		/// <summary>Gets the user name associated with the specified e-mail address.</summary>
		/// <param name="email">The e-mail address to search for. </param>
		/// <returns>The user name associated with the specified e-mail address. If no match is found, this method returns <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="email" /> exceeds 256 characters.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">More than one user with the same e-mail address exists in the database and <see cref="P:System.Web.Security.SqlMembershipProvider.RequiresUniqueEmail" /> is <see langword="true" />.</exception>
		// Token: 0x06004D24 RID: 19748 RVA: 0x00109C24 File Offset: 0x00107E24
		public override string GetUserNameByEmail(string email)
		{
			SecUtility.CheckParameter(ref email, false, false, false, 256, "email");
			string text2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetUserByEmail", sqlConnectionHolder.Connection);
					string text = null;
					SqlDataReader sqlDataReader = null;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@Email", SqlDbType.NVarChar, email));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						if (sqlDataReader.Read())
						{
							text = this.GetNullableString(sqlDataReader, 0);
							if (this.RequiresUniqueEmail && sqlDataReader.Read())
							{
								throw new ProviderException(SR.GetString("Membership_more_than_one_user_with_email"));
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
					text2 = text;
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
			return text2;
		}

		/// <summary>Removes a user's membership information from the SQL Server membership database.</summary>
		/// <param name="username">The name of the user to delete.</param>
		/// <param name="deleteAllRelatedData">
		///       <see langword="true" /> to delete data related to the user from the database; <see langword="false" /> to leave data related to the user in the database.</param>
		/// <returns>
		///     <see langword="true" /> if the user was deleted; otherwise, <see langword="false" />. A value of <see langword="false" /> is also returned if the user does not exist in the database.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="username" /> is an empty string (""), contains a comma, or is longer than 256 characters.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="username" /> is <see langword="null" />.</exception>
		// Token: 0x06004D25 RID: 19749 RVA: 0x00109D68 File Offset: 0x00107F68
		public override bool DeleteUser(string username, bool deleteAllRelatedData)
		{
			SecUtility.CheckParameter(ref username, true, true, true, 256, "username");
			bool flag;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Users_DeleteUser", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					if (deleteAllRelatedData)
					{
						sqlCommand.Parameters.Add(this.CreateInputParam("@TablesToDeleteFrom", SqlDbType.Int, 15));
					}
					else
					{
						sqlCommand.Parameters.Add(this.CreateInputParam("@TablesToDeleteFrom", SqlDbType.Int, 1));
					}
					SqlParameter sqlParameter = new SqlParameter("@NumTablesDeletedFrom", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					int num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					flag = num > 0;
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

		/// <summary>Gets a collection of all the users in the SQL Server membership database.</summary>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">The total number of users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> of <see cref="T:System.Web.Security.MembershipUser" /> objects representing all the users in the database for the configured <see cref="P:System.Web.Security.SqlMembershipProvider.ApplicationName" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> plus <paramref name="pageSize" /> minus one exceeds <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06004D26 RID: 19750 RVA: 0x00109ED0 File Offset: 0x001080D0
		public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
		{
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
			MembershipUserCollection membershipUserCollection = new MembershipUserCollection();
			totalRecords = 0;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetAllUsers", sqlConnectionHolder.Connection);
					SqlDataReader sqlDataReader = null;
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageIndex", SqlDbType.Int, pageIndex));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageSize", SqlDbType.Int, pageSize));
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							string nullableString = this.GetNullableString(sqlDataReader, 0);
							string nullableString2 = this.GetNullableString(sqlDataReader, 1);
							string nullableString3 = this.GetNullableString(sqlDataReader, 2);
							string nullableString4 = this.GetNullableString(sqlDataReader, 3);
							bool boolean = sqlDataReader.GetBoolean(4);
							DateTime dateTime = sqlDataReader.GetDateTime(5).ToLocalTime();
							DateTime dateTime2 = sqlDataReader.GetDateTime(6).ToLocalTime();
							DateTime dateTime3 = sqlDataReader.GetDateTime(7).ToLocalTime();
							DateTime dateTime4 = sqlDataReader.GetDateTime(8).ToLocalTime();
							Guid guid = sqlDataReader.GetGuid(9);
							bool boolean2 = sqlDataReader.GetBoolean(10);
							DateTime dateTime5 = sqlDataReader.GetDateTime(11).ToLocalTime();
							membershipUserCollection.Add(new MembershipUser(this.Name, nullableString, guid, nullableString2, nullableString3, nullableString4, boolean, boolean2, dateTime, dateTime2, dateTime3, dateTime4, dateTime5));
						}
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
						if (sqlParameter.Value != null && sqlParameter.Value is int)
						{
							totalRecords = (int)sqlParameter.Value;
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
			return membershipUserCollection;
		}

		/// <summary>Returns the number of users currently accessing the application.</summary>
		/// <returns>The number of users currently accessing the application.</returns>
		// Token: 0x06004D27 RID: 19751 RVA: 0x0010A18C File Offset: 0x0010838C
		public override int GetNumberOfUsersOnline()
		{
			int num2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetNumberOfUsersOnline", sqlConnectionHolder.Connection);
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@MinutesSinceLastInActive", SqlDbType.Int, Membership.UserIsOnlineTimeWindow));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					int num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					num2 = num;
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
			return num2;
		}

		/// <summary>Gets a collection of membership users where the user name contains the specified user name to match.</summary>
		/// <param name="usernameToMatch">The user name to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains the total number of matched users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains a page of <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> objects beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("") or is longer than 256 characters.- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than 1.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> plus <paramref name="pageSize" /> minus one exceeds <see cref="F:System.Int32.MaxValue" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		// Token: 0x06004D28 RID: 19752 RVA: 0x0010A2AC File Offset: 0x001084AC
		public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 256, "usernameToMatch");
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
			MembershipUserCollection membershipUserCollection2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				totalRecords = 0;
				SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_FindUsersByName", sqlConnectionHolder.Connection);
					MembershipUserCollection membershipUserCollection = new MembershipUserCollection();
					SqlDataReader sqlDataReader = null;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserNameToMatch", SqlDbType.NVarChar, usernameToMatch));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageIndex", SqlDbType.Int, pageIndex));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageSize", SqlDbType.Int, pageSize));
					sqlCommand.Parameters.Add(sqlParameter);
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							string nullableString = this.GetNullableString(sqlDataReader, 0);
							string nullableString2 = this.GetNullableString(sqlDataReader, 1);
							string nullableString3 = this.GetNullableString(sqlDataReader, 2);
							string nullableString4 = this.GetNullableString(sqlDataReader, 3);
							bool boolean = sqlDataReader.GetBoolean(4);
							DateTime dateTime = sqlDataReader.GetDateTime(5).ToLocalTime();
							DateTime dateTime2 = sqlDataReader.GetDateTime(6).ToLocalTime();
							DateTime dateTime3 = sqlDataReader.GetDateTime(7).ToLocalTime();
							DateTime dateTime4 = sqlDataReader.GetDateTime(8).ToLocalTime();
							Guid guid = sqlDataReader.GetGuid(9);
							bool boolean2 = sqlDataReader.GetBoolean(10);
							DateTime dateTime5 = sqlDataReader.GetDateTime(11).ToLocalTime();
							membershipUserCollection.Add(new MembershipUser(this.Name, nullableString, guid, nullableString2, nullableString3, nullableString4, boolean, boolean2, dateTime, dateTime2, dateTime3, dateTime4, dateTime5));
						}
						membershipUserCollection2 = membershipUserCollection;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
						if (sqlParameter.Value != null && sqlParameter.Value is int)
						{
							totalRecords = (int)sqlParameter.Value;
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
			return membershipUserCollection2;
		}

		/// <summary>Returns a collection of membership users for which the e-mail address field contains the specified e-mail address.</summary>
		/// <param name="emailToMatch">The e-mail address to search for.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">The total number of matched users.</param>
		/// <returns>A <see cref="T:System.Web.Security.MembershipUserCollection" /> that contains a page of <paramref name="pageSize" /><see cref="T:System.Web.Security.MembershipUser" /> objects beginning at the page specified by <paramref name="pageIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="emailToMatch" /> is longer than 256 characters.- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> plus <paramref name="pageSize" /> minus one exceeds <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06004D29 RID: 19753 RVA: 0x0010A594 File Offset: 0x00108794
		public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref emailToMatch, false, false, false, 256, "emailToMatch");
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
			MembershipUserCollection membershipUserCollection2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				totalRecords = 0;
				SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_FindUsersByEmail", sqlConnectionHolder.Connection);
					MembershipUserCollection membershipUserCollection = new MembershipUserCollection();
					SqlDataReader sqlDataReader = null;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@EmailToMatch", SqlDbType.NVarChar, emailToMatch));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageIndex", SqlDbType.Int, pageIndex));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageSize", SqlDbType.Int, pageSize));
					sqlCommand.Parameters.Add(sqlParameter);
					try
					{
						sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							string nullableString = this.GetNullableString(sqlDataReader, 0);
							string nullableString2 = this.GetNullableString(sqlDataReader, 1);
							string nullableString3 = this.GetNullableString(sqlDataReader, 2);
							string nullableString4 = this.GetNullableString(sqlDataReader, 3);
							bool boolean = sqlDataReader.GetBoolean(4);
							DateTime dateTime = sqlDataReader.GetDateTime(5).ToLocalTime();
							DateTime dateTime2 = sqlDataReader.GetDateTime(6).ToLocalTime();
							DateTime dateTime3 = sqlDataReader.GetDateTime(7).ToLocalTime();
							DateTime dateTime4 = sqlDataReader.GetDateTime(8).ToLocalTime();
							Guid guid = sqlDataReader.GetGuid(9);
							bool boolean2 = sqlDataReader.GetBoolean(10);
							DateTime dateTime5 = sqlDataReader.GetDateTime(11).ToLocalTime();
							membershipUserCollection.Add(new MembershipUser(this.Name, nullableString, guid, nullableString2, nullableString3, nullableString4, boolean, boolean2, dateTime, dateTime2, dateTime3, dateTime4, dateTime5));
						}
						membershipUserCollection2 = membershipUserCollection;
					}
					finally
					{
						if (sqlDataReader != null)
						{
							sqlDataReader.Close();
						}
						if (sqlParameter.Value != null && sqlParameter.Value is int)
						{
							totalRecords = (int)sqlParameter.Value;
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
			return membershipUserCollection2;
		}

		// Token: 0x06004D2A RID: 19754 RVA: 0x0010A87C File Offset: 0x00108A7C
		private bool CheckPassword(string username, string password, bool updateLastLoginActivityDate, bool failIfNotApproved)
		{
			string text;
			int num;
			return this.CheckPassword(username, password, updateLastLoginActivityDate, failIfNotApproved, out text, out num);
		}

		// Token: 0x06004D2B RID: 19755 RVA: 0x0010A898 File Offset: 0x00108A98
		private bool CheckPassword(string username, string password, bool updateLastLoginActivityDate, bool failIfNotApproved, out string salt, out int passwordFormat)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			int num;
			string text;
			int num2;
			int num3;
			bool flag;
			DateTime dateTime;
			DateTime dateTime2;
			this.GetPasswordWithFormat(username, updateLastLoginActivityDate, out num, out text, out passwordFormat, out salt, out num2, out num3, out flag, out dateTime, out dateTime2);
			if (num != 0)
			{
				return false;
			}
			if (!flag && failIfNotApproved)
			{
				return false;
			}
			string text2 = this.EncodePassword(password, passwordFormat, salt);
			bool flag2 = text.Equals(text2);
			if (flag2 && num2 == 0 && num3 == 0)
			{
				return true;
			}
			try
			{
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_UpdateUserInfo", sqlConnectionHolder.Connection);
					DateTime utcNow = DateTime.UtcNow;
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@IsPasswordCorrect", SqlDbType.Bit, flag2));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UpdateLastLoginActivityDate", SqlDbType.Bit, updateLastLoginActivityDate));
					sqlCommand.Parameters.Add(this.CreateInputParam("@MaxInvalidPasswordAttempts", SqlDbType.Int, this.MaxInvalidPasswordAttempts));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAttemptWindow", SqlDbType.Int, this.PasswordAttemptWindow));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, utcNow));
					sqlCommand.Parameters.Add(this.CreateInputParam("@LastLoginDate", SqlDbType.DateTime, flag2 ? utcNow : dateTime));
					sqlCommand.Parameters.Add(this.CreateInputParam("@LastActivityDate", SqlDbType.DateTime, flag2 ? utcNow : dateTime2));
					SqlParameter sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlCommand.ExecuteNonQuery();
					num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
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
			return flag2;
		}

		// Token: 0x06004D2C RID: 19756 RVA: 0x0010AB00 File Offset: 0x00108D00
		private void GetPasswordWithFormat(string username, bool updateLastLoginActivityDate, out int status, out string password, out int passwordFormat, out string passwordSalt, out int failedPasswordAttemptCount, out int failedPasswordAnswerAttemptCount, out bool isApproved, out DateTime lastLoginDate, out DateTime lastActivityDate)
		{
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				SqlDataReader sqlDataReader = null;
				SqlParameter sqlParameter = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetPasswordWithFormat", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UpdateLastLoginActivityDate", SqlDbType.Bit, updateLastLoginActivityDate));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);
					status = -1;
					if (sqlDataReader.Read())
					{
						password = sqlDataReader.GetString(0);
						passwordFormat = sqlDataReader.GetInt32(1);
						passwordSalt = sqlDataReader.GetString(2);
						failedPasswordAttemptCount = sqlDataReader.GetInt32(3);
						failedPasswordAnswerAttemptCount = sqlDataReader.GetInt32(4);
						isApproved = sqlDataReader.GetBoolean(5);
						lastLoginDate = sqlDataReader.GetDateTime(6);
						lastActivityDate = sqlDataReader.GetDateTime(7);
					}
					else
					{
						password = null;
						passwordFormat = 0;
						passwordSalt = null;
						failedPasswordAttemptCount = 0;
						failedPasswordAnswerAttemptCount = 0;
						isApproved = false;
						lastLoginDate = DateTime.UtcNow;
						lastActivityDate = DateTime.UtcNow;
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
						sqlDataReader = null;
						status = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					}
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

		// Token: 0x06004D2D RID: 19757 RVA: 0x0010ACF0 File Offset: 0x00108EF0
		private string GetPasswordFromDB(string username, string passwordAnswer, bool requiresQuestionAndAnswer, out int passwordFormat, out int status)
		{
			string text2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				SqlDataReader sqlDataReader = null;
				SqlParameter sqlParameter = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Membership_GetPassword", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@UserName", SqlDbType.NVarChar, username));
					sqlCommand.Parameters.Add(this.CreateInputParam("@MaxInvalidPasswordAttempts", SqlDbType.Int, this.MaxInvalidPasswordAttempts));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAttemptWindow", SqlDbType.Int, this.PasswordAttemptWindow));
					sqlCommand.Parameters.Add(this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
					if (requiresQuestionAndAnswer)
					{
						sqlCommand.Parameters.Add(this.CreateInputParam("@PasswordAnswer", SqlDbType.NVarChar, passwordAnswer));
					}
					sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					sqlCommand.Parameters.Add(sqlParameter);
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);
					status = -1;
					string text;
					if (sqlDataReader.Read())
					{
						text = sqlDataReader.GetString(0);
						passwordFormat = sqlDataReader.GetInt32(1);
					}
					else
					{
						text = null;
						passwordFormat = 0;
					}
					text2 = text;
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
						sqlDataReader = null;
						status = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
					}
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
			return text2;
		}

		// Token: 0x06004D2E RID: 19758 RVA: 0x0010AEC0 File Offset: 0x001090C0
		private string GetEncodedPasswordAnswer(string username, string passwordAnswer)
		{
			if (passwordAnswer != null)
			{
				passwordAnswer = passwordAnswer.Trim();
			}
			if (string.IsNullOrEmpty(passwordAnswer))
			{
				return passwordAnswer;
			}
			int num;
			string text;
			int num2;
			string text2;
			int num3;
			int num4;
			bool flag;
			DateTime dateTime;
			DateTime dateTime2;
			this.GetPasswordWithFormat(username, false, out num, out text, out num2, out text2, out num3, out num4, out flag, out dateTime, out dateTime2);
			if (num == 0)
			{
				return this.EncodePassword(passwordAnswer.ToLower(CultureInfo.InvariantCulture), num2, text2);
			}
			throw new ProviderException(SqlMembershipProvider.GetExceptionText(num));
		}

		/// <summary>Generates a random password that is at least 14 characters long.</summary>
		/// <returns>A random password that is at least 14 characters long.</returns>
		// Token: 0x06004D2F RID: 19759 RVA: 0x000FBC84 File Offset: 0x000F9E84
		public virtual string GeneratePassword()
		{
			return Membership.GeneratePassword((this.MinRequiredPasswordLength < 14) ? 14 : this.MinRequiredPasswordLength, this.MinRequiredNonAlphanumericCharacters);
		}

		// Token: 0x06004D30 RID: 19760 RVA: 0x0010AF20 File Offset: 0x00109120
		private SqlParameter CreateInputParam(string paramName, SqlDbType dbType, object objValue)
		{
			SqlParameter sqlParameter = new SqlParameter(paramName, dbType);
			if (objValue == null)
			{
				sqlParameter.IsNullable = true;
				sqlParameter.Value = DBNull.Value;
			}
			else
			{
				sqlParameter.Value = objValue;
			}
			return sqlParameter;
		}

		// Token: 0x06004D31 RID: 19761 RVA: 0x0010AF54 File Offset: 0x00109154
		private string GetNullableString(SqlDataReader reader, int col)
		{
			if (!reader.IsDBNull(col))
			{
				return reader.GetString(col);
			}
			return null;
		}

		// Token: 0x06004D32 RID: 19762 RVA: 0x0010AF68 File Offset: 0x00109168
		internal static string GetExceptionText(int status)
		{
			string text;
			switch (status)
			{
			case 0:
				return string.Empty;
			case 1:
				text = "Membership_UserNotFound";
				break;
			case 2:
				text = "Membership_WrongPassword";
				break;
			case 3:
				text = "Membership_WrongAnswer";
				break;
			case 4:
				text = "Membership_InvalidPassword";
				break;
			case 5:
				text = "Membership_InvalidQuestion";
				break;
			case 6:
				text = "Membership_InvalidAnswer";
				break;
			case 7:
				text = "Membership_InvalidEmail";
				break;
			default:
				if (status != 99)
				{
					text = "Provider_Error";
				}
				else
				{
					text = "Membership_AccountLockOut";
				}
				break;
			}
			return SR.GetString(text);
		}

		// Token: 0x06004D33 RID: 19763 RVA: 0x0010AFF4 File Offset: 0x001091F4
		internal static bool IsStatusDueToBadPassword(int status)
		{
			return (status >= 2 && status <= 6) || status == 99;
		}

		// Token: 0x06004D34 RID: 19764 RVA: 0x0010B005 File Offset: 0x00109205
		private DateTime RoundToSeconds(DateTime utcDateTime)
		{
			return new DateTime(utcDateTime.Year, utcDateTime.Month, utcDateTime.Day, utcDateTime.Hour, utcDateTime.Minute, utcDateTime.Second, DateTimeKind.Utc);
		}

		// Token: 0x06004D35 RID: 19765 RVA: 0x0010B038 File Offset: 0x00109238
		private string EncodePassword(string pass, int passwordFormat, string salt)
		{
			if (passwordFormat == 0)
			{
				return pass;
			}
			byte[] bytes = Encoding.Unicode.GetBytes(pass);
			byte[] array = Convert.FromBase64String(salt);
			byte[] array4;
			if (passwordFormat == 1)
			{
				HashAlgorithm hashAlgorithm = this.GetHashAlgorithm();
				if (hashAlgorithm is KeyedHashAlgorithm)
				{
					KeyedHashAlgorithm keyedHashAlgorithm = (KeyedHashAlgorithm)hashAlgorithm;
					if (keyedHashAlgorithm.Key.Length == array.Length)
					{
						keyedHashAlgorithm.Key = array;
					}
					else if (keyedHashAlgorithm.Key.Length < array.Length)
					{
						byte[] array2 = new byte[keyedHashAlgorithm.Key.Length];
						Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
						keyedHashAlgorithm.Key = array2;
					}
					else
					{
						byte[] array3 = new byte[keyedHashAlgorithm.Key.Length];
						int num;
						for (int i = 0; i < array3.Length; i += num)
						{
							num = Math.Min(array.Length, array3.Length - i);
							Buffer.BlockCopy(array, 0, array3, i, num);
						}
						keyedHashAlgorithm.Key = array3;
					}
					array4 = keyedHashAlgorithm.ComputeHash(bytes);
				}
				else
				{
					byte[] array5 = new byte[array.Length + bytes.Length];
					Buffer.BlockCopy(array, 0, array5, 0, array.Length);
					Buffer.BlockCopy(bytes, 0, array5, array.Length, bytes.Length);
					array4 = hashAlgorithm.ComputeHash(array5);
				}
			}
			else
			{
				byte[] array6 = new byte[array.Length + bytes.Length];
				Buffer.BlockCopy(array, 0, array6, 0, array.Length);
				Buffer.BlockCopy(bytes, 0, array6, array.Length, bytes.Length);
				array4 = this.EncryptPassword(array6, this._LegacyPasswordCompatibilityMode);
			}
			return Convert.ToBase64String(array4);
		}

		// Token: 0x06004D36 RID: 19766 RVA: 0x0010B19C File Offset: 0x0010939C
		private string UnEncodePassword(string pass, int passwordFormat)
		{
			if (passwordFormat == 0)
			{
				return pass;
			}
			if (passwordFormat == 1)
			{
				throw new ProviderException(SR.GetString("Provider_can_not_decode_hashed_password"));
			}
			byte[] array = Convert.FromBase64String(pass);
			byte[] array2 = this.DecryptPassword(array);
			if (array2 == null)
			{
				return null;
			}
			return Encoding.Unicode.GetString(array2, 16, array2.Length - 16);
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x0010B1EC File Offset: 0x001093EC
		private string GenerateSalt()
		{
			byte[] array = new byte[16];
			new RNGCryptoServiceProvider().GetBytes(array);
			return Convert.ToBase64String(array);
		}

		// Token: 0x06004D38 RID: 19768 RVA: 0x0010B214 File Offset: 0x00109414
		private HashAlgorithm GetHashAlgorithm()
		{
			if (this.s_HashAlgorithm != null)
			{
				return HashAlgorithm.Create(this.s_HashAlgorithm);
			}
			string text = Membership.HashAlgorithmType;
			if (this._LegacyPasswordCompatibilityMode == MembershipPasswordCompatibilityMode.Framework20 && !Membership.IsHashAlgorithmFromMembershipConfig && text != "MD5")
			{
				text = "SHA1";
			}
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create(text);
			if (hashAlgorithm == null)
			{
				RuntimeConfig.GetAppConfig().Membership.ThrowHashAlgorithmException();
			}
			this.s_HashAlgorithm = text;
			return hashAlgorithm;
		}

		// Token: 0x04002931 RID: 10545
		internal const int SALT_SIZE = 16;

		// Token: 0x04002932 RID: 10546
		private string _sqlConnectionString;

		// Token: 0x04002933 RID: 10547
		private bool _EnablePasswordRetrieval;

		// Token: 0x04002934 RID: 10548
		private bool _EnablePasswordReset;

		// Token: 0x04002935 RID: 10549
		private bool _RequiresQuestionAndAnswer;

		// Token: 0x04002936 RID: 10550
		private string _AppName;

		// Token: 0x04002937 RID: 10551
		private bool _RequiresUniqueEmail;

		// Token: 0x04002938 RID: 10552
		private int _MaxInvalidPasswordAttempts;

		// Token: 0x04002939 RID: 10553
		private int _CommandTimeout;

		// Token: 0x0400293A RID: 10554
		private int _PasswordAttemptWindow;

		// Token: 0x0400293B RID: 10555
		private int _MinRequiredPasswordLength;

		// Token: 0x0400293C RID: 10556
		private int _MinRequiredNonalphanumericCharacters;

		// Token: 0x0400293D RID: 10557
		private string _PasswordStrengthRegularExpression;

		// Token: 0x0400293E RID: 10558
		private int _SchemaVersionCheck;

		// Token: 0x0400293F RID: 10559
		private MembershipPasswordFormat _PasswordFormat;

		// Token: 0x04002940 RID: 10560
		private MembershipPasswordCompatibilityMode _LegacyPasswordCompatibilityMode;

		// Token: 0x04002941 RID: 10561
		private string s_HashAlgorithm;

		// Token: 0x04002942 RID: 10562
		private int? _passwordStrengthRegexTimeout;

		// Token: 0x04002943 RID: 10563
		private const int PASSWORD_SIZE = 14;
	}
}
