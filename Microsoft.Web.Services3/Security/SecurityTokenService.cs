using System;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000198 RID: 408
	public class SecurityTokenService : SoapService
	{
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003A543 File Offset: 0x00039543
		public SecurityTokenService()
		{
			if (base.IsDefaultPipeline)
			{
				base.SetPolicy(DefaultSecurityTokenServicePolicy.Instance);
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003A560 File Offset: 0x00039560
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Issue", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue")]
		public virtual RequestSecurityTokenResponse IssueSecurityTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2310")));
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Issue")
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE720", new object[] { request.RequestTypeUri })));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.IssueSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0003A5F0 File Offset: 0x000395F0
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue")]
		public virtual RequestSecurityTokenResponse IssueSecurityTokenRequest(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2312")));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.IssueSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0003A640 File Offset: 0x00039640
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Renew", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew")]
		public virtual RequestSecurityTokenResponse RenewSecurityTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2316")));
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Renew")
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE720", new object[] { request.RequestTypeUri })));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.RenewSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0003A6D0 File Offset: 0x000396D0
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew")]
		public virtual RequestSecurityTokenResponse RenewSecurityTokenRequest(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2319")));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.RenewSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0003A720 File Offset: 0x00039720
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Validate", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate")]
		public virtual RequestSecurityTokenResponse ValidateSecurityTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2324")));
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Validate")
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE720", new object[] { request.RequestTypeUri })));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.ValidateSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0003A7B0 File Offset: 0x000397B0
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate")]
		public virtual RequestSecurityTokenResponse ValidateSecurityTokenRequest(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2326")));
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.ValidateSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0003A800 File Offset: 0x00039800
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel", ResponseAction = "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Cancel")]
		public virtual RequestSecurityTokenResponse CancelSecurityTokenRequest(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new ArgumentException(SR.GetString("WSE2304")));
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Cancel")
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE720", new object[] { request.RequestTypeUri })));
			}
			this.VerifyCancelPolicy(request);
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.CancelSecurityToken(request);
			if (requestSecurityTokenResponse == null)
			{
				throw new InvalidOperationException("The service failed to generate a valid RequestSecurityTokenResponse");
			}
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0003A890 File Offset: 0x00039890
		protected virtual void SetupIssuedToken(SecurityTokenMessage request, RequestSecurityTokenResponse response)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			SoapContext soapContext = RequestSoapContext.Current;
			if (soapContext == null)
			{
				throw new InvalidOperationException("Fail to retrieve RequestSoapContext");
			}
			if (response.RequestedSecurityToken != null && response.RequestedSecurityToken.SecurityToken is IIssuedToken)
			{
				IIssuedToken issuedToken = response.RequestedSecurityToken.SecurityToken as IIssuedToken;
				if (issuedToken.AppliesTo == null)
				{
					if (response.AppliesTo != null)
					{
						issuedToken.AppliesTo = response.AppliesTo;
					}
					else if (request.AppliesTo != null)
					{
						issuedToken.AppliesTo = request.AppliesTo;
					}
				}
				CredentialSet ultimateReceiver = soapContext.Credentials.UltimateReceiver;
				SecurityToken uniqueClientToken = ultimateReceiver.GetUniqueClientToken();
				if (uniqueClientToken != null)
				{
					issuedToken.BaseToken = Utility.GetRootToken(uniqueClientToken);
				}
				if (issuedToken.LifeTime == null)
				{
					if (response.LifeTime != null)
					{
						issuedToken.LifeTime = response.LifeTime;
					}
					else if (request.LifeTime != null)
					{
						issuedToken.LifeTime = request.LifeTime;
					}
				}
				else if (response.LifeTime == null)
				{
					response.LifeTime = issuedToken.LifeTime;
				}
				if (issuedToken.TokenIssuer == null)
				{
					issuedToken.TokenIssuer = soapContext.Addressing.To.Value;
				}
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0003A9C3 File Offset: 0x000399C3
		protected virtual RequestSecurityTokenResponse IssueSecurityToken(SecurityTokenMessage request)
		{
			throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE2307")));
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003A9E3 File Offset: 0x000399E3
		protected virtual RequestSecurityTokenResponse RenewSecurityToken(SecurityTokenMessage request)
		{
			throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE2314")));
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0003AA03 File Offset: 0x00039A03
		protected virtual RequestSecurityTokenResponse ValidateSecurityToken(SecurityTokenMessage request)
		{
			throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE2321")));
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0003AA23 File Offset: 0x00039A23
		protected virtual RequestSecurityTokenResponse CancelSecurityToken(SecurityTokenMessage request)
		{
			throw new TrustFault("The request is invalid or malformed", TrustFault.InvalidRequestCode, new Exception(SR.GetString("WSE2302")));
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0003AA44 File Offset: 0x00039A44
		protected virtual void VerifyCancelPolicy(RequestSecurityToken request)
		{
			bool flag = false;
			if (request.CancelTarget == null)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE585")));
			}
			SecurityToken rootToken = Utility.GetRootToken(RequestSoapContext.Current.Credentials.UltimateReceiver.GetUniqueClientToken());
			if (request.CancelTarget.Equals(rootToken))
			{
				flag = true;
			}
			else if (request.CancelTarget is IIssuedToken)
			{
				IIssuedToken issuedToken = request.CancelTarget as IIssuedToken;
				if (issuedToken.BaseToken.Equals(rootToken))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new TrustFault("The specified RequestSecurityToken is not understood", TrustFault.BadRequestCode, new Exception(SR.GetString("WSE591")));
			}
		}
	}
}
