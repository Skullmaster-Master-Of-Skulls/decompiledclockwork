using System;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000178 RID: 376
	public class GenericTokenServiceClient : SecurityTokenServiceClient
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x0003392C File Offset: 0x0003292C
		public GenericTokenServiceClient(EndpointReference endpoint)
			: base(endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0003394C File Offset: 0x0003294C
		public virtual IAsyncResult BeginIssueGenericToken(string tokenType, AppliesTo appliesTo, AsyncCallback callback, object state)
		{
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(tokenType);
			if (appliesTo != null)
			{
				requestSecurityToken.AppliesTo = appliesTo;
			}
			return base.BeginRequestSecurityToken(requestSecurityToken, "BeginIssueSecurityToken", callback, state);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00033990 File Offset: 0x00032990
		public virtual IssuedToken EndIssueGenericToken(IAsyncResult result)
		{
			SecurityTokenServiceClient.SecurityTokenServiceAsyncResult securityTokenServiceAsyncResult = result as SecurityTokenServiceClient.SecurityTokenServiceAsyncResult;
			if (securityTokenServiceAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE2247"), "result");
			}
			RequestSecurityToken requestSecurityToken = securityTokenServiceAsyncResult.Request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2246"), "asyncResult");
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.EndRequestSecurityToken(result);
			return this.RetrieveIssuedToken(requestSecurityToken, requestSecurityTokenResponse);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x000339F0 File Offset: 0x000329F0
		public virtual IAsyncResult BeginCancelGenericToken(IssuedToken cancelTarget, AsyncCallback callback, object state)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(cancelTarget);
			return base.BeginCancelSecurityToken(requestSecurityToken, callback, state);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00033A1C File Offset: 0x00032A1C
		public virtual void EndCancelGenericToken(IAsyncResult result)
		{
			SecurityTokenServiceClient.SecurityTokenServiceAsyncResult securityTokenServiceAsyncResult = result as SecurityTokenServiceClient.SecurityTokenServiceAsyncResult;
			if (securityTokenServiceAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE2244"), "result");
			}
			RequestSecurityToken requestSecurityToken = securityTokenServiceAsyncResult.Request as RequestSecurityToken;
			if (requestSecurityToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2243"), "asyncResult");
			}
			if (requestSecurityToken.CancelTarget == null)
			{
				throw new ArgumentException(SR.GetString("WSE2242"), "asyncResult");
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = this.EndCancelSecurityToken(result);
			if (!requestSecurityTokenResponse.RequestedTokenCancelled)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("The response message doesn't contain a RequestedtokenCancelled element"));
			}
			SecurityTokenManager.RemoveFromCache(requestSecurityToken.CancelTarget);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00033AC0 File Offset: 0x00032AC0
		public IssuedToken IssueGenericToken(string tokenType, AppliesTo appliesTo)
		{
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(tokenType);
			requestSecurityToken.Entropy = new Entropy(16);
			if (appliesTo != null)
			{
				requestSecurityToken.AppliesTo = appliesTo;
			}
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.RequestSecurityToken(requestSecurityToken, "IssueSecurityToken");
			return this.RetrieveIssuedToken(requestSecurityToken, requestSecurityTokenResponse);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00033B18 File Offset: 0x00032B18
		public void CancelGenericToken(IssuedToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			RequestSecurityToken requestSecurityToken = new RequestSecurityToken(cancelTarget);
			RequestSecurityTokenResponse requestSecurityTokenResponse = base.CancelSecurityToken(requestSecurityToken);
			if (!requestSecurityTokenResponse.RequestedTokenCancelled)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("The response message doesn't contain a RequestedtokenCancelled element"));
			}
			SecurityTokenManager.RemoveFromCache(cancelTarget);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00033B6A File Offset: 0x00032B6A
		protected virtual IssuedToken RetrieveIssuedToken(RequestSecurityToken request, RequestSecurityTokenResponse response)
		{
			return STSUtility.RetrieveIssuedToken(request, response);
		}
	}
}
