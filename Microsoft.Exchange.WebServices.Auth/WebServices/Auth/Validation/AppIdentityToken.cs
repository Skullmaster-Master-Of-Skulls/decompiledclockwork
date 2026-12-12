using System;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for AppIdentityToken
	/// </summary>
	// Token: 0x0200000A RID: 10
	public class AppIdentityToken : AuthToken
	{
		/// <summary>
		/// Initializes a new instance of the AppIdentityToken class.
		/// </summary>
		/// <param name="tokenDecoder">ITokenDecoder containing a token in the expected token</param>
		/// <param name="metaDocumentRetriever">IMetaDocumentRetrieverSingleton MetaDocument Retriever</param>
		/// <remarks>Correctly formatted does not guarantee validity.  It simply means the token is in the expected format.</remarks>
		// Token: 0x06000031 RID: 49 RVA: 0x00002BEC File Offset: 0x00000DEC
		internal AppIdentityToken(ITokenDecoder tokenDecoder, IMetaDocumentRetriever metaDocumentRetriever)
		{
			this.token = tokenDecoder;
			this.keyinfo = new PublicKeyInfo(tokenDecoder.Thumbprint, null);
			this.retriever = metaDocumentRetriever;
		}

		/// <summary>
		/// Gets the token's PublicKeyInfo
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002C20 File Offset: 0x00000E20
		public PublicKeyInfo PublicKeyInfo
		{
			get
			{
				return this.keyinfo;
			}
		}

		/// <summary>
		/// Gets a Unique User ID from a validated token or returns null.
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002C28 File Offset: 0x00000E28
		public string UniqueUserIdentification
		{
			get
			{
				if (this.uniqueUserId == null)
				{
					throw new TokenRequiresValidationException();
				}
				return this.uniqueUserId;
			}
		}

		/// <summary>
		/// Gets the Date and Time when this IdentityToken expires.
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002C3E File Offset: 0x00000E3E
		public DateTime ExpirationDate
		{
			get
			{
				if (this.expiration == null)
				{
					throw new TokenRequiresValidationException();
				}
				return this.expiration.Value;
			}
		}

		/// <summary>
		/// Gets the Claim Version
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002C5E File Offset: 0x00000E5E
		public string Version
		{
			get
			{
				if (this.version == null)
				{
					throw new TokenRequiresValidationException();
				}
				return this.version;
			}
		}

		/// <summary>
		/// Gets the ClaimsIdentityCollection validated during validation
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002C74 File Offset: 0x00000E74
		public ClaimsIdentityCollection Claims
		{
			get
			{
				if (this.claims == null)
				{
					throw new TokenRequiresValidationException();
				}
				return this.claims;
			}
		}

		/// <summary>
		/// validate the current token against the public key
		/// </summary>
		/// <param name="extensionServiceHost">url for the signed token's public key</param>
		// Token: 0x06000037 RID: 55 RVA: 0x00002C8A File Offset: 0x00000E8A
		public void Validate(Uri extensionServiceHost)
		{
			this.Validate(extensionServiceHost, null);
		}

		/// <summary>
		/// validate the current token against the public key
		/// </summary>
		/// <param name="extensionServiceHost">url for the signed token's public key</param>
		/// <param name="catchedKey">public key</param>
		// Token: 0x06000038 RID: 56 RVA: 0x00002C94 File Offset: 0x00000E94
		public void Validate(Uri extensionServiceHost, string catchedKey)
		{
			if (catchedKey != null)
			{
				this.ProcessToken(extensionServiceHost, catchedKey);
				return;
			}
			string empty = string.Empty;
			this.retriever.GetData(this.token.AuthenticationKeyUrl, false, out empty);
			PublicKeyDocumentDecoder publicKeyDocumentDecoder = new PublicKeyDocumentDecoder(empty);
			foreach (PublicKey publicKey in publicKeyDocumentDecoder.Keys)
			{
				if (publicKey.Thumbprint == this.token.Thumbprint)
				{
					this.ProcessToken(extensionServiceHost, publicKey.Value);
					return;
				}
			}
			throw new InvalidTokenSignatureException(string.Format(Strings.NoMatchingKey, this.token.Thumbprint));
		}

		/// <summary>
		/// validate the current token against the a public key
		/// </summary>
		/// <param name="extensionServiceHost">url for the signed token's public key</param>
		/// <param name="key">the PublicKey to validate</param>
		// Token: 0x06000039 RID: 57 RVA: 0x00002D5C File Offset: 0x00000F5C
		private void ProcessToken(Uri extensionServiceHost, string key)
		{
			try
			{
				CallerIdentityTokenHandler callerIdentityTokenHandler = new CallerIdentityTokenHandler(extensionServiceHost, key);
				SecurityToken securityToken = callerIdentityTokenHandler.ReadToken(this.token.RawToken);
				this.claims = callerIdentityTokenHandler.ValidateToken(securityToken);
				this.PopulateIdentityToken(securityToken, key);
			}
			catch (AudienceUriValidationFailedException ex)
			{
				this.claims = null;
				throw new InvalidTokenAudienceException(ex.Message);
			}
			catch (SecurityTokenExpiredException ex2)
			{
				this.claims = null;
				throw new TokenExpiredException(ex2.Message);
			}
			catch (SecurityTokenValidationException ex3)
			{
				this.claims = null;
				throw new InvalidTokenFormatException(ex3.Message);
			}
			catch (SecurityTokenException ex4)
			{
				this.claims = null;
				throw new InvalidTokenSignatureException(ex4.Message);
			}
		}

		/// <summary>
		/// populates the internal IdentityToken attributes upon a successful key + token validation.
		/// </summary>
		/// <param name="token">Token processed by the TokenHandler</param>
		/// <param name="key">The current public key's value</param>
		// Token: 0x0600003A RID: 58 RVA: 0x00002E24 File Offset: 0x00001024
		private void PopulateIdentityToken(SecurityToken token, string key)
		{
			this.expiration = new DateTime?(token.ValidTo);
			this.uniqueUserId = this.token.AuthenticationKeyUrl.AbsoluteUri + this.token.ExchangeUserId;
			this.version = this.token.Version;
			this.keyinfo = new PublicKeyInfo(this.token.Thumbprint, key);
		}

		/// <summary>
		/// decoded token for internal use
		/// </summary>
		// Token: 0x04000018 RID: 24
		private readonly ITokenDecoder token;

		/// <summary>
		/// IMetaDocumentRetriever instance for retrieving the public key.
		/// </summary>
		// Token: 0x04000019 RID: 25
		private readonly IMetaDocumentRetriever retriever;

		/// <summary>
		/// PublicKeyInfo exposed for determining if key has been cached.
		/// </summary>
		// Token: 0x0400001A RID: 26
		private PublicKeyInfo keyinfo;

		/// <summary>
		/// The concatenated amurl's dnssafehost + the token's ExchUid
		/// </summary>
		// Token: 0x0400001B RID: 27
		private string uniqueUserId;

		/// <summary>
		/// The time of expiration for a validated token
		/// </summary>
		// Token: 0x0400001C RID: 28
		private DateTime? expiration = null;

		/// <summary>
		/// The version
		/// </summary>
		// Token: 0x0400001D RID: 29
		private string version;

		/// <summary>
		/// The ClaimsIdentityCollection returned by the token handler
		/// </summary>
		// Token: 0x0400001E RID: 30
		private ClaimsIdentityCollection claims;
	}
}
