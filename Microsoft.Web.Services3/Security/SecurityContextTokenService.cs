using System;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000199 RID: 409
	[SoapService("http://schemas.xmlsoap.org/ws/2005/02/sc")]
	public class SecurityContextTokenService : SecurityTokenService
	{
		// Token: 0x06000CF5 RID: 3317 RVA: 0x0003AAF1 File Offset: 0x00039AF1
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT")]
		public virtual RequestSecurityTokenResponse IssueSecurityContextTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2273")));
			}
			return this.IssueSecurityTokenRequest(request);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003AB1C File Offset: 0x00039B1C
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT")]
		public virtual RequestSecurityTokenResponse IssueSecurityContextTokenRequest(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2275")));
			}
			return this.IssueSecurityTokenRequest(request);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0003AB48 File Offset: 0x00039B48
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel")]
		public virtual RequestSecurityTokenResponse CancelSecurityContextTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2268")));
			}
			return this.CancelSecurityTokenRequest(request);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0003AB80 File Offset: 0x00039B80
		protected override RequestSecurityTokenResponse IssueSecurityToken(SecurityTokenMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			RequestSecurityToken requestSecurityToken = request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE551")));
			}
			if (requestSecurityToken.TokenType != "http://schemas.xmlsoap.org/ws/2005/02/sc/sct")
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE550", new object[] { "http://schemas.xmlsoap.org/ws/2005/02/sc/sct" })));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = new RequestSecurityTokenResponse();
			SecurityContextToken securityContextToken;
			if (requestSecurityToken.Entropy == null)
			{
				securityContextToken = new SecurityContextToken();
				requestSecurityTokenResponse.RequestedProofToken = new RequestedProofToken(securityContextToken.KeyBytes);
			}
			else
			{
				if (requestSecurityToken.Entropy.KeyBytes == null)
				{
					throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception("Fail to retrieve key material from the rst entropy"));
				}
				if (requestSecurityToken.Entropy.KeyBytes.Length < 16)
				{
					throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception("The rst entropy has to be at least 16 bytes long"));
				}
				requestSecurityTokenResponse.Entropy = new Entropy(16);
				securityContextToken = new SecurityContextToken();
				int num = ((SymmetricKeyAlgorithm)securityContextToken.Key).KeySize >> 3;
				securityContextToken.KeyBytes = new PSHA1(requestSecurityToken.Entropy.KeyBytes, requestSecurityTokenResponse.Entropy.KeyBytes).GetKeyBytes(0, num);
				requestSecurityTokenResponse.KeySize = num << 3;
				requestSecurityTokenResponse.RequestedProofToken = new RequestedProofToken();
				requestSecurityTokenResponse.RequestedProofToken.ComputedKeyAlgorithm = "http://schemas.xmlsoap.org/ws/2005/02/trust/CK/PSHA1";
			}
			SecurityToken serviceToken = WebServicesConfiguration.TokenIssuerConfiguration.GetServiceToken(requestSecurityToken.AppliesTo);
			if (serviceToken != null)
			{
				securityContextToken.ServiceToken = serviceToken;
			}
			requestSecurityTokenResponse.RequestedSecurityToken = securityContextToken;
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			SecurityContextTokenService._sctManager.CacheSecurityToken(securityContextToken);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0003AD38 File Offset: 0x00039D38
		protected override RequestSecurityTokenResponse CancelSecurityToken(SecurityTokenMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			RequestSecurityToken requestSecurityToken = request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE551")));
			}
			if (requestSecurityToken.CancelTarget == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE585")));
			}
			if (!(requestSecurityToken.CancelTarget is SecurityContextToken))
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE550", new object[] { "http://schemas.xmlsoap.org/ws/2005/02/sc/sct" })));
			}
			SecurityContextTokenService._sctManager.RemoveSecurityTokenFromCache(requestSecurityToken.CancelTarget);
			return new RequestSecurityTokenResponse
			{
				RequestedTokenCancelled = true
			};
		}

		// Token: 0x040007CE RID: 1998
		private static ISecurityTokenManager _sctManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
	}
}
