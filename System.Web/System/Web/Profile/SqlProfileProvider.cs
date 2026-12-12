using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Web.DataAccess;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Profile
{
	/// <summary>Manages storage of profile information for an ASP.NET application in a SQL Server database.</summary>
	// Token: 0x0200016B RID: 363
	public class SqlProfileProvider : ProfileProvider
	{
		/// <summary>Initializes the SQL Server profile provider with the property values specified in the ASP.NET application's configuration file. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Profile.SqlProfileProvider" /> instance to initialize. </param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that contains the names and values of configuration options for the profile provider. </param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The <see langword="connectionStringName" /> attribute is an empty string ("") or is not specified in the application configuration file for this <see cref="T:System.Web.Profile.SqlProfileProvider" /> instance.- or - The value of the connection string specified in the <see langword="connectionStringName" /> attribute value is empty or the specified <see langword="connectionStringName" /> value does not exist in the application configuration file for this <see cref="T:System.Web.Profile.SqlProfileProvider" /> instance.- or - The <see langword="applicationName" /> attribute value exceeds 256 characters.- or - The application configuration file for this <see cref="T:System.Web.Profile.SqlProfileProvider" /> instance contains an unrecognized attribute. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="config" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.HttpException">The current trust level is less than <see cref="F:System.Web.AspNetHostingPermissionLevel.Low" />.</exception>
		// Token: 0x06001445 RID: 5189 RVA: 0x0003B50C File Offset: 0x0003970C
		public override void Initialize(string name, NameValueCollection config)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			if (name == null || name.Length < 1)
			{
				name = "SqlProfileProvider";
			}
			if (string.IsNullOrEmpty(config["description"]))
			{
				config.Remove("description");
				config.Add("description", SR.GetString("ProfileSqlProvider_description"));
			}
			base.Initialize(name, config);
			this._SchemaVersionCheck = 0;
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
			this._CommandTimeout = SecUtility.GetIntValue(config, "commandTimeout", 30, true, 0);
			config.Remove("commandTimeout");
			config.Remove("connectionStringName");
			config.Remove("connectionString");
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

		// Token: 0x06001446 RID: 5190 RVA: 0x0003B658 File Offset: 0x00039858
		private void CheckSchemaVersion(SqlConnection connection)
		{
			string[] array = new string[] { "Profile" };
			string text = "1";
			SecUtility.CheckSchemaVersion(this, connection, array, text, ref this._SchemaVersionCheck);
		}

		/// <summary>Gets or sets the name of the application for which to store and retrieve profile information.</summary>
		/// <returns>The name of the application for which to store and retrieve profile information. The default is the <see cref="P:System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath" /> value.</returns>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to set the <see cref="P:System.Web.Profile.SqlProfileProvider.ApplicationName" /> property by a caller that does not have <see cref="F:System.Web.AspNetHostingPermissionLevel.High" /> ASP.NET hosting permission.</exception>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">An attempt was made to set the <see cref="P:System.Web.Profile.SqlProfileProvider.ApplicationName" /> property to a string that is longer than 256 characters.</exception>
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x0003B689 File Offset: 0x00039889
		// (set) Token: 0x06001448 RID: 5192 RVA: 0x0003B691 File Offset: 0x00039891
		public override string ApplicationName
		{
			get
			{
				return this._AppName;
			}
			set
			{
				if (value.Length > 256)
				{
					throw new ProviderException(SR.GetString("Provider_application_name_too_long"));
				}
				this._AppName = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x0003B6B7 File Offset: 0x000398B7
		private int CommandTimeout
		{
			get
			{
				return this._CommandTimeout;
			}
		}

		/// <summary>Retrieves profile property information and values from a SQL Server profile database.</summary>
		/// <param name="sc">The <see cref="T:System.Configuration.SettingsContext" /> that contains user profile information.</param>
		/// <param name="properties">A <see cref="T:System.Configuration.SettingsPropertyCollection" /> containing profile information for the properties to be retrieved.</param>
		/// <returns>A <see cref="T:System.Configuration.SettingsPropertyValueCollection" /> containing profile property information and values.</returns>
		// Token: 0x0600144A RID: 5194 RVA: 0x0003B6C0 File Offset: 0x000398C0
		public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext sc, SettingsPropertyCollection properties)
		{
			SettingsPropertyValueCollection settingsPropertyValueCollection = new SettingsPropertyValueCollection();
			if (properties.Count < 1)
			{
				return settingsPropertyValueCollection;
			}
			string text = (string)sc["UserName"];
			foreach (object obj in properties)
			{
				SettingsProperty settingsProperty = (SettingsProperty)obj;
				if (settingsProperty.SerializeAs == SettingsSerializeAs.ProviderSpecific)
				{
					if (settingsProperty.PropertyType.IsPrimitive || settingsProperty.PropertyType == typeof(string))
					{
						settingsProperty.SerializeAs = SettingsSerializeAs.String;
					}
					else
					{
						settingsProperty.SerializeAs = SettingsSerializeAs.Xml;
					}
				}
				settingsPropertyValueCollection.Add(new SettingsPropertyValue(settingsProperty));
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.GetPropertyValuesFromDatabase(text, settingsPropertyValueCollection);
			}
			return settingsPropertyValueCollection;
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0003B78C File Offset: 0x0003998C
		private void GetPropertyValuesFromDatabase(string userName, SettingsPropertyValueCollection svc)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8))
			{
				EtwTrace.Trace(EtwTraceType.ETW_TYPE_PROFILE_BEGIN, HttpContext.Current.WorkerRequest);
			}
			string[] array = null;
			string text = null;
			byte[] array2 = null;
			if (httpContext != null)
			{
				string text2 = (httpContext.Request.IsAuthenticated ? httpContext.User.Identity.Name : httpContext.Request.AnonymousID);
			}
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				SqlDataReader sqlDataReader = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					sqlDataReader = new SqlCommand("dbo.aspnet_Profile_GetProperties", sqlConnectionHolder.Connection)
					{
						CommandTimeout = this.CommandTimeout,
						CommandType = CommandType.StoredProcedure,
						Parameters = 
						{
							this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName),
							this.CreateInputParam("@UserName", SqlDbType.NVarChar, userName),
							this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow)
						}
					}.ExecuteReader(CommandBehavior.SingleRow);
					if (sqlDataReader.Read())
					{
						array = sqlDataReader.GetString(0).Split(new char[] { ':' });
						text = sqlDataReader.GetString(1);
						int num = (int)sqlDataReader.GetBytes(2, 0L, null, 0, 0);
						array2 = new byte[num];
						sqlDataReader.GetBytes(2, 0L, array2, 0, num);
					}
				}
				finally
				{
					if (sqlConnectionHolder != null)
					{
						sqlConnectionHolder.Close();
						sqlConnectionHolder = null;
					}
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
					}
				}
				ProfileModule.ParseDataFromDB(array, text, array2, svc);
				if (httpContext != null && HostingEnvironment.IsHosted && EtwTrace.IsTraceEnabled(4, 8))
				{
					EtwTrace.Trace(EtwTraceType.ETW_TYPE_PROFILE_END, HttpContext.Current.WorkerRequest, userName);
				}
			}
			catch
			{
				throw;
			}
		}

		/// <summary>Updates the SQL Server profile database with the specified property values.</summary>
		/// <param name="sc">The <see cref="T:System.Configuration.SettingsContext" /> that contains user profile information.</param>
		/// <param name="properties">A <see cref="T:System.Configuration.SettingsPropertyValueCollection" /> containing profile information and values for the properties to be updated.</param>
		// Token: 0x0600144C RID: 5196 RVA: 0x0003B984 File Offset: 0x00039B84
		public override void SetPropertyValues(SettingsContext sc, SettingsPropertyValueCollection properties)
		{
			string text = (string)sc["UserName"];
			bool flag = (bool)sc["IsAuthenticated"];
			if (text == null || text.Length < 1 || properties.Count < 1)
			{
				return;
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			byte[] array = null;
			ProfileModule.PrepareDataForSaving(ref empty, ref empty2, ref array, true, properties, flag);
			if (empty.Length == 0)
			{
				return;
			}
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					new SqlCommand("dbo.aspnet_Profile_SetProperties", sqlConnectionHolder.Connection)
					{
						CommandTimeout = this.CommandTimeout,
						CommandType = CommandType.StoredProcedure,
						Parameters = 
						{
							this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName),
							this.CreateInputParam("@UserName", SqlDbType.NVarChar, text),
							this.CreateInputParam("@PropertyNames", SqlDbType.NText, empty),
							this.CreateInputParam("@PropertyValuesString", SqlDbType.NText, empty2),
							this.CreateInputParam("@PropertyValuesBinary", SqlDbType.Image, array),
							this.CreateInputParam("@IsUserAnonymous", SqlDbType.Bit, !flag),
							this.CreateInputParam("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow)
						}
					}.ExecuteNonQuery();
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

		// Token: 0x0600144D RID: 5197 RVA: 0x0003BB5C File Offset: 0x00039D5C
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

		/// <summary>Deletes profile properties and information for the supplied list of profiles from the data source.</summary>
		/// <param name="profiles">A <see cref="T:System.Web.Profile.ProfileInfoCollection" />  that contains profile information for profiles to be deleted.</param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfoCollection.Count" /> value of zero.- or -One of the <see cref="T:System.Web.Profile.ProfileInfo" /> objects in <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> that is an empty string (""), exceeds a length of 256 characters, or contains a comma.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="profiles" /> is <see langword="null" />.- or -One of the <see cref="T:System.Web.Profile.ProfileInfo" /> objects in <paramref name="profiles" /> has a <see cref="P:System.Web.Profile.ProfileInfo.UserName" /> that is <see langword="null" />.</exception>
		// Token: 0x0600144E RID: 5198 RVA: 0x0003BB84 File Offset: 0x00039D84
		public override int DeleteProfiles(ProfileInfoCollection profiles)
		{
			if (profiles == null)
			{
				throw new ArgumentNullException("profiles");
			}
			if (profiles.Count < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_collection_empty", new object[] { "profiles" }), "profiles");
			}
			string[] array = new string[profiles.Count];
			int num = 0;
			foreach (object obj in profiles)
			{
				ProfileInfo profileInfo = (ProfileInfo)obj;
				array[num++] = profileInfo.UserName;
			}
			return this.DeleteProfiles(array);
		}

		/// <summary>Deletes profile properties and information from the data source for the supplied list of user names.</summary>
		/// <param name="usernames">A string array of user names for profiles to be deleted. </param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="usernames" /> is zero.- or -One of the items in <paramref name="usernames" /> is an empty string (""), exceeds a length of 256 characters, or contains a comma.- or -Two or more items in <paramref name="usernames" /> have the same value.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernames" /> is <see langword="null" />.- or -One of the items in <paramref name="usernames" /> is <see langword="null" />.</exception>
		// Token: 0x0600144F RID: 5199 RVA: 0x0003BC30 File Offset: 0x00039E30
		public override int DeleteProfiles(string[] usernames)
		{
			SecUtility.CheckArrayParameter(ref usernames, true, true, true, 256, "usernames");
			int num = 0;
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
						int num2 = usernames.Length - i;
						while (num2 < usernames.Length && text.Length + usernames[num2].Length + 1 < 4000)
						{
							text = text + "," + usernames[num2];
							i--;
							num2++;
						}
						if (!flag && i > 0)
						{
							SqlCommand sqlCommand = new SqlCommand("BEGIN TRANSACTION", sqlConnectionHolder.Connection);
							sqlCommand.ExecuteNonQuery();
							flag = true;
						}
						object obj = new SqlCommand("dbo.aspnet_Profile_DeleteProfiles", sqlConnectionHolder.Connection)
						{
							CommandTimeout = this.CommandTimeout,
							CommandType = CommandType.StoredProcedure,
							Parameters = 
							{
								this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName),
								this.CreateInputParam("@UserNames", SqlDbType.NVarChar, text)
							}
						}.ExecuteScalar();
						if (obj != null && obj is int)
						{
							num += (int)obj;
						}
					}
					if (flag)
					{
						SqlCommand sqlCommand = new SqlCommand("COMMIT TRANSACTION", sqlConnectionHolder.Connection);
						sqlCommand.ExecuteNonQuery();
						flag = false;
					}
				}
				catch
				{
					if (flag)
					{
						SqlCommand sqlCommand2 = new SqlCommand("ROLLBACK TRANSACTION", sqlConnectionHolder.Connection);
						sqlCommand2.ExecuteNonQuery();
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
			return num;
		}

		/// <summary>Deletes user profile data for profiles in which the last activity date occurred before the specified date and time.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> values, specifying whether anonymous, authenticated, or both types of profiles are deleted.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>The number of profiles deleted from the data source.</returns>
		// Token: 0x06001450 RID: 5200 RVA: 0x0003BE1C File Offset: 0x0003A01C
		public override int DeleteInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			int num;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					object obj = new SqlCommand("dbo.aspnet_Profile_DeleteInactiveProfiles", sqlConnectionHolder.Connection)
					{
						CommandTimeout = this.CommandTimeout,
						CommandType = CommandType.StoredProcedure,
						Parameters = 
						{
							this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName),
							this.CreateInputParam("@ProfileAuthOptions", SqlDbType.Int, (int)authenticationOption),
							this.CreateInputParam("@InactiveSinceDate", SqlDbType.DateTime, userInactiveSinceDate.ToUniversalTime())
						}
					}.ExecuteScalar();
					if (obj == null || !(obj is int))
					{
						num = 0;
					}
					else
					{
						num = (int)obj;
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
			return num;
		}

		/// <summary>Gets the number of profiles in the data source where the last activity date occurred on or before the specified <paramref name="userInactiveSinceDate" />.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <returns>The number of profiles in the data source for which the last activity date occurred before the specified date and time.</returns>
		// Token: 0x06001451 RID: 5201 RVA: 0x0003BF14 File Offset: 0x0003A114
		public override int GetNumberOfInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate)
		{
			int num;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					object obj = new SqlCommand("dbo.aspnet_Profile_GetNumberOfInactiveProfiles", sqlConnectionHolder.Connection)
					{
						CommandTimeout = this.CommandTimeout,
						CommandType = CommandType.StoredProcedure,
						Parameters = 
						{
							this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName),
							this.CreateInputParam("@ProfileAuthOptions", SqlDbType.Int, (int)authenticationOption),
							this.CreateInputParam("@InactiveSinceDate", SqlDbType.DateTime, userInactiveSinceDate.ToUniversalTime())
						}
					}.ExecuteScalar();
					if (obj == null || !(obj is int))
					{
						num = 0;
					}
					else
					{
						num = (int)obj;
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
			return num;
		}

		/// <summary>Retrieves user profile data for profiles in the data source.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for all of the profiles in the data source.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001452 RID: 5202 RVA: 0x0003C00C File Offset: 0x0003A20C
		public override ProfileInfoCollection GetAllProfiles(ProfileAuthenticationOption authenticationOption, int pageIndex, int pageSize, out int totalRecords)
		{
			return this.GetProfilesForQuery(new SqlParameter[0], authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves user profile data for profiles in which the last activity date occurred on or before the specified date and time.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" /> values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="userInactiveSinceDate">A <see cref="T:System.DateTime" /> that identifies which user profiles are considered inactive. If the <see cref="P:System.Web.Profile.ProfileInfo.LastActivityDate" />  of a user profile occurs on or before this date and time, the profile is considered inactive.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information about the inactive profiles.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001453 RID: 5203 RVA: 0x0003C020 File Offset: 0x0003A220
		public override ProfileInfoCollection GetAllInactiveProfiles(ProfileAuthenticationOption authenticationOption, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			return this.GetProfilesForQuery(new SqlParameter[] { this.CreateInputParam("@InactiveSinceDate", SqlDbType.DateTime, userInactiveSinceDate.ToUniversalTime()) }, authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves profile information for profiles in which the user name matches the specified name.</summary>
		/// <param name="authenticationOption">One of the <see cref="T:System.Web.Profile.ProfileAuthenticationOption" />  values, specifying whether anonymous, authenticated, or both types of profiles are returned.</param>
		/// <param name="usernameToMatch">The user name for which to search.</param>
		/// <param name="pageIndex">The index of the page of results to return. <paramref name="pageIndex" /> is zero-based.</param>
		/// <param name="pageSize">The size of the page of results to return.</param>
		/// <param name="totalRecords">When this method returns, contains an integer that identifies the total number of profiles. This parameter is passed uninitialized.</param>
		/// <returns>A <see cref="T:System.Web.Profile.ProfileInfoCollection" /> containing user profile information for profiles where the user name matches the supplied <paramref name="usernameToMatch" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="usernameToMatch" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="usernameToMatch" /> is an empty string ("") or exceeds 256 characters.- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001454 RID: 5204 RVA: 0x0003C05C File Offset: 0x0003A25C
		public override ProfileInfoCollection FindProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 256, "username");
			return this.GetProfilesForQuery(new SqlParameter[] { this.CreateInputParam("@UserNameToMatch", SqlDbType.NVarChar, usernameToMatch) }, authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		/// <summary>Retrieves profile information for profiles in which the last activity date occurred on or before the specified date and time and the user name for the profile matches the specified name.</summary>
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
		///         <paramref name="usernameToMatch" /> is an empty string ("") or exceeds 256 characters.- or -
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than one.- or -
		///         <paramref name="pageIndex" /> multiplied by <paramref name="pageSize" /> is larger than <see cref="F:System.Int32.MaxValue" />.</exception>
		// Token: 0x06001455 RID: 5205 RVA: 0x0003C0A4 File Offset: 0x0003A2A4
		public override ProfileInfoCollection FindInactiveProfilesByUserName(ProfileAuthenticationOption authenticationOption, string usernameToMatch, DateTime userInactiveSinceDate, int pageIndex, int pageSize, out int totalRecords)
		{
			SecUtility.CheckParameter(ref usernameToMatch, true, true, false, 256, "username");
			return this.GetProfilesForQuery(new SqlParameter[]
			{
				this.CreateInputParam("@UserNameToMatch", SqlDbType.NVarChar, usernameToMatch),
				this.CreateInputParam("@InactiveSinceDate", SqlDbType.DateTime, userInactiveSinceDate.ToUniversalTime())
			}, authenticationOption, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0003C108 File Offset: 0x0003A308
		private ProfileInfoCollection GetProfilesForQuery(SqlParameter[] args, ProfileAuthenticationOption authenticationOption, int pageIndex, int pageSize, out int totalRecords)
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
			ProfileInfoCollection profileInfoCollection2;
			try
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				SqlDataReader sqlDataReader = null;
				try
				{
					sqlConnectionHolder = SqlConnectionHelper.GetConnection(this._sqlConnectionString, true);
					this.CheckSchemaVersion(sqlConnectionHolder.Connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_Profile_GetProfiles", sqlConnectionHolder.Connection);
					sqlCommand.CommandTimeout = this.CommandTimeout;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(this.CreateInputParam("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
					sqlCommand.Parameters.Add(this.CreateInputParam("@ProfileAuthOptions", SqlDbType.Int, (int)authenticationOption));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageIndex", SqlDbType.Int, pageIndex));
					sqlCommand.Parameters.Add(this.CreateInputParam("@PageSize", SqlDbType.Int, pageSize));
					foreach (SqlParameter sqlParameter in args)
					{
						sqlCommand.Parameters.Add(sqlParameter);
					}
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
					ProfileInfoCollection profileInfoCollection = new ProfileInfoCollection();
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						bool boolean = sqlDataReader.GetBoolean(1);
						DateTime dateTime = DateTime.SpecifyKind(sqlDataReader.GetDateTime(2), DateTimeKind.Utc);
						DateTime dateTime2 = DateTime.SpecifyKind(sqlDataReader.GetDateTime(3), DateTimeKind.Utc);
						int @int = sqlDataReader.GetInt32(4);
						profileInfoCollection.Add(new ProfileInfo(@string, boolean, dateTime, dateTime2, @int));
					}
					totalRecords = profileInfoCollection.Count;
					if (sqlDataReader.NextResult() && sqlDataReader.Read())
					{
						totalRecords = sqlDataReader.GetInt32(0);
					}
					profileInfoCollection2 = profileInfoCollection;
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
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
			return profileInfoCollection2;
		}

		// Token: 0x04001526 RID: 5414
		private string _AppName;

		// Token: 0x04001527 RID: 5415
		private string _sqlConnectionString;

		// Token: 0x04001528 RID: 5416
		private int _SchemaVersionCheck;

		// Token: 0x04001529 RID: 5417
		private int _CommandTimeout;
	}
}
