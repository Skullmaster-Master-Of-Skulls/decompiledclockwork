using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Json;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Google OAuth 2.0 credential for accessing protected resources using an access token. The Google OAuth 2.0 
	/// Authorization Server supports server-to-server interactions such as those between a web application and Google
	/// Cloud Storage. The requesting application has to prove its own identity to gain access to an API, and an 
	/// end-user doesn't have to be involved. 
	/// <para>
	/// Take a look in https://developers.google.com/accounts/docs/OAuth2ServiceAccount for more details.
	/// </para>
	/// <para>
	/// Since version 1.9.3, service account credential also supports JSON Web Token access token scenario.
	/// In this scenario, instead of sending a signed JWT claim to a token server and exchanging it for 
	/// an access token, a locally signed JWT claim bound to an appropriate URI is used as an access token
	/// directly.
	/// See <see cref="M:Google.Apis.Auth.OAuth2.ServiceAccountCredential.GetAccessTokenForRequestAsync(System.String,System.Threading.CancellationToken)" /> for explanation when JWT access token
	/// is used and when regular OAuth2 token is used.
	/// </para>
	/// </summary>
	// Token: 0x02000009 RID: 9
	public class ServiceAccountCredential : ServiceCredential
	{
		/// <summary>Gets the service account ID (typically an e-mail address).</summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		/// <summary>
		/// Gets the email address of the user the application is trying to impersonate in the service account flow 
		/// or <c>null</c>.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public string User
		{
			get
			{
				return this.user;
			}
		}

		/// <summary>Gets the service account scopes.</summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public IEnumerable<string> Scopes
		{
			get
			{
				return this.scopes;
			}
		}

		/// <summary>
		/// Gets the key which is used to sign the request, as specified in
		/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#computingsignature.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public RSACryptoServiceProvider Key
		{
			get
			{
				return this.key;
			}
		}

		/// <summary><c>true</c> if this credential has any scopes associated with it.</summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002AD0 File Offset: 0x00000CD0
		internal bool HasScopes
		{
			get
			{
				return this.scopes != null && this.scopes.Any<string>();
			}
		}

		/// <summary>Constructs a new service account credential using the given initializer.</summary>
		// Token: 0x0600003A RID: 58 RVA: 0x00002AE8 File Offset: 0x00000CE8
		public ServiceAccountCredential(ServiceAccountCredential.Initializer initializer)
			: base(initializer)
		{
			this.id = initializer.Id.ThrowIfNullOrEmpty("initializer.Id");
			this.user = initializer.User;
			this.scopes = initializer.Scopes;
			this.key = initializer.Key.ThrowIfNull("initializer.Key");
		}

		/// <summary>
		/// Creates a new <see cref="T:Google.Apis.Auth.OAuth2.ServiceAccountCredential" /> instance from JSON credential data.
		/// </summary>
		/// <param name="credentialData">The stream from which to read the JSON key data for a service account. Must not be null.</param>
		/// <exception cref="T:System.InvalidOperationException">
		/// The <paramref name="credentialData" /> does not contain valid JSON service account key data.
		/// </exception>
		/// <returns>The credentials parsed from the service account key data.</returns>
		// Token: 0x0600003B RID: 59 RVA: 0x00002B40 File Offset: 0x00000D40
		public static ServiceAccountCredential FromServiceAccountData(Stream credentialData)
		{
			ServiceAccountCredential serviceAccountCredential = GoogleCredential.FromStream(credentialData).UnderlyingCredential as ServiceAccountCredential;
			if (serviceAccountCredential == null)
			{
				throw new InvalidOperationException("JSON data does not represent a valid service account credential.");
			}
			return serviceAccountCredential;
		}

		/// <summary>
		/// Requests a new token as specified in 
		/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#makingrequest.
		/// </summary>
		/// <param name="taskCancellationToken">Cancellation token to cancel operation.</param>
		/// <returns><c>true</c> if a new token was received successfully.</returns>
		// Token: 0x0600003C RID: 60 RVA: 0x00002B60 File Offset: 0x00000D60
		public override async Task<bool> RequestAccessTokenAsync(CancellationToken taskCancellationToken)
		{
			GoogleAssertionTokenRequest googleAssertionTokenRequest = new GoogleAssertionTokenRequest
			{
				Assertion = this.CreateAssertionFromPayload(this.CreatePayload())
			};
			ServiceCredential.Logger.Debug("Request a new access token. Assertion data is: " + googleAssertionTokenRequest.Assertion, new object[0]);
			TokenResponse tokenResponse = await googleAssertionTokenRequest.ExecuteAsync(this.HttpClient, this.TokenServerUrl, taskCancellationToken, this.Clock).ConfigureAwait(false);
			this.Token = tokenResponse;
			return true;
		}

		/// <summary>
		/// Gets an access token to authorize a request.
		/// If <paramref name="authUri" /> is set and this credential has no scopes associated
		/// with it, a locally signed JWT access token for given <paramref name="authUri" />
		/// is returned. Otherwise, an OAuth2 access token obtained from token server will be returned.
		/// A cached token is used if possible and the token is only refreshed once it's close to its expiry.
		/// </summary>
		/// <param name="authUri">The URI the returned token will grant access to.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The access token.</returns>
		// Token: 0x0600003D RID: 61 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public override async Task<string> GetAccessTokenForRequestAsync(string authUri = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			string text;
			if (!this.HasScopes && authUri != null)
			{
				text = this.CreateJwtAccessToken(authUri);
			}
			else
			{
				text = await base.GetAccessTokenForRequestAsync(authUri, cancellationToken).ConfigureAwait(false);
			}
			return text;
		}

		/// <summary>
		/// Creates a JWT access token than can be used in request headers instead of an OAuth2 token.
		/// This is achieved by signing a special JWT using this service account's private key.
		/// <param name="authUri">The URI for which the access token will be valid.</param>
		/// </summary>
		// Token: 0x0600003E RID: 62 RVA: 0x00002C08 File Offset: 0x00000E08
		private string CreateJwtAccessToken(string authUri)
		{
			int num = (int)(base.Clock.UtcNow - ServiceAccountCredential.UnixEpoch).TotalSeconds;
			JsonWebSignature.Payload payload = new JsonWebSignature.Payload
			{
				Issuer = this.Id,
				Subject = this.Id,
				Audience = authUri,
				IssuedAtTimeSeconds = new long?((long)num),
				ExpirationTimeSeconds = new long?((long)(num + 3600))
			};
			return this.CreateAssertionFromPayload(payload);
		}

		/// <summary>
		/// Signs JWT token using the private key and returns the serialized assertion.
		/// </summary>
		/// <param name="payload">the JWT payload to sign.</param>
		// Token: 0x0600003F RID: 63 RVA: 0x00002C80 File Offset: 0x00000E80
		private string CreateAssertionFromPayload(JsonWebSignature.Payload payload)
		{
			string text = ServiceAccountCredential.CreateSerializedHeader();
			string text2 = NewtonsoftJsonSerializer.Instance.Serialize(payload);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.UrlSafeBase64Encode(text)).Append('.').Append(this.UrlSafeBase64Encode(text2));
			string text3 = this.CreateSignature(Encoding.ASCII.GetBytes(stringBuilder.ToString()));
			stringBuilder.Append('.').Append(this.UrlSafeEncode(text3));
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Creates a base64 encoded signature for the SHA-256 hash of the specified data.
		/// </summary>
		/// <param name="data">The data to hash and sign. Must not be null.</param>
		/// <returns>The base-64 encoded signature.</returns>
		// Token: 0x06000040 RID: 64 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public string CreateSignature(byte[] data)
		{
			data.ThrowIfNull("data");
			string text;
			using (SHA256 sha = SHA256.Create())
			{
				byte[] array = sha.ComputeHash(data);
				text = Convert.ToBase64String(this.key.SignHash(array, "2.16.840.1.101.3.4.2.1"));
			}
			return text;
		}

		/// <summary>
		/// Creates a serialized header as specified in 
		/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#formingheader.
		/// </summary>
		// Token: 0x06000041 RID: 65 RVA: 0x00002D54 File Offset: 0x00000F54
		private static string CreateSerializedHeader()
		{
			GoogleJsonWebSignature.Header header = new GoogleJsonWebSignature.Header
			{
				Algorithm = "RS256",
				Type = "JWT"
			};
			return NewtonsoftJsonSerializer.Instance.Serialize(header);
		}

		/// <summary>
		/// Creates a claim set as specified in 
		/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#formingclaimset.
		/// </summary>
		// Token: 0x06000042 RID: 66 RVA: 0x00002D88 File Offset: 0x00000F88
		private GoogleJsonWebSignature.Payload CreatePayload()
		{
			int num = (int)(base.Clock.UtcNow - ServiceAccountCredential.UnixEpoch).TotalSeconds;
			return new GoogleJsonWebSignature.Payload
			{
				Issuer = this.Id,
				Audience = base.TokenServerUrl,
				IssuedAtTimeSeconds = new long?((long)num),
				ExpirationTimeSeconds = new long?((long)(num + 3600)),
				Subject = this.User,
				Scope = string.Join(" ", this.Scopes)
			};
		}

		/// <summary>Encodes the provided UTF8 string into an URL safe base64 string.</summary>
		/// <param name="value">Value to encode.</param>
		/// <returns>The URL safe base64 string.</returns>
		// Token: 0x06000043 RID: 67 RVA: 0x00002E13 File Offset: 0x00001013
		private string UrlSafeBase64Encode(string value)
		{
			return this.UrlSafeBase64Encode(Encoding.UTF8.GetBytes(value));
		}

		/// <summary>Encodes the byte array into an URL safe base64 string.</summary>
		/// <param name="bytes">Byte array to encode.</param>
		/// <returns>The URL safe base64 string.</returns>
		// Token: 0x06000044 RID: 68 RVA: 0x00002E26 File Offset: 0x00001026
		private string UrlSafeBase64Encode(byte[] bytes)
		{
			return this.UrlSafeEncode(Convert.ToBase64String(bytes));
		}

		/// <summary>Encodes the base64 string into an URL safe string.</summary>
		/// <param name="base64Value">The base64 string to make URL safe.</param>
		/// <returns>The URL safe base64 string.</returns>
		// Token: 0x06000045 RID: 69 RVA: 0x00002E34 File Offset: 0x00001034
		private string UrlSafeEncode(string base64Value)
		{
			return base64Value.Replace("=", string.Empty).Replace('+', '-').Replace('/', '_');
		}

		// Token: 0x04000015 RID: 21
		private const string Sha256Oid = "2.16.840.1.101.3.4.2.1";

		/// <summary>Unix epoch as a <c>DateTime</c></summary>
		// Token: 0x04000016 RID: 22
		protected static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04000017 RID: 23
		private readonly string id;

		// Token: 0x04000018 RID: 24
		private readonly string user;

		// Token: 0x04000019 RID: 25
		private readonly IEnumerable<string> scopes;

		// Token: 0x0400001A RID: 26
		private readonly RSACryptoServiceProvider key;

		/// <summary>An initializer class for the service account credential. </summary>
		// Token: 0x02000016 RID: 22
		public new class Initializer : ServiceCredential.Initializer
		{
			/// <summary>Gets the service account ID (typically an e-mail address).</summary>
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003D47 File Offset: 0x00001F47
			// (set) Token: 0x0600006C RID: 108 RVA: 0x00003D4F File Offset: 0x00001F4F
			public string Id { get; private set; }

			/// <summary>
			/// Gets or sets the email address of the user the application is trying to impersonate in the service 
			/// account flow or <c>null</c>.
			/// </summary>
			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600006D RID: 109 RVA: 0x00003D58 File Offset: 0x00001F58
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00003D60 File Offset: 0x00001F60
			public string User { get; set; }

			/// <summary>Gets the scopes which indicate API access your application is requesting.</summary>
			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600006F RID: 111 RVA: 0x00003D69 File Offset: 0x00001F69
			// (set) Token: 0x06000070 RID: 112 RVA: 0x00003D71 File Offset: 0x00001F71
			public IEnumerable<string> Scopes { get; set; }

			/// <summary>
			/// Gets or sets the key which is used to sign the request, as specified in
			/// https://developers.google.com/accounts/docs/OAuth2ServiceAccount#computingsignature.
			/// </summary>
			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000071 RID: 113 RVA: 0x00003D7A File Offset: 0x00001F7A
			// (set) Token: 0x06000072 RID: 114 RVA: 0x00003D82 File Offset: 0x00001F82
			public RSACryptoServiceProvider Key { get; set; }

			/// <summary>Constructs a new initializer using the given id.</summary>
			// Token: 0x06000073 RID: 115 RVA: 0x00003D8B File Offset: 0x00001F8B
			public Initializer(string id)
				: this(id, "https://www.googleapis.com/oauth2/v4/token")
			{
			}

			/// <summary>Constructs a new initializer using the given id and the token server URL.</summary>
			// Token: 0x06000074 RID: 116 RVA: 0x00003D99 File Offset: 0x00001F99
			public Initializer(string id, string tokenServerUrl)
				: base(tokenServerUrl)
			{
				this.Id = id;
				this.Scopes = new List<string>();
			}

			/// <summary>Extracts the <see cref="P:Google.Apis.Auth.OAuth2.ServiceAccountCredential.Initializer.Key" /> from the given PKCS8 private key.</summary>
			// Token: 0x06000075 RID: 117 RVA: 0x00003DB4 File Offset: 0x00001FB4
			public ServiceAccountCredential.Initializer FromPrivateKey(string privateKey)
			{
				RSAParameters rsaparameters = Pkcs8.DecodeRsaParameters(privateKey);
				this.Key = (RSACryptoServiceProvider)RSA.Create();
				this.Key.ImportParameters(rsaparameters);
				return this;
			}

			/// <summary>Extracts a <see cref="P:Google.Apis.Auth.OAuth2.ServiceAccountCredential.Initializer.Key" /> from the given certificate.</summary>
			// Token: 0x06000076 RID: 118 RVA: 0x00003DE8 File Offset: 0x00001FE8
			public ServiceAccountCredential.Initializer FromCertificate(X509Certificate2 certificate)
			{
				byte[] array = ((RSACryptoServiceProvider)certificate.PrivateKey).ExportCspBlob(true);
				this.Key = new RSACryptoServiceProvider();
				this.Key.ImportCspBlob(array);
				return this;
			}
		}
	}
}
