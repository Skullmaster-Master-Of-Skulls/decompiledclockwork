using System;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200019B RID: 411
	public class SecurityContextTokenServiceClient : SecurityTokenServiceClient
	{
		// Token: 0x06000D02 RID: 3330 RVA: 0x0003AFCC File Offset: 0x00039FCC
		public SecurityContextTokenServiceClient(EndpointReference endpoint)
			: base(endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003AFE9 File Offset: 0x00039FE9
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT")]
		public virtual IAsyncResult BeginIssueSecurityContextToken(AppliesTo appliesTo, AsyncCallback callback, object state)
		{
			return this.BeginRequestSecurityContextToken(appliesTo, callback, state);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003AFF4 File Offset: 0x00039FF4
		public virtual IAsyncResult BeginIssueSecurityContextToken(AsyncCallback callback, object state)
		{
			return this.BeginIssueSecurityContextToken(null, callback, state);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003AFFF File Offset: 0x00039FFF
		public virtual SecurityContextToken EndIssueSecurityContextToken(IAsyncResult result)
		{
			return this.EndRequestSecurityContextToken(result);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0003B008 File Offset: 0x0003A008
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel")]
		public virtual IAsyncResult BeginCancelSecurityContextToken(SecurityToken cancelTarget, AsyncCallback callback, object state)
		{
			if (cancelTarget != null && !cancelTarget.SupportsDigitalSignature)
			{
				throw new ArgumentNullException(SR.GetString("WSE2283"), "cancelTarget");
			}
			return this.BeginCloseSecurityContextToken(cancelTarget, callback, state);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0003B033 File Offset: 0x0003A033
		public virtual void EndCancelSecurityContextToken(IAsyncResult result)
		{
			this.EndCloseSecurityContextToken(result);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003B03C File Offset: 0x0003A03C
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT")]
		public virtual SecurityContextToken IssueSecurityContextToken(AppliesTo appliesTo)
		{
			return this.RequestSecurityContextToken(appliesTo);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0003B045 File Offset: 0x0003A045
		public virtual SecurityContextToken IssueSecurityContextToken()
		{
			return this.IssueSecurityContextToken(null);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0003B04E File Offset: 0x0003A04E
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel")]
		public virtual void CancelSecurityContextToken(SecurityContextToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			if (!cancelTarget.SupportsDigitalSignature)
			{
				throw new ArgumentNullException(SR.GetString("WSE2284"), "cancelTarget");
			}
			this.CloseSecurityContextToken(cancelTarget);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003B084 File Offset: 0x0003A084
		protected SecurityContextToken RequestSecurityContextToken(AppliesTo appliesTo)
		{
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken("http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
			requestSecurityToken.Entropy = new Entropy(16);
			if (appliesTo != null)
			{
				requestSecurityToken.AppliesTo = appliesTo;
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.RequestSecurityToken(requestSecurityToken, "IssueSecurityContextToken");
			return this.RetrieveSecurityContextToken(requestSecurityToken, requestSecurityTokenResponse);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0003B0C8 File Offset: 0x0003A0C8
		protected IAsyncResult BeginRequestSecurityContextToken(AppliesTo appliesTo, AsyncCallback callback, object state)
		{
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken("http://schemas.xmlsoap.org/ws/2005/02/sc/sct");
			requestSecurityToken.Entropy = new Entropy(16);
			if (appliesTo != null)
			{
				requestSecurityToken.AppliesTo = appliesTo;
			}
			return base.BeginRequestSecurityToken(requestSecurityToken, "BeginIssueSecurityContextToken", callback, state);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003B108 File Offset: 0x0003A108
		protected SecurityContextToken EndRequestSecurityContextToken(IAsyncResult result)
		{
			SecurityTokenServiceClient.SecurityTokenServiceAsyncResult securityTokenServiceAsyncResult = result as SecurityTokenServiceClient.SecurityTokenServiceAsyncResult;
			if (securityTokenServiceAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE2293"), "result");
			}
			RequestSecurityToken requestSecurityToken = securityTokenServiceAsyncResult.Request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2292"), "asyncResult");
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.EndRequestSecurityToken(result);
			return this.RetrieveSecurityContextToken(requestSecurityToken, requestSecurityTokenResponse);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003B168 File Offset: 0x0003A168
		protected void CloseSecurityContextToken(SecurityContextToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(cancelTarget);
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.RequestSecurityToken(requestSecurityToken, "CancelSecurityContextToken");
			if (!requestSecurityTokenResponse.RequestedTokenCancelled)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("The response message doesn't contain a RequestedtokenCancelled element"));
			}
			SecurityTokenManager.RemoveFromCache(cancelTarget);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003B1C0 File Offset: 0x0003A1C0
		protected IAsyncResult BeginCloseSecurityContextToken(SecurityToken cancelTarget, AsyncCallback callback, object state)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(cancelTarget);
			return base.BeginRequestSecurityToken(requestSecurityToken, "BeginCancelSecurityContextToken", callback, state);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003B1F0 File Offset: 0x0003A1F0
		protected void EndCloseSecurityContextToken(IAsyncResult result)
		{
			SecurityTokenServiceClient.SecurityTokenServiceAsyncResult securityTokenServiceAsyncResult = result as SecurityTokenServiceClient.SecurityTokenServiceAsyncResult;
			if (securityTokenServiceAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE2290"), "result");
			}
			RequestSecurityToken requestSecurityToken = securityTokenServiceAsyncResult.Request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2289"), "result");
			}
			if (requestSecurityToken.CancelTarget == null)
			{
				throw new ArgumentException(SR.GetString("WSE2288"), "result");
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.EndCancelSecurityToken(result);
			if (!requestSecurityTokenResponse.RequestedTokenCancelled)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("The response message doesn't contain a RequestedtokenCancelled element"));
			}
			SecurityTokenManager.RemoveFromCache(requestSecurityToken.CancelTarget);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003B292 File Offset: 0x0003A292
		protected virtual SecurityContextToken RetrieveSecurityContextToken(RequestSecurityToken request, RequestSecurityTokenResponse response)
		{
			return STSUtility.RetrieveIssuedToken(request, response) as SecurityContextToken;
		}
	}
}
