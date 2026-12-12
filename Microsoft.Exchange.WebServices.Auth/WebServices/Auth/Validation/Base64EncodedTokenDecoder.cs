using System;
using System.Text;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition of the Base64EncodedTokenDecoder class
	/// </summary>
	// Token: 0x02000008 RID: 8
	internal class Base64EncodedTokenDecoder : ITokenDecoder
	{
		/// <summary>
		/// Initializes a new instance of the Base64EncodedTokenDecoder class.
		/// </summary>
		/// <param name="token">Original token as string</param>
		// Token: 0x06000025 RID: 37 RVA: 0x00002824 File Offset: 0x00000A24
		internal Base64EncodedTokenDecoder(string token)
		{
			try
			{
				this.rawToken = this.ExtractDelimitedToken(token);
				this.header = new JsonDecoder(this.DecodeSection(this.rawToken[0]));
				this.header.GetField("x5t", true);
				this.payload = new JsonDecoder(this.DecodeSection(this.rawToken[1]));
				this.ValidateVersion("ExIdTok.V1");
				this.payload.GetField("appctx.msexchuid", true);
				this.authenticationUrl = this.ValidateMetaDocumentUrl();
			}
			catch (MissingFieldException ex)
			{
				throw new InvalidTokenFormatException(ex.Message);
			}
			catch (MalformedContentException ex2)
			{
				throw new InvalidTokenFormatException(ex2.Message);
			}
		}

		/// <summary>
		/// Gets a valid Url for a public key for authenticating the signature in the token.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000028EC File Offset: 0x00000AEC
		public Uri AuthenticationKeyUrl
		{
			get
			{
				return this.authenticationUrl;
			}
		}

		/// <summary>
		/// Gets the Unique MSEX_UserId value listed in the token
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000028F4 File Offset: 0x00000AF4
		public string ExchangeUserId
		{
			get
			{
				return this.payload.GetField("appctx.msexchuid");
			}
		}

		/// <summary>
		/// Gets the appctx.version of the token
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002906 File Offset: 0x00000B06
		public string Version
		{
			get
			{
				return this.payload.GetField("appctx.version");
			}
		}

		/// <summary>
		/// Get the xt5 thumbprint from the token's header
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002918 File Offset: 0x00000B18
		public string Thumbprint
		{
			get
			{
				return this.header.GetField("x5t");
			}
		}

		/// <summary>
		/// Gets a string containing the original token in raw form.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000292A File Offset: 0x00000B2A
		public string RawToken
		{
			get
			{
				return string.Join(".", this.rawToken);
			}
		}

		/// <summary>
		/// Splits the received token into sections for decoding
		/// </summary>
		/// <param name="rawToken">The source token</param>
		/// <returns>An array of Token Sections</returns>
		// Token: 0x0600002B RID: 43 RVA: 0x0000293C File Offset: 0x00000B3C
		private string[] ExtractDelimitedToken(string rawToken)
		{
			string[] array = rawToken.Split(new char[] { '.' }, 4, StringSplitOptions.None);
			if (array.Length != 3)
			{
				throw new InvalidTokenFormatException(string.Format(Strings.InvalidTokenFieldCount, array.Length));
			}
			return array;
		}

		/// <summary>
		/// Decodes a given section from Base64 to a plaintext string
		/// </summary>
		/// <param name="section">the section to decode</param>
		/// <returns>the decoded section</returns>
		// Token: 0x0600002C RID: 44 RVA: 0x00002984 File Offset: 0x00000B84
		private string DecodeSection(string section)
		{
			string @string;
			try
			{
				StringBuilder stringBuilder = new StringBuilder(section.Replace('-', '+'));
				stringBuilder.Replace('_', '/');
				int num = stringBuilder.Length % 4;
				stringBuilder.Append('=', (num == 0) ? 0 : (4 - num));
				byte[] array = Convert.FromBase64String(stringBuilder.ToString());
				@string = Encoding.UTF8.GetString(array);
			}
			catch (FormatException ex)
			{
				throw new InvalidTokenFormatException(ex.Message);
			}
			catch (ArgumentException ex2)
			{
				throw new InvalidTokenFormatException(ex2.Message);
			}
			return @string;
		}

		/// <summary>
		/// Checks decoded token for valid version
		/// </summary>
		/// <param name="expectedVersion">The current accepted version string</param>
		// Token: 0x0600002D RID: 45 RVA: 0x00002A1C File Offset: 0x00000C1C
		private void ValidateVersion(string expectedVersion)
		{
			string field = this.payload.GetField("appctx.version", true);
			if (field != expectedVersion)
			{
				throw new InvalidTokenVersionException(string.Format(Strings.InvalidTokenVersion, field, expectedVersion));
			}
		}

		/// <summary>
		/// Checks decoded token for valid metadocument url
		/// </summary>
		/// <returns>validated Uri to valid public key metadocument</returns>
		/// <remarks>supports our readonly uri</remarks>
		// Token: 0x0600002E RID: 46 RVA: 0x00002A5C File Offset: 0x00000C5C
		private Uri ValidateMetaDocumentUrl()
		{
			Uri uri2;
			try
			{
				string field = this.payload.GetField("appctx.amurl", true);
				Uri uri = new Uri(field, UriKind.Absolute);
				if (Uri.CheckHostName(uri.DnsSafeHost) != UriHostNameType.Dns)
				{
					throw new InvalidTokenFormatException(string.Format(Strings.MalformedUrlBadHost, field));
				}
				if (!Uri.CheckSchemeName(uri.Scheme) || uri.Scheme != Uri.UriSchemeHttps)
				{
					throw new InvalidTokenFormatException(string.Format(Strings.MalformedUrlBadScheme, field));
				}
				uri2 = uri;
			}
			catch (UriFormatException)
			{
				string field2 = this.payload.GetField("appctx.amurl");
				throw new InvalidTokenFormatException(string.Format(Strings.MalformedUrl, field2));
			}
			return uri2;
		}

		/// <summary>
		/// Metadocument required version field
		/// </summary>
		// Token: 0x0400000F RID: 15
		private const string VersionField = "appctx.version";

		/// <summary>
		/// Metadocument required version value
		/// </summary>
		// Token: 0x04000010 RID: 16
		private const string AcceptedVersion = "ExIdTok.V1";

		/// <summary>
		/// location of public key
		/// </summary>
		// Token: 0x04000011 RID: 17
		private const string MetaUrlField = "appctx.amurl";

		/// <summary>
		/// signed user id
		/// </summary>
		// Token: 0x04000012 RID: 18
		private const string ExchangeUidField = "appctx.msexchuid";

		/// <summary>
		/// token's thumbprint field
		/// </summary>
		// Token: 0x04000013 RID: 19
		private const string ThumbprintField = "x5t";

		/// <summary>
		/// Uri of path to public key metadocument
		/// </summary>
		// Token: 0x04000014 RID: 20
		private readonly Uri authenticationUrl;

		/// <summary>
		/// Array of strings containing the token's fields
		/// </summary>
		// Token: 0x04000015 RID: 21
		private readonly string[] rawToken;

		/// <summary>
		/// header section JSON
		/// </summary>
		// Token: 0x04000016 RID: 22
		private readonly JsonDecoder header;

		/// <summary>
		/// payload section JSON
		/// </summary>
		// Token: 0x04000017 RID: 23
		private readonly JsonDecoder payload;
	}
}
