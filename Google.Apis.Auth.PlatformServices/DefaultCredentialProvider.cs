using System;
using System.IO;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Json;
using Google.Apis.Logging;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Provides the Application Default Credential from the environment. 
	/// An instance of this class represents the per-process state used to get and cache 
	/// the credential and allows overriding the state and environment for testing purposes.
	/// </summary>
	// Token: 0x02000003 RID: 3
	internal class DefaultCredentialProvider
	{
		/// <summary>Constructs a new default credential provider.</summary>
		// Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public DefaultCredentialProvider()
		{
			this.cachedCredentialTask = new Lazy<Task<GoogleCredential>>(new Func<Task<GoogleCredential>>(this.CreateDefaultCredentialAsync));
		}

		/// <summary>
		/// Returns the Application Default Credentials. Subsequent invocations return cached value from
		/// first invocation.
		/// See <see cref="M:Google.Apis.Auth.OAuth2.GoogleCredential.GetApplicationDefaultAsync" /> for details.
		/// </summary>
		// Token: 0x06000008 RID: 8 RVA: 0x000021A7 File Offset: 0x000003A7
		public Task<GoogleCredential> GetDefaultCredentialAsync()
		{
			return this.cachedCredentialTask.Value;
		}

		/// <summary>Creates a new default credential.</summary>
		// Token: 0x06000009 RID: 9 RVA: 0x000021B4 File Offset: 0x000003B4
		private async Task<GoogleCredential> CreateDefaultCredentialAsync()
		{
			string text = this.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					return this.CreateDefaultCredentialFromFile(text);
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(string.Format("Error reading credential file from location {0}: {1}\nPlease check the value of the Environment Variable {2}", text, ex.Message, "GOOGLE_APPLICATION_CREDENTIALS"));
				}
			}
			text = this.GetWellKnownCredentialFilePath();
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					return this.CreateDefaultCredentialFromFile(text);
				}
				catch (FileNotFoundException)
				{
					DefaultCredentialProvider.Logger.Debug("Well-known credential file {0} not found.", new object[] { text });
				}
				catch (DirectoryNotFoundException)
				{
					DefaultCredentialProvider.Logger.Debug("Well-known credential file {0} not found.", new object[] { text });
				}
				catch (Exception ex2)
				{
					throw new InvalidOperationException(string.Format("Error reading credential file from location {0}: {1}\nPlease rerun 'gcloud auth login' to regenerate credentials file.", text, ex2.Message));
				}
			}
			DefaultCredentialProvider.Logger.Debug("Checking whether the application is running on ComputeEngine.", new object[0]);
			if (!(await ComputeCredential.IsRunningOnComputeEngine().ConfigureAwait(false)))
			{
				throw new InvalidOperationException(string.Format("The Application Default Credentials are not available. They are available if running in Google Compute Engine. Otherwise, the environment variable {0} must be defined pointing to a file defining the credentials. See {1} for more information.", "GOOGLE_APPLICATION_CREDENTIALS", "https://developers.google.com/accounts/docs/application-default-credentials"));
			}
			DefaultCredentialProvider.Logger.Debug("ComputeEngine check passed. Using ComputeEngine Credentials.", new object[0]);
			return new GoogleCredential(new ComputeCredential());
		}

		/// <summary>Creates a default credential from a JSON file.</summary>
		// Token: 0x0600000A RID: 10 RVA: 0x000021FC File Offset: 0x000003FC
		private GoogleCredential CreateDefaultCredentialFromFile(string credentialPath)
		{
			DefaultCredentialProvider.Logger.Debug("Loading Credential from file {0}", new object[] { credentialPath });
			GoogleCredential googleCredential;
			using (Stream stream = this.GetStream(credentialPath))
			{
				googleCredential = this.CreateDefaultCredentialFromStream(stream);
			}
			return googleCredential;
		}

		/// <summary>Creates a default credential from a stream that contains JSON credential data.</summary>
		// Token: 0x0600000B RID: 11 RVA: 0x00002250 File Offset: 0x00000450
		internal GoogleCredential CreateDefaultCredentialFromStream(Stream stream)
		{
			JsonCredentialParameters jsonCredentialParameters;
			try
			{
				jsonCredentialParameters = NewtonsoftJsonSerializer.Instance.Deserialize<JsonCredentialParameters>(stream);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Error deserializing JSON credential data.", ex);
			}
			return DefaultCredentialProvider.CreateDefaultCredentialFromParameters(jsonCredentialParameters);
		}

		/// <summary>Creates a default credential from a string that contains JSON credential data.</summary>
		// Token: 0x0600000C RID: 12 RVA: 0x00002290 File Offset: 0x00000490
		internal GoogleCredential CreateDefaultCredentialFromJson(string json)
		{
			JsonCredentialParameters jsonCredentialParameters;
			try
			{
				jsonCredentialParameters = NewtonsoftJsonSerializer.Instance.Deserialize<JsonCredentialParameters>(json);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Error deserializing JSON credential data.", ex);
			}
			return DefaultCredentialProvider.CreateDefaultCredentialFromParameters(jsonCredentialParameters);
		}

		/// <summary>Creates a default credential from JSON data.</summary>
		// Token: 0x0600000D RID: 13 RVA: 0x000022D0 File Offset: 0x000004D0
		private static GoogleCredential CreateDefaultCredentialFromParameters(JsonCredentialParameters credentialParameters)
		{
			string type = credentialParameters.Type;
			if (type == "authorized_user")
			{
				return new GoogleCredential(DefaultCredentialProvider.CreateUserCredentialFromParameters(credentialParameters));
			}
			if (!(type == "service_account"))
			{
				throw new InvalidOperationException(string.Format("Error creating credential from JSON. Unrecognized credential type {0}.", credentialParameters.Type));
			}
			return GoogleCredential.FromCredential(DefaultCredentialProvider.CreateServiceAccountCredentialFromParameters(credentialParameters));
		}

		/// <summary>Creates a user credential from JSON data.</summary>
		// Token: 0x0600000E RID: 14 RVA: 0x00002330 File Offset: 0x00000530
		private static UserCredential CreateUserCredentialFromParameters(JsonCredentialParameters credentialParameters)
		{
			if (credentialParameters.Type != "authorized_user" || string.IsNullOrEmpty(credentialParameters.ClientId) || string.IsNullOrEmpty(credentialParameters.ClientSecret))
			{
				throw new InvalidOperationException("JSON data does not represent a valid user credential.");
			}
			TokenResponse tokenResponse = new TokenResponse
			{
				RefreshToken = credentialParameters.RefreshToken
			};
			return new UserCredential(new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
			{
				ClientSecrets = new ClientSecrets
				{
					ClientId = credentialParameters.ClientId,
					ClientSecret = credentialParameters.ClientSecret
				}
			}), "ApplicationDefaultCredentials", tokenResponse);
		}

		/// <summary>Creates a <see cref="T:Google.Apis.Auth.OAuth2.ServiceAccountCredential" /> from JSON data.</summary>
		// Token: 0x0600000F RID: 15 RVA: 0x000023C0 File Offset: 0x000005C0
		private static ServiceAccountCredential CreateServiceAccountCredentialFromParameters(JsonCredentialParameters credentialParameters)
		{
			if (credentialParameters.Type != "service_account" || string.IsNullOrEmpty(credentialParameters.ClientEmail) || string.IsNullOrEmpty(credentialParameters.PrivateKey))
			{
				throw new InvalidOperationException("JSON data does not represent a valid service account credential.");
			}
			return new ServiceAccountCredential(new ServiceAccountCredential.Initializer(credentialParameters.ClientEmail).FromPrivateKey(credentialParameters.PrivateKey));
		}

		/// <summary> 
		/// Returns platform-specific well known credential file path. This file is created by 
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">gcloud auth login</a>
		/// </summary>
		// Token: 0x06000010 RID: 16 RVA: 0x00002420 File Offset: 0x00000620
		private string GetWellKnownCredentialFilePath()
		{
			string environmentVariable = this.GetEnvironmentVariable("APPDATA");
			if (environmentVariable != null)
			{
				return Path.Combine(environmentVariable, "gcloud", "application_default_credentials.json");
			}
			string environmentVariable2 = this.GetEnvironmentVariable("HOME");
			if (environmentVariable2 != null)
			{
				return Path.Combine(environmentVariable2, DefaultCredentialProvider.CloudSDKConfigDirectoryUnix, "application_default_credentials.json");
			}
			return Path.Combine("gcloud", "application_default_credentials.json");
		}

		/// <summary>
		/// Gets the environment variable. 
		/// This method is protected so it could be overriden for testing purposes only.
		/// </summary>
		// Token: 0x06000011 RID: 17 RVA: 0x0000247C File Offset: 0x0000067C
		protected virtual string GetEnvironmentVariable(string variableName)
		{
			return Environment.GetEnvironmentVariable(variableName);
		}

		/// <summary>
		/// Opens file as a stream.
		/// This method is protected so it could be overriden for testing purposes only.
		/// </summary>
		// Token: 0x06000012 RID: 18 RVA: 0x00002484 File Offset: 0x00000684
		protected virtual Stream GetStream(string filePath)
		{
			return new FileStream(filePath, FileMode.Open, FileAccess.Read);
		}

		// Token: 0x04000003 RID: 3
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<DefaultCredentialProvider>();

		/// <summary>
		/// Environment variable override which stores the default application credentials file path.
		/// </summary>
		// Token: 0x04000004 RID: 4
		public const string CredentialEnvironmentVariable = "GOOGLE_APPLICATION_CREDENTIALS";

		/// <summary>Well known file which stores the default application credentials.</summary>
		// Token: 0x04000005 RID: 5
		private const string WellKnownCredentialsFile = "application_default_credentials.json";

		/// <summary>Environment variable which contains the Application Data settings.</summary>
		// Token: 0x04000006 RID: 6
		private const string AppdataEnvironmentVariable = "APPDATA";

		/// <summary>Environment variable which contains the location of home directory on UNIX systems.</summary>
		// Token: 0x04000007 RID: 7
		private const string HomeEnvironmentVariable = "HOME";

		/// <summary>GCloud configuration directory in Windows, relative to %APPDATA%.</summary>
		// Token: 0x04000008 RID: 8
		private const string CloudSDKConfigDirectoryWindows = "gcloud";

		/// <summary>Help link to the application default credentials feature.</summary>
		// Token: 0x04000009 RID: 9
		private const string HelpPermalink = "https://developers.google.com/accounts/docs/application-default-credentials";

		/// <summary>GCloud configuration directory on Linux/Mac, relative to $HOME.</summary>
		// Token: 0x0400000A RID: 10
		private static readonly string CloudSDKConfigDirectoryUnix = Path.Combine(".config", "gcloud");

		/// <summary>Caches result from first call to <c>GetApplicationDefaultCredentialAsync</c> </summary>
		// Token: 0x0400000B RID: 11
		private readonly Lazy<Task<GoogleCredential>> cachedCredentialTask;
	}
}
