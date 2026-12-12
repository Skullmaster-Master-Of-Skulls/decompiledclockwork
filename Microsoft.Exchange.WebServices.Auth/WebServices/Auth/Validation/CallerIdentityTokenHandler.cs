using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for the CallerIdentityTokenHandler class
	/// </summary>
	// Token: 0x02000009 RID: 9
	internal class CallerIdentityTokenHandler : JsonWebSecurityTokenHandler
	{
		/// <summary>
		/// Initializes a new instance of the CallerIdentityTokenHandler class.
		/// </summary>
		/// <param name="extensionServiceHost">The source url of the current public key's document</param>
		/// <param name="key">The key to certify</param>
		// Token: 0x0600002F RID: 47 RVA: 0x00002B1C File Offset: 0x00000D1C
		internal CallerIdentityTokenHandler(Uri extensionServiceHost, string key)
		{
			base.Configuration = new SecurityTokenHandlerConfiguration();
			base.Configuration.AudienceRestriction = new AudienceRestriction(AudienceUriMode.Always);
			base.Configuration.AudienceRestriction.AllowedAudienceUris.Add(new Uri(extensionServiceHost.OriginalString, UriKind.RelativeOrAbsolute));
			base.Configuration.CertificateValidator = X509CertificateValidator.None;
			X509Certificate2 x509Certificate = new X509Certificate2(Encoding.UTF8.GetBytes(key));
			List<SecurityToken> list = new List<SecurityToken>(new SecurityToken[]
			{
				new X509SecurityToken(x509Certificate)
			});
			ReadOnlyCollection<SecurityToken> readOnlyCollection = new ReadOnlyCollection<SecurityToken>(list);
			base.Configuration.IssuerTokenResolver = SecurityTokenResolver.CreateDefaultSecurityTokenResolver(readOnlyCollection, false);
			ConfigurationBasedIssuerNameRegistry configurationBasedIssuerNameRegistry = new ConfigurationBasedIssuerNameRegistry();
			configurationBasedIssuerNameRegistry.AddTrustedIssuer(x509Certificate.Thumbprint, "name");
			base.Configuration.IssuerNameRegistry = configurationBasedIssuerNameRegistry;
		}

		/// <summary>
		/// Validates the token
		/// </summary>
		/// <param name="token">token to be validated</param>
		/// <returns>a Claims Identity Collection</returns>
		// Token: 0x06000030 RID: 48 RVA: 0x00002BE3 File Offset: 0x00000DE3
		public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
		{
			return base.ValidateToken(token);
		}
	}
}
