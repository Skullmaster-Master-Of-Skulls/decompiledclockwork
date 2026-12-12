using System;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.DataAccess;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Implements a personalization provider that uses Microsoft SQL Server.</summary>
	// Token: 0x0200056B RID: 1387
	public class SqlPersonalizationProvider : PersonalizationProvider
	{
		/// <summary>Gets or sets the name of the application to store and retrieve personalization information for.</summary>
		/// <returns>The name of the application to store and retrieve personalization information for. The default is the <see cref="P:System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath" /> property value for the current <see cref="P:System.Web.HttpContext.Request" />.</returns>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">The property was set to a string with a length greater than 256 characters.</exception>
		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x0600465A RID: 18010 RVA: 0x000E78FC File Offset: 0x000E5AFC
		// (set) Token: 0x0600465B RID: 18011 RVA: 0x000E791C File Offset: 0x000E5B1C
		public override string ApplicationName
		{
			get
			{
				if (string.IsNullOrEmpty(this._applicationName))
				{
					this._applicationName = SecUtility.GetDefaultAppName();
				}
				return this._applicationName;
			}
			set
			{
				if (value != null && value.Length > 256)
				{
					throw new ProviderException(SR.GetString("PersonalizationProvider_ApplicationNameExceedMaxLength", new object[] { 256.ToString(CultureInfo.CurrentCulture) }));
				}
				this._applicationName = value;
			}
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x000E796C File Offset: 0x000E5B6C
		private SqlParameter CreateParameter(string name, SqlDbType dbType, object value)
		{
			return new SqlParameter(name, dbType)
			{
				Value = value
			};
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x000E798C File Offset: 0x000E5B8C
		private PersonalizationStateInfoCollection FindSharedState(string path, int pageIndex, int pageSize, out int totalRecords)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			SqlDataReader sqlDataReader = null;
			totalRecords = 0;
			PersonalizationStateInfoCollection personalizationStateInfoCollection2;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_FindState", connection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("AllUsersScope", SqlDbType.Bit));
					sqlParameter.Value = true;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					parameters.AddWithValue("PageIndex", pageIndex);
					parameters.AddWithValue("PageSize", pageSize);
					SqlParameter sqlParameter2 = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter2.Direction = ParameterDirection.ReturnValue;
					parameters.Add(sqlParameter2);
					sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
					if (path != null)
					{
						sqlParameter.Value = path;
					}
					sqlParameter = parameters.Add("UserName", SqlDbType.NVarChar);
					sqlParameter = parameters.Add("InactiveSinceDate", SqlDbType.DateTime);
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
					PersonalizationStateInfoCollection personalizationStateInfoCollection = new PersonalizationStateInfoCollection();
					if (sqlDataReader != null)
					{
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								string @string = sqlDataReader.GetString(0);
								DateTime dateTime = (sqlDataReader.IsDBNull(1) ? DateTime.MinValue : DateTime.SpecifyKind(sqlDataReader.GetDateTime(1), DateTimeKind.Utc));
								int num = (sqlDataReader.IsDBNull(2) ? 0 : sqlDataReader.GetInt32(2));
								int num2 = (sqlDataReader.IsDBNull(3) ? 0 : sqlDataReader.GetInt32(3));
								int num3 = (sqlDataReader.IsDBNull(4) ? 0 : sqlDataReader.GetInt32(4));
								personalizationStateInfoCollection.Add(new SharedPersonalizationStateInfo(@string, dateTime, num, num2, num3));
							}
						}
						sqlDataReader.Close();
						sqlDataReader = null;
					}
					if (sqlParameter2.Value != null && sqlParameter2.Value is int)
					{
						totalRecords = (int)sqlParameter2.Value;
					}
					personalizationStateInfoCollection2 = personalizationStateInfoCollection;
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
			return personalizationStateInfoCollection2;
		}

		/// <summary>Returns a collection containing zero or more <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived objects, based on the specified scope and parameters.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the personalization information to be queried. This value cannot be <see langword="null" />.</param>
		/// <param name="query">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> containing a query. This value can be <see langword="null" />.</param>
		/// <param name="pageIndex">The location where the query starts.</param>
		/// <param name="pageSize">The number of records to return.</param>
		/// <param name="totalRecords">The total number of records available.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfoCollection" /> containing zero or more <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateInfo" />-derived objects.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="pageIndex" /> is less than zero.- or -
		///         <paramref name="pageSize" /> is less than or equal to zero.- or -The combination of <paramref name="pageIndex" /> and <paramref name="pageSize" /> results in a value greater than <see cref="F:System.Int32.MaxValue" />.- or -
		///         <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.PathToMatch" /> is non-<see langword="null" /> and is an empty string ("") after trimming.- or -The length of <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.PathToMatch" /> is greater than 256 characters when the value is non-<see langword="null" />.- or -
		///         <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.UsernameToMatch" /> is non-<see langword="null" /> and is an empty string after trimming.- or -The length of <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.UsernameToMatch" /> is greater than 256 characters when the value is non-<see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The<paramref name=" scope" /> specified is not a valid value from the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x0600465E RID: 18014 RVA: 0x000E7BB4 File Offset: 0x000E5DB4
		public override PersonalizationStateInfoCollection FindState(PersonalizationScope scope, PersonalizationStateQuery query, int pageIndex, int pageSize, out int totalRecords)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			PersonalizationProviderHelper.CheckPageIndexAndSize(pageIndex, pageSize);
			if (scope == PersonalizationScope.Shared)
			{
				string text = null;
				if (query != null)
				{
					text = StringUtil.CheckAndTrimString(query.PathToMatch, "query.PathToMatch", false, 256);
				}
				return this.FindSharedState(text, pageIndex, pageSize, out totalRecords);
			}
			string text2 = null;
			DateTime dateTime = PersonalizationAdministration.DefaultInactiveSinceDate;
			string text3 = null;
			if (query != null)
			{
				text2 = StringUtil.CheckAndTrimString(query.PathToMatch, "query.PathToMatch", false, 256);
				dateTime = query.UserInactiveSinceDate;
				text3 = StringUtil.CheckAndTrimString(query.UsernameToMatch, "query.UsernameToMatch", false, 256);
			}
			return this.FindUserState(text2, dateTime, text3, pageIndex, pageSize, out totalRecords);
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x000E7C4C File Offset: 0x000E5E4C
		private PersonalizationStateInfoCollection FindUserState(string path, DateTime inactiveSinceDate, string username, int pageIndex, int pageSize, out int totalRecords)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			SqlDataReader sqlDataReader = null;
			totalRecords = 0;
			PersonalizationStateInfoCollection personalizationStateInfoCollection2;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_FindState", connection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("AllUsersScope", SqlDbType.Bit));
					sqlParameter.Value = false;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					parameters.AddWithValue("PageIndex", pageIndex);
					parameters.AddWithValue("PageSize", pageSize);
					SqlParameter sqlParameter2 = new SqlParameter("@ReturnValue", SqlDbType.Int);
					sqlParameter2.Direction = ParameterDirection.ReturnValue;
					parameters.Add(sqlParameter2);
					sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
					if (path != null)
					{
						sqlParameter.Value = path;
					}
					sqlParameter = parameters.Add("UserName", SqlDbType.NVarChar);
					if (username != null)
					{
						sqlParameter.Value = username;
					}
					sqlParameter = parameters.Add("InactiveSinceDate", SqlDbType.DateTime);
					if (inactiveSinceDate != PersonalizationAdministration.DefaultInactiveSinceDate)
					{
						sqlParameter.Value = inactiveSinceDate.ToUniversalTime();
					}
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SequentialAccess);
					PersonalizationStateInfoCollection personalizationStateInfoCollection = new PersonalizationStateInfoCollection();
					if (sqlDataReader != null)
					{
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								string @string = sqlDataReader.GetString(0);
								DateTime dateTime = DateTime.SpecifyKind(sqlDataReader.GetDateTime(1), DateTimeKind.Utc);
								int @int = sqlDataReader.GetInt32(2);
								string string2 = sqlDataReader.GetString(3);
								DateTime dateTime2 = DateTime.SpecifyKind(sqlDataReader.GetDateTime(4), DateTimeKind.Utc);
								personalizationStateInfoCollection.Add(new UserPersonalizationStateInfo(@string, dateTime, @int, string2, dateTime2));
							}
						}
						sqlDataReader.Close();
						sqlDataReader = null;
					}
					if (sqlParameter2.Value != null && sqlParameter2.Value is int)
					{
						totalRecords = (int)sqlParameter2.Value;
					}
					personalizationStateInfoCollection2 = personalizationStateInfoCollection;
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
			return personalizationStateInfoCollection2;
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x000E7E6C File Offset: 0x000E606C
		private SqlConnectionHolder GetConnectionHolder()
		{
			SqlConnection sqlConnection = null;
			SqlConnectionHolder connection = SqlConnectionHelper.GetConnection(this._connectionString, true);
			if (connection != null)
			{
				sqlConnection = connection.Connection;
			}
			if (sqlConnection == null)
			{
				throw new ProviderException(SR.GetString("PersonalizationProvider_CantAccess", new object[] { this.Name }));
			}
			return connection;
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x000E7EB8 File Offset: 0x000E60B8
		private int GetCountOfSharedState(string path)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			int num = 0;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_GetCountOfState", connection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("Count", SqlDbType.Int));
					sqlParameter.Direction = ParameterDirection.Output;
					sqlParameter = parameters.Add(new SqlParameter("AllUsersScope", SqlDbType.Bit));
					sqlParameter.Value = true;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
					if (path != null)
					{
						sqlParameter.Value = path;
					}
					sqlParameter = parameters.Add("UserName", SqlDbType.NVarChar);
					sqlParameter = parameters.Add("InactiveSinceDate", SqlDbType.DateTime);
					sqlCommand.ExecuteNonQuery();
					sqlParameter = sqlCommand.Parameters[0];
					if (sqlParameter != null && sqlParameter.Value != null && sqlParameter.Value is int)
					{
						num = (int)sqlParameter.Value;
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

		/// <summary>Returns a count of the number of rows in the underlying data store that exist for the specified <paramref name="scope" /> parameter.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the personalization information to be queried. This value cannot be <see langword="null" />.</param>
		/// <param name="query">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> containing a query. This value can be <see langword="null" />.</param>
		/// <returns>The number of rows in the underlying data store that exist for the specified <paramref name="scope" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.PathToMatch" /> is non-<see langword="null" /> and is an empty string ("") after trimming.- or -The length of <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.PathToMatch" /> is greater than 256 characters when the value is non-<see langword="null" />.- or -
		///         <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.UsernameToMatch" /> is non-<see langword="null" /> and is an empty string after trimming.- or -The length of <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery.UsernameToMatch" /> is greater than 256 characters when the value is non-<see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The<paramref name=" scope" /> specified is not a valid value from the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x06004662 RID: 18018 RVA: 0x000E800C File Offset: 0x000E620C
		public override int GetCountOfState(PersonalizationScope scope, PersonalizationStateQuery query)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			if (scope == PersonalizationScope.Shared)
			{
				string text = null;
				if (query != null)
				{
					text = StringUtil.CheckAndTrimString(query.PathToMatch, "query.PathToMatch", false, 256);
				}
				return this.GetCountOfSharedState(text);
			}
			string text2 = null;
			DateTime dateTime = PersonalizationAdministration.DefaultInactiveSinceDate;
			string text3 = null;
			if (query != null)
			{
				text2 = StringUtil.CheckAndTrimString(query.PathToMatch, "query.PathToMatch", false, 256);
				dateTime = query.UserInactiveSinceDate;
				text3 = StringUtil.CheckAndTrimString(query.UsernameToMatch, "query.UsernameToMatch", false, 256);
			}
			return this.GetCountOfUserState(text2, dateTime, text3);
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x000E8094 File Offset: 0x000E6294
		private int GetCountOfUserState(string path, DateTime inactiveSinceDate, string username)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			int num = 0;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_GetCountOfState", connection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("Count", SqlDbType.Int));
					sqlParameter.Direction = ParameterDirection.Output;
					sqlParameter = parameters.Add(new SqlParameter("AllUsersScope", SqlDbType.Bit));
					sqlParameter.Value = false;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
					if (path != null)
					{
						sqlParameter.Value = path;
					}
					sqlParameter = parameters.Add("UserName", SqlDbType.NVarChar);
					if (username != null)
					{
						sqlParameter.Value = username;
					}
					sqlParameter = parameters.Add("InactiveSinceDate", SqlDbType.DateTime);
					if (inactiveSinceDate != PersonalizationAdministration.DefaultInactiveSinceDate)
					{
						sqlParameter.Value = inactiveSinceDate.ToUniversalTime();
					}
					sqlCommand.ExecuteNonQuery();
					sqlParameter = sqlCommand.Parameters[0];
					if (sqlParameter != null && sqlParameter.Value != null && sqlParameter.Value is int)
					{
						num = (int)sqlParameter.Value;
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

		/// <summary>Implements the initialization procedures required for a Microsoft SQL Server personalization provider. This method is not intended to be used directly from your code.</summary>
		/// <param name="name">The application name as it appears in the configuration file.</param>
		/// <param name="configSettings">The configuration settings for the application.</param>
		/// <exception cref="T:System.Configuration.Provider.ProviderException">No connection string is configured for the provider.- or -The connection string for the provider cannot be found.- or -There are additional attributes on the provider's <see langword="&lt;add&gt;" /> element beyond those described in the configuration settings.- or - The length of the application name is greater than 256 characters.- or -The application domain hosting the application is running at a trust level below <see cref="F:System.Web.AspNetHostingPermissionLevel.Medium" /> trust.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="configSettings" /> is <see langword="null" />.</exception>
		// Token: 0x06004664 RID: 18020 RVA: 0x000E8214 File Offset: 0x000E6414
		public override void Initialize(string name, NameValueCollection configSettings)
		{
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			if (configSettings == null)
			{
				throw new ArgumentNullException("configSettings");
			}
			if (string.IsNullOrEmpty(name))
			{
				name = "SqlPersonalizationProvider";
			}
			if (string.IsNullOrEmpty(configSettings["description"]))
			{
				configSettings.Remove("description");
				configSettings.Add("description", SR.GetString("SqlPersonalizationProvider_Description"));
			}
			base.Initialize(name, configSettings);
			this._SchemaVersionCheck = 0;
			this._applicationName = configSettings["applicationName"];
			if (this._applicationName != null)
			{
				configSettings.Remove("applicationName");
				if (this._applicationName.Length > 256)
				{
					throw new ProviderException(SR.GetString("PersonalizationProvider_ApplicationNameExceedMaxLength", new object[] { 256.ToString(CultureInfo.CurrentCulture) }));
				}
			}
			string text = configSettings["connectionStringName"];
			if (string.IsNullOrEmpty(text))
			{
				throw new ProviderException(SR.GetString("PersonalizationProvider_NoConnection"));
			}
			configSettings.Remove("connectionStringName");
			string connectionString = SqlConnectionHelper.GetConnectionString(text, true, true);
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ProviderException(SR.GetString("PersonalizationProvider_BadConnection", new object[] { text }));
			}
			this._connectionString = connectionString;
			this._commandTimeout = SecUtility.GetIntValue(configSettings, "commandTimeout", -1, true, 0);
			configSettings.Remove("commandTimeout");
			if (configSettings.Count > 0)
			{
				string key = configSettings.GetKey(0);
				throw new ProviderException(SR.GetString("PersonalizationProvider_UnknownProp", new object[] { key, name }));
			}
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x000E83A0 File Offset: 0x000E65A0
		private void CheckSchemaVersion(SqlConnection connection)
		{
			string[] array = new string[] { "Personalization" };
			string text = "1";
			SecUtility.CheckSchemaVersion(this, connection, array, text, ref this._SchemaVersionCheck);
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x000E83D4 File Offset: 0x000E65D4
		private byte[] LoadPersonalizationBlob(SqlConnection connection, string path, string userName)
		{
			SqlCommand sqlCommand;
			if (userName != null)
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationPerUser_GetPageSettings", connection);
			}
			else
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAllUsers_GetPageSettings", connection);
			}
			this.SetCommandTypeAndTimeout(sqlCommand);
			sqlCommand.Parameters.Add(this.CreateParameter("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
			sqlCommand.Parameters.Add(this.CreateParameter("@Path", SqlDbType.NVarChar, path));
			if (userName != null)
			{
				sqlCommand.Parameters.Add(this.CreateParameter("@UserName", SqlDbType.NVarChar, userName));
				sqlCommand.Parameters.Add(this.CreateParameter("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
			}
			SqlDataReader sqlDataReader = null;
			try
			{
				sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.SingleRow);
				if (sqlDataReader.Read())
				{
					int num = (int)sqlDataReader.GetBytes(0, 0L, null, 0, 0);
					byte[] array = new byte[num];
					sqlDataReader.GetBytes(0, 0L, array, 0, num);
					return array;
				}
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
			}
			return null;
		}

		/// <summary>Loads personalization data from the underlying data store, based on the specified parameters.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">The path for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope to be used as the retrieval key.</param>
		/// <param name="userName">The user name for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to be used as the retrieval key.</param>
		/// <param name="sharedDataBlob">The returned data for the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope.</param>
		/// <param name="userDataBlob">The returned data for the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope.</param>
		// Token: 0x06004667 RID: 18023 RVA: 0x000E84D8 File Offset: 0x000E66D8
		protected override void LoadPersonalizationBlobs(WebPartManager webPartManager, string path, string userName, ref byte[] sharedDataBlob, ref byte[] userDataBlob)
		{
			sharedDataBlob = null;
			userDataBlob = null;
			SqlConnectionHolder sqlConnectionHolder = null;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					sharedDataBlob = this.LoadPersonalizationBlob(connection, path, null);
					if (!string.IsNullOrEmpty(userName))
					{
						userDataBlob = this.LoadPersonalizationBlob(connection, path, userName);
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

		// Token: 0x06004668 RID: 18024 RVA: 0x000E8558 File Offset: 0x000E6758
		private void ResetPersonalizationState(SqlConnection connection, string path, string userName)
		{
			SqlCommand sqlCommand;
			if (userName != null)
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationPerUser_ResetPageSettings", connection);
			}
			else
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAllUsers_ResetPageSettings", connection);
			}
			this.SetCommandTypeAndTimeout(sqlCommand);
			sqlCommand.Parameters.Add(this.CreateParameter("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
			sqlCommand.Parameters.Add(this.CreateParameter("@Path", SqlDbType.NVarChar, path));
			if (userName != null)
			{
				sqlCommand.Parameters.Add(this.CreateParameter("@UserName", SqlDbType.NVarChar, userName));
				sqlCommand.Parameters.Add(this.CreateParameter("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
			}
			sqlCommand.ExecuteNonQuery();
		}

		/// <summary>Deletes personalization data from the underlying data store. </summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">The path for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope to be used as the retrieval key.</param>
		/// <param name="userName">The user name for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to be used as the retrieval key.</param>
		// Token: 0x06004669 RID: 18025 RVA: 0x000E8608 File Offset: 0x000E6808
		protected override void ResetPersonalizationBlob(WebPartManager webPartManager, string path, string userName)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					this.ResetPersonalizationState(connection, path, userName);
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

		// Token: 0x0600466A RID: 18026 RVA: 0x000E8668 File Offset: 0x000E6868
		private int ResetAllState(PersonalizationScope scope)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			int num = 0;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					SqlConnection connection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(connection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_DeleteAllState", connection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("AllUsersScope", SqlDbType.Bit));
					sqlParameter.Value = scope == PersonalizationScope.Shared;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					sqlParameter = parameters.Add(new SqlParameter("Count", SqlDbType.Int));
					sqlParameter.Direction = ParameterDirection.Output;
					sqlCommand.ExecuteNonQuery();
					sqlParameter = sqlCommand.Parameters[2];
					if (sqlParameter != null && sqlParameter.Value != null && sqlParameter.Value is int)
					{
						num = (int)sqlParameter.Value;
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

		// Token: 0x0600466B RID: 18027 RVA: 0x000E876C File Offset: 0x000E696C
		private int ResetSharedState(string[] paths)
		{
			int num = 0;
			if (paths == null)
			{
				num = this.ResetAllState(PersonalizationScope.Shared);
			}
			else
			{
				SqlConnectionHolder sqlConnectionHolder = null;
				SqlConnection sqlConnection = null;
				try
				{
					bool flag = false;
					try
					{
						sqlConnectionHolder = this.GetConnectionHolder();
						sqlConnection = sqlConnectionHolder.Connection;
						this.CheckSchemaVersion(sqlConnection);
						SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_ResetSharedState", sqlConnection);
						this.SetCommandTypeAndTimeout(sqlCommand);
						SqlParameterCollection parameters = sqlCommand.Parameters;
						SqlParameter sqlParameter = parameters.Add(new SqlParameter("Count", SqlDbType.Int));
						sqlParameter.Direction = ParameterDirection.Output;
						parameters.AddWithValue("ApplicationName", this.ApplicationName);
						sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
						foreach (string text in paths)
						{
							if (!flag && paths.Length > 1)
							{
								new SqlCommand("BEGIN TRANSACTION", sqlConnection).ExecuteNonQuery();
								flag = true;
							}
							sqlParameter.Value = text;
							sqlCommand.ExecuteNonQuery();
							SqlParameter sqlParameter2 = sqlCommand.Parameters[0];
							if (sqlParameter2 != null && sqlParameter2.Value != null && sqlParameter2.Value is int)
							{
								num += (int)sqlParameter2.Value;
							}
						}
						if (flag)
						{
							new SqlCommand("COMMIT TRANSACTION", sqlConnection).ExecuteNonQuery();
							flag = false;
						}
					}
					catch
					{
						if (flag)
						{
							new SqlCommand("ROLLBACK TRANSACTION", sqlConnection).ExecuteNonQuery();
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
			}
			return num;
		}

		/// <summary>Deletes user personalization data from the underlying data store, based on the specified parameters.</summary>
		/// <param name="path">The path of the personalization data to be deleted. This value can be <see langword="null" /> but cannot be an empty string ("").</param>
		/// <param name="userInactiveSinceDate">The date indicating the last activity.</param>
		/// <returns>The count of rows deleted from the underlying data store.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an empty string.- or -The path is greater than 256 characters in length.</exception>
		// Token: 0x0600466C RID: 18028 RVA: 0x000E8918 File Offset: 0x000E6B18
		public override int ResetUserState(string path, DateTime userInactiveSinceDate)
		{
			path = StringUtil.CheckAndTrimString(path, "path", false, 256);
			string[] array;
			if (path != null)
			{
				(array = new string[1])[0] = path;
			}
			else
			{
				array = null;
			}
			string[] array2 = array;
			return this.ResetUserState(SqlPersonalizationProvider.ResetUserStateMode.PerInactiveDate, userInactiveSinceDate, array2, null);
		}

		/// <summary>Deletes personalization state information from the underlying data store, based on the specified parameters.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the personalization information to be queried. This value cannot be <see langword="null" />.</param>
		/// <param name="paths">The paths for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.Shared" /> scope to be deleted.</param>
		/// <param name="usernames">The user names for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to be deleted.</param>
		/// <returns>The number of rows deleted.</returns>
		/// <exception cref="T:System.ArgumentException">Either the <paramref name="paths" /> or the <paramref name="usernames" /> parameter is an empty array.- or - The <paramref name="paths" /> and <paramref name="usernames" /> parameters contained within the respective arrays do not meet the validation rules.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The<paramref name=" scope" /> specified is not a member of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration.</exception>
		// Token: 0x0600466D RID: 18029 RVA: 0x000E8954 File Offset: 0x000E6B54
		public override int ResetState(PersonalizationScope scope, string[] paths, string[] usernames)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			paths = PersonalizationProviderHelper.CheckAndTrimNonEmptyStringEntries(paths, "paths", false, false, 256);
			usernames = PersonalizationProviderHelper.CheckAndTrimNonEmptyStringEntries(usernames, "usernames", false, true, 256);
			if (scope == PersonalizationScope.Shared)
			{
				PersonalizationProviderHelper.CheckUsernamesInSharedScope(usernames);
				return this.ResetSharedState(paths);
			}
			PersonalizationProviderHelper.CheckOnlyOnePathWithUsers(paths, usernames);
			return this.ResetUserState(paths, usernames);
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x000E89B0 File Offset: 0x000E6BB0
		private int ResetUserState(string[] paths, string[] usernames)
		{
			bool flag = paths != null && paths.Length != 0;
			bool flag2 = usernames != null && usernames.Length != 0;
			int num;
			if (!flag && !flag2)
			{
				num = this.ResetAllState(PersonalizationScope.User);
			}
			else if (!flag2)
			{
				num = this.ResetUserState(SqlPersonalizationProvider.ResetUserStateMode.PerPaths, PersonalizationAdministration.DefaultInactiveSinceDate, paths, usernames);
			}
			else
			{
				num = this.ResetUserState(SqlPersonalizationProvider.ResetUserStateMode.PerUsers, PersonalizationAdministration.DefaultInactiveSinceDate, paths, usernames);
			}
			return num;
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x000E8A0C File Offset: 0x000E6C0C
		private int ResetUserState(SqlPersonalizationProvider.ResetUserStateMode mode, DateTime userInactiveSinceDate, string[] paths, string[] usernames)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			SqlConnection sqlConnection = null;
			int num = 0;
			try
			{
				bool flag = false;
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					sqlConnection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(sqlConnection);
					SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAdministration_ResetUserState", sqlConnection);
					this.SetCommandTypeAndTimeout(sqlCommand);
					SqlParameterCollection parameters = sqlCommand.Parameters;
					SqlParameter sqlParameter = parameters.Add(new SqlParameter("Count", SqlDbType.Int));
					sqlParameter.Direction = ParameterDirection.Output;
					parameters.AddWithValue("ApplicationName", this.ApplicationName);
					string text = ((paths != null && paths.Length != 0) ? paths[0] : null);
					if (mode == SqlPersonalizationProvider.ResetUserStateMode.PerInactiveDate)
					{
						if (userInactiveSinceDate != PersonalizationAdministration.DefaultInactiveSinceDate)
						{
							sqlParameter = parameters.Add("InactiveSinceDate", SqlDbType.DateTime);
							sqlParameter.Value = userInactiveSinceDate.ToUniversalTime();
						}
						if (text != null)
						{
							parameters.AddWithValue("Path", text);
						}
						sqlCommand.ExecuteNonQuery();
						SqlParameter sqlParameter2 = sqlCommand.Parameters[0];
						if (sqlParameter2 != null && sqlParameter2.Value != null && sqlParameter2.Value is int)
						{
							num = (int)sqlParameter2.Value;
						}
					}
					else if (mode == SqlPersonalizationProvider.ResetUserStateMode.PerPaths)
					{
						sqlParameter = parameters.Add("Path", SqlDbType.NVarChar);
						foreach (string text2 in paths)
						{
							if (!flag && paths.Length > 1)
							{
								new SqlCommand("BEGIN TRANSACTION", sqlConnection).ExecuteNonQuery();
								flag = true;
							}
							sqlParameter.Value = text2;
							sqlCommand.ExecuteNonQuery();
							SqlParameter sqlParameter3 = sqlCommand.Parameters[0];
							if (sqlParameter3 != null && sqlParameter3.Value != null && sqlParameter3.Value is int)
							{
								num += (int)sqlParameter3.Value;
							}
						}
					}
					else
					{
						if (text != null)
						{
							parameters.AddWithValue("Path", text);
						}
						sqlParameter = parameters.Add("UserName", SqlDbType.NVarChar);
						foreach (string text3 in usernames)
						{
							if (!flag && usernames.Length > 1)
							{
								new SqlCommand("BEGIN TRANSACTION", sqlConnection).ExecuteNonQuery();
								flag = true;
							}
							sqlParameter.Value = text3;
							sqlCommand.ExecuteNonQuery();
							SqlParameter sqlParameter4 = sqlCommand.Parameters[0];
							if (sqlParameter4 != null && sqlParameter4.Value != null && sqlParameter4.Value is int)
							{
								num += (int)sqlParameter4.Value;
							}
						}
					}
					if (flag)
					{
						new SqlCommand("COMMIT TRANSACTION", sqlConnection).ExecuteNonQuery();
						flag = false;
					}
				}
				catch
				{
					if (flag)
					{
						new SqlCommand("ROLLBACK TRANSACTION", sqlConnection).ExecuteNonQuery();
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

		// Token: 0x06004670 RID: 18032 RVA: 0x000E8D00 File Offset: 0x000E6F00
		private void SavePersonalizationState(SqlConnection connection, string path, string userName, byte[] state)
		{
			SqlCommand sqlCommand;
			if (userName != null)
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationPerUser_SetPageSettings", connection);
			}
			else
			{
				sqlCommand = new SqlCommand("dbo.aspnet_PersonalizationAllUsers_SetPageSettings", connection);
			}
			this.SetCommandTypeAndTimeout(sqlCommand);
			sqlCommand.Parameters.Add(this.CreateParameter("@ApplicationName", SqlDbType.NVarChar, this.ApplicationName));
			sqlCommand.Parameters.Add(this.CreateParameter("@Path", SqlDbType.NVarChar, path));
			sqlCommand.Parameters.Add(this.CreateParameter("@PageSettings", SqlDbType.Image, state));
			sqlCommand.Parameters.Add(this.CreateParameter("@CurrentTimeUtc", SqlDbType.DateTime, DateTime.UtcNow));
			if (userName != null)
			{
				sqlCommand.Parameters.Add(this.CreateParameter("@UserName", SqlDbType.NVarChar, userName));
			}
			sqlCommand.ExecuteNonQuery();
		}

		/// <summary>Saves raw personalization data to the underlying Microsoft SQL Server database.</summary>
		/// <param name="webPartManager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> managing the personalization data.</param>
		/// <param name="path">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the personalization information to be saved. This value cannot be <see langword="null" />.</param>
		/// <param name="userName">The user name for personalization information in the <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope to be used as the key.</param>
		/// <param name="dataBlob">The byte array of data to be saved.</param>
		// Token: 0x06004671 RID: 18033 RVA: 0x000E8DCC File Offset: 0x000E6FCC
		protected override void SavePersonalizationBlob(WebPartManager webPartManager, string path, string userName, byte[] dataBlob)
		{
			SqlConnectionHolder sqlConnectionHolder = null;
			SqlConnection sqlConnection = null;
			try
			{
				try
				{
					sqlConnectionHolder = this.GetConnectionHolder();
					sqlConnection = sqlConnectionHolder.Connection;
					this.CheckSchemaVersion(sqlConnection);
					this.SavePersonalizationState(sqlConnection, path, userName, dataBlob);
				}
				catch (SqlException ex)
				{
					if (userName == null || (ex.Number != 2627 && ex.Number != 2601 && ex.Number != 2512))
					{
						throw;
					}
					this.SavePersonalizationState(sqlConnection, path, userName, dataBlob);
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

		// Token: 0x06004672 RID: 18034 RVA: 0x000E8E78 File Offset: 0x000E7078
		private void SetCommandTypeAndTimeout(SqlCommand command)
		{
			command.CommandType = CommandType.StoredProcedure;
			if (this._commandTimeout != -1)
			{
				command.CommandTimeout = this._commandTimeout;
			}
		}

		// Token: 0x0400269B RID: 9883
		private const int maxStringLength = 256;

		// Token: 0x0400269C RID: 9884
		private string _applicationName;

		// Token: 0x0400269D RID: 9885
		private int _commandTimeout;

		// Token: 0x0400269E RID: 9886
		private string _connectionString;

		// Token: 0x0400269F RID: 9887
		private int _SchemaVersionCheck;

		// Token: 0x020009F1 RID: 2545
		private enum ResetUserStateMode
		{
			// Token: 0x04003A22 RID: 14882
			PerInactiveDate,
			// Token: 0x04003A23 RID: 14883
			PerPaths,
			// Token: 0x04003A24 RID: 14884
			PerUsers
		}
	}
}
