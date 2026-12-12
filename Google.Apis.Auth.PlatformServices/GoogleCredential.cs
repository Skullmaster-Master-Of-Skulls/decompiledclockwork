using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Http;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Credential for authorizing calls using OAuth 2.0.
	/// It is a convenience wrapper that allows handling of different types of 
	/// credentials (like <see cref="T:Google.Apis.Auth.OAuth2.ServiceAccountCredential" />, <see cref="T:Google.Apis.Auth.OAuth2.ComputeCredential" />
	/// or <see cref="T:Google.Apis.Auth.OAuth2.UserCredential" />) in a unified way.
	/// <para>
	/// See <see cref="M:Google.Apis.Auth.OAuth2.GoogleCredential.GetApplicationDefaultAsync" /> for the credential retrieval logic.
	/// </para>
	/// </summary>
	// Token: 0x02000004 RID: 4
	public class GoogleCredential : ICredential, IConfigurableHttpClientInitializer, ITokenAccess
	{
		/// <summary>Creates a new <c>GoogleCredential</c>.</summary>
		// Token: 0x06000014 RID: 20 RVA: 0x000024B3 File Offset: 0x000006B3
		internal GoogleCredential(ICredential credential)
		{
			this.credential = credential;
		}

		/// <summary>
		/// <para>Returns the Application Default Credentials which are ambient credentials that identify and authorize
		/// the whole application.</para>
		/// <para>The ambient credentials are determined as following order:</para>
		/// <list type="number">
		/// <item>
		/// <description>
		/// The environment variable GOOGLE_APPLICATION_CREDENTIALS is checked. If this variable is specified, it
		/// should point to a file that defines the credentials. The simplest way to get a credential for this purpose
		/// is to create a service account using the
		/// <a href="https://console.developers.google.com">Google Developers Console</a> in the section APIs &amp;
		/// Auth, in the sub-section Credentials. Create a service account or choose an existing one and select
		/// Generate new JSON key. Set the environment variable to the path of the JSON file downloaded.
		/// </description>
		/// </item>
		/// <item>
		/// <description>
		/// If you have installed the Google Cloud SDK on your machine and have run the command
		/// <a href="https://cloud.google.com/sdk/gcloud/reference/auth/login">GCloud Auth Login</a>, your identity can
		/// be used as a proxy to test code calling APIs from that machine.
		/// </description>
		/// </item>
		/// <item>
		/// <description>
		/// If you are running in Google Compute Engine production, the built-in service account associated with the
		/// virtual machine instance will be used.
		/// </description>
		/// </item>
		/// <item>
		/// <description>
		/// If all previous steps have failed, <c>InvalidOperationException</c> is thrown.
		/// </description>
		/// </item>
		/// </list>
		/// </summary>
		// Token: 0x06000015 RID: 21 RVA: 0x000024C2 File Offset: 0x000006C2
		public static Task<GoogleCredential> GetApplicationDefaultAsync()
		{
			return GoogleCredential.defaultCredentialProvider.GetDefaultCredentialAsync();
		}

		/// <summary>
		/// Loads credential from stream containing JSON credential data.
		/// <para>
		/// The stream can contain a Service Account key file in JSON format from the Google Developers
		/// Console or a stored user credential using the format supported by the Cloud SDK.
		/// </para>
		/// </summary>
		// Token: 0x06000016 RID: 22 RVA: 0x000024CE File Offset: 0x000006CE
		public static GoogleCredential FromStream(Stream stream)
		{
			return GoogleCredential.defaultCredentialProvider.CreateDefaultCredentialFromStream(stream);
		}

		/// <summary>
		/// Loads credential from a string containing JSON credential data.
		/// <para>
		/// The string can contain a Service Account key file in JSON format from the Google Developers
		/// Console or a stored user credential using the format supported by the Cloud SDK.
		/// </para>
		/// </summary>
		// Token: 0x06000017 RID: 23 RVA: 0x000024DB File Offset: 0x000006DB
		public static GoogleCredential FromJson(string json)
		{
			return GoogleCredential.defaultCredentialProvider.CreateDefaultCredentialFromJson(json);
		}

		/// <summary>
		/// <para>Returns <c>true</c> only if this credential type has no scopes by default and requires
		/// a call to <see cref="o:CreateScoped" /> before use.</para>
		///
		/// <para>Credentials need to have scopes in them before they can be used to access Google services.
		/// Some Credential types have scopes built-in, and some don't. This property indicates whether
		/// the Credential type has scopes built-in.</para>
		///
		/// <list type="number">
		/// <item>
		/// <description>
		/// <see cref="T:Google.Apis.Auth.OAuth2.ComputeCredential" /> has scopes built-in. Nothing additional is required.
		/// </description>
		/// </item>
		/// <item>
		/// <description>
		/// <see cref="T:Google.Apis.Auth.OAuth2.UserCredential" /> has scopes built-in, as they were obtained during the consent
		/// screen. Nothing additional is required.</description>
		/// </item>
		/// <item>
		/// <description>
		/// <see cref="T:Google.Apis.Auth.OAuth2.ServiceAccountCredential" /> does not have scopes built-in by default. Caller should
		/// invoke <see cref="o:CreateScoped" /> to add scopes to the credential.
		/// </description>
		/// </item>
		/// </list>
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000024E8 File Offset: 0x000006E8
		public virtual bool IsCreateScopedRequired
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// If the credential supports scopes, creates a copy with the specified scopes. Otherwise, it returns the same
		/// instance.
		/// </summary>
		// Token: 0x06000019 RID: 25 RVA: 0x000024EB File Offset: 0x000006EB
		public virtual GoogleCredential CreateScoped(IEnumerable<string> scopes)
		{
			return this;
		}

		/// <summary>
		/// If the credential supports scopes, creates a copy with the specified scopes. Otherwise, it returns the same
		/// instance.
		/// </summary>
		// Token: 0x0600001A RID: 26 RVA: 0x000024EE File Offset: 0x000006EE
		public GoogleCredential CreateScoped(params string[] scopes)
		{
			return this.CreateScoped(scopes);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000024F7 File Offset: 0x000006F7
		void IConfigurableHttpClientInitializer.Initialize(ConfigurableHttpClient httpClient)
		{
			this.credential.Initialize(httpClient);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002505 File Offset: 0x00000705
		Task<string> ITokenAccess.GetAccessTokenForRequestAsync(string authUri, CancellationToken cancellationToken)
		{
			return this.credential.GetAccessTokenForRequestAsync(authUri, cancellationToken);
		}

		/// <summary>
		/// Gets the underlying credential instance being wrapped.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002514 File Offset: 0x00000714
		public ICredential UnderlyingCredential
		{
			get
			{
				return this.credential;
			}
		}

		/// <summary>Creates a <c>GoogleCredential</c> wrapping a <see cref="T:Google.Apis.Auth.OAuth2.ServiceAccountCredential" />.</summary>
		// Token: 0x0600001E RID: 30 RVA: 0x0000251C File Offset: 0x0000071C
		internal static GoogleCredential FromCredential(ServiceAccountCredential credential)
		{
			return new GoogleCredential.ServiceAccountGoogleCredential(credential);
		}

		/// <summary>Provider implements the logic for creating the application default credential.</summary>
		// Token: 0x0400000C RID: 12
		private static DefaultCredentialProvider defaultCredentialProvider = new DefaultCredentialProvider();

		/// <summary>The underlying credential being wrapped by this object.</summary>
		// Token: 0x0400000D RID: 13
		protected readonly ICredential credential;

		/// <summary>
		/// Wraps <c>ServiceAccountCredential</c> as <c>GoogleCredential</c>.
		/// We need this subclass because wrapping <c>ServiceAccountCredential</c> (unlike other wrapped credential
		/// types) requires special handling for <c>IsCreateScopedRequired</c> and <c>CreateScoped</c> members.
		/// </summary>
		// Token: 0x0200000B RID: 11
		internal class ServiceAccountGoogleCredential : GoogleCredential
		{
			// Token: 0x0600004A RID: 74 RVA: 0x000030D2 File Offset: 0x000012D2
			public ServiceAccountGoogleCredential(ServiceAccountCredential credential)
				: base(credential)
			{
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600004B RID: 75 RVA: 0x000030DB File Offset: 0x000012DB
			public override bool IsCreateScopedRequired
			{
				get
				{
					return !(this.credential as ServiceAccountCredential).HasScopes;
				}
			}

			// Token: 0x0600004C RID: 76 RVA: 0x000030F0 File Offset: 0x000012F0
			public override GoogleCredential CreateScoped(IEnumerable<string> scopes)
			{
				ServiceAccountCredential serviceAccountCredential = this.credential as ServiceAccountCredential;
				return new GoogleCredential.ServiceAccountGoogleCredential(new ServiceAccountCredential(new ServiceAccountCredential.Initializer(serviceAccountCredential.Id)
				{
					User = serviceAccountCredential.User,
					Key = serviceAccountCredential.Key,
					Scopes = scopes
				}));
			}
		}
	}
}
