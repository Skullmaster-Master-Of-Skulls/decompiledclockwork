using System;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000176 RID: 374
	public class SecurityTokenServiceClient : SoapClient
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x00032F5C File Offset: 0x00031F5C
		public SecurityTokenServiceClient(Uri destination)
			: base(destination)
		{
			this.sessionState = new StateManager();
			this._requestSoapContext = new SoapContext();
			this._requestSoapContext.SessionState = this.sessionState;
			if (base.IsDefaultPipeline)
			{
				base.SetPolicy(DefaultSecurityTokenServicePolicy.Instance);
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00032FAC File Offset: 0x00031FAC
		public SecurityTokenServiceClient(EndpointReference destination)
			: base(destination)
		{
			this.sessionState = new StateManager();
			this._requestSoapContext = new SoapContext();
			this._requestSoapContext.SessionState = this.sessionState;
			if (base.IsDefaultPipeline)
			{
				base.SetPolicy(DefaultSecurityTokenServicePolicy.Instance);
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00032FFC File Offset: 0x00031FFC
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Issue")]
		public virtual IAsyncResult BeginIssueSecurityToken(RequestSecurityToken request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Issue")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.BeginRequestSecurityToken(request, "BeginIssueSecurityToken", callback, state);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0003305D File Offset: 0x0003205D
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue")]
		public virtual IAsyncResult BeginIssueSecurityTokenResponse(RequestSecurityTokenResponse request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.BeginRequestSecurityToken(request, "BeginIssueSecurityTokenResponse", callback, state);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0003307C File Offset: 0x0003207C
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Renew")]
		public virtual IAsyncResult BeginRenewSecurityToken(RequestSecurityToken request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Renew")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.BeginRequestSecurityToken(request, "BeginRenewSecurityToken", callback, state);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000330DD File Offset: 0x000320DD
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew")]
		public virtual IAsyncResult BeginRenewSecurityTokenResponse(RequestSecurityTokenResponse request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.BeginRequestSecurityToken(request, "BeginRenewSecurityTokenResponse", callback, state);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000330FC File Offset: 0x000320FC
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Validate")]
		public virtual IAsyncResult BeginValidateSecurityToken(RequestSecurityToken request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Validate")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.BeginRequestSecurityToken(request, "BeginValidateSecurityToken", callback, state);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0003315D File Offset: 0x0003215D
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate")]
		public virtual IAsyncResult BeginValidateSecurityTokenResponse(RequestSecurityTokenResponse request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.BeginRequestSecurityToken(request, "BeginValidateSecurityTokenResponse", callback, state);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003317C File Offset: 0x0003217C
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel")]
		public virtual IAsyncResult BeginCancelSecurityToken(RequestSecurityToken request, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Cancel")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.BeginRequestSecurityToken(request, "BeginCancelSecurityToken", callback, state);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000331DD File Offset: 0x000321DD
		public virtual RequestSecurityTokenResponse EndIssueSecurityToken(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000331E6 File Offset: 0x000321E6
		public virtual RequestSecurityTokenResponse EndIssueSecurityTokenResponse(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000331EF File Offset: 0x000321EF
		public virtual RequestSecurityTokenResponse EndRenewSecurityToken(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000331F8 File Offset: 0x000321F8
		public virtual RequestSecurityTokenResponse EndRenewSecurityTokenResponse(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00033201 File Offset: 0x00032201
		public virtual RequestSecurityTokenResponse EndValidateSecurityToken(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0003320A File Offset: 0x0003220A
		public virtual RequestSecurityTokenResponse EndValidateSecurityTokenResponse(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00033213 File Offset: 0x00032213
		public virtual RequestSecurityTokenResponse EndCancelSecurityToken(IAsyncResult result)
		{
			return this.EndRequestSecurityToken(result);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003321C File Offset: 0x0003221C
		protected IAsyncResult BeginRequestSecurityToken(SecurityTokenMessage request, string methodName, AsyncCallback callback, object state)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (methodName == null || methodName.Length == 0)
			{
				throw new ArgumentNullException("methodName");
			}
			return new SecurityTokenServiceClient.SecurityTokenServiceAsyncResult(this, methodName, request, callback, state);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00033250 File Offset: 0x00032250
		protected RequestSecurityTokenResponse EndRequestSecurityToken(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			SecurityTokenServiceClient.SecurityTokenServiceAsyncResult securityTokenServiceAsyncResult = result as SecurityTokenServiceClient.SecurityTokenServiceAsyncResult;
			if (result == null)
			{
				throw new ArgumentException("Only support SecurityTokenServiceAsyncResult", "result");
			}
			AsyncResult.End(result);
			this.SetupIssuedToken(securityTokenServiceAsyncResult.Request, securityTokenServiceAsyncResult.Response);
			return securityTokenServiceAsyncResult.Response;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x000332A4 File Offset: 0x000322A4
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Issue")]
		public virtual RequestSecurityTokenResponse IssueSecurityToken(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Issue")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.RequestSecurityToken(request, "IssueSecurityToken");
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00033303 File Offset: 0x00032303
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue")]
		public virtual RequestSecurityTokenResponse IssueSecurityTokenResponse(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.RequestSecurityToken(request, "IssueSecurityTokenResponse");
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00033320 File Offset: 0x00032320
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Renew")]
		public virtual RequestSecurityTokenResponse RenewSecurityToken(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Renew")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.RequestSecurityToken(request, "RenewSecurityToken");
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0003337F File Offset: 0x0003237F
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Renew")]
		public virtual RequestSecurityTokenResponse RenewSecurityTokenResponse(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.RequestSecurityToken(request, "RenewSecurityTokenResponse");
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0003339C File Offset: 0x0003239C
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Validate")]
		public virtual RequestSecurityTokenResponse ValidateSecurityToken(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Validate")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.RequestSecurityToken(request, "ValidateSecurityToken");
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000333FB File Offset: 0x000323FB
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Validate")]
		public virtual RequestSecurityTokenResponse ValidateSecurityTokenResponse(RequestSecurityTokenResponse request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.RequestSecurityToken(request, "ValidateSecurityTokenResponse");
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00033418 File Offset: 0x00032418
		[SoapMethod("http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel")]
		public virtual RequestSecurityTokenResponse CancelSecurityToken(RequestSecurityToken request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (request.RequestTypeUri != "http://schemas.xmlsoap.org/ws/2005/02/trust/Cancel")
			{
				throw new ArgumentException(SR.GetString("WSE2330", new object[] { request.RequestTypeUri }), "request");
			}
			return this.RequestSecurityToken(request, "CancelSecurityToken");
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00033478 File Offset: 0x00032478
		protected RequestSecurityTokenResponse RequestSecurityToken(SecurityTokenMessage request, string methodName)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (methodName == null || methodName.Length == 0)
			{
				throw new ArgumentNullException("methodName");
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope();
			soapEnvelope.Context = this._requestSoapContext;
			this._requestSoapContext = new SoapContext();
			this._requestSoapContext.SessionState = this.sessionState;
			if (request is RequestSecurityToken && ((RequestSecurityToken)request).CancelTarget != null)
			{
				soapEnvelope.Context.Credentials.SetCredentials(new CredentialSet(((RequestSecurityToken)request).CancelTarget));
			}
			soapEnvelope.SetBodyObject(request);
			SoapEnvelope soapEnvelope2 = base.SendRequestResponse(methodName, soapEnvelope);
			if (soapEnvelope2 == null)
			{
				throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("Failed to receive a response"));
			}
			this._responseSoapContext = soapEnvelope2.Context;
			RequestSecurityTokenResponse requestSecurityTokenResponse = soapEnvelope2.GetBodyObject(typeof(RequestSecurityTokenResponse)) as RequestSecurityTokenResponse;
			this.SetupIssuedToken(request, requestSecurityTokenResponse);
			return requestSecurityTokenResponse;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00033568 File Offset: 0x00032568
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
					else
					{
						issuedToken.AppliesTo = new AppliesTo(base.Destination);
					}
				}
				if (issuedToken.ProofToken == null && response.RequestedProofToken != null)
				{
					issuedToken.ProofToken = response.RequestedProofToken;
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
				if (issuedToken.TokenIssuer == null)
				{
					issuedToken.TokenIssuer = base.Destination;
				}
				SecurityToken securityToken = issuedToken as SecurityToken;
				if (response.RequestedAttachedReference != null)
				{
					securityToken.AttachedReference = response.RequestedAttachedReference;
				}
				if (response.RequestedUnattachedReference != null)
				{
					securityToken.UnattachedReference = response.RequestedUnattachedReference;
				}
				if (securityToken.TokenType == "IssuedTokenType")
				{
					if (response.TokenType != null && response.TokenType.Length > 0)
					{
						securityToken.SetTokenType(response.TokenType);
					}
					else if (request.TokenType != null && request.TokenType.Length > 0)
					{
						securityToken.SetTokenType(request.TokenType);
					}
				}
				else if (response.TokenType != null && response.TokenType != securityToken.TokenType)
				{
					throw new TrustFormatException(SR.GetString("WSE504", new object[] { response.TokenType, securityToken.TokenType }));
				}
			}
			if (response.RequestedSecurityToken != null && response.RequestedSecurityToken.SecurityToken.RequiresRenewal)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode, new Exception(SR.GetString("WSE706")));
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00033780 File Offset: 0x00032780
		public SoapContext RequestSoapContext
		{
			get
			{
				return this._requestSoapContext;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00033788 File Offset: 0x00032788
		public SoapContext ResponseSoapContext
		{
			get
			{
				return this._responseSoapContext;
			}
		}

		// Token: 0x04000745 RID: 1861
		private SoapContext _requestSoapContext;

		// Token: 0x04000746 RID: 1862
		private SoapContext _responseSoapContext;

		// Token: 0x04000747 RID: 1863
		private StateManager sessionState;

		// Token: 0x02000177 RID: 375
		protected class SecurityTokenServiceAsyncResult : AsyncResult
		{
			// Token: 0x17000292 RID: 658
			// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00033790 File Offset: 0x00032790
			public SecurityTokenMessage Request
			{
				get
				{
					return this._request;
				}
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00033798 File Offset: 0x00032798
			public RequestSecurityTokenResponse Response
			{
				get
				{
					return this._response;
				}
			}

			// Token: 0x06000BCA RID: 3018 RVA: 0x000337A0 File Offset: 0x000327A0
			public SecurityTokenServiceAsyncResult(SecurityTokenServiceClient client, string methodName, SecurityTokenMessage request, AsyncCallback callback, object state)
				: base(callback, state)
			{
				if (client == null)
				{
					throw new ArgumentNullException("client");
				}
				if (methodName == null)
				{
					throw new ArgumentNullException("methodName");
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				this._request = request;
				SoapEnvelope soapEnvelope = new SoapEnvelope();
				soapEnvelope.Context = client._requestSoapContext;
				client._requestSoapContext = new SoapContext();
				client._requestSoapContext.SessionState = client.sessionState;
				if (request is RequestSecurityToken && ((RequestSecurityToken)request).CancelTarget != null)
				{
					soapEnvelope.Context.Credentials.SetCredentials(new CredentialSet(((RequestSecurityToken)request).CancelTarget));
				}
				soapEnvelope.SetBodyObject(request);
				client.BeginSendRequestResponse(methodName, soapEnvelope, new AsyncCallback(this.OnSendRequestResponseComplete), client);
			}

			// Token: 0x06000BCB RID: 3019 RVA: 0x0003386C File Offset: 0x0003286C
			private void OnSendRequestResponseComplete(IAsyncResult result)
			{
				if (result == null)
				{
					throw new ArgumentNullException("result");
				}
				SecurityTokenServiceClient securityTokenServiceClient = result.AsyncState as SecurityTokenServiceClient;
				try
				{
					SoapEnvelope soapEnvelope = securityTokenServiceClient.EndSendRequestResponse(result);
					if (soapEnvelope == null)
					{
						throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("Failed to receive a response"));
					}
					securityTokenServiceClient._responseSoapContext = soapEnvelope.Context;
					this._response = soapEnvelope.GetBodyObject(typeof(RequestSecurityTokenResponse)) as RequestSecurityTokenResponse;
					if (soapEnvelope == null)
					{
						throw new TrustFault("The specified request failed", TrustFault.RequestFailedCode, new Exception("Failed to receive a valid request security token response"));
					}
					base.Complete(result.CompletedSynchronously);
				}
				catch (Exception ex)
				{
					base.Complete(result.CompletedSynchronously, ex);
				}
			}

			// Token: 0x04000748 RID: 1864
			private SecurityTokenMessage _request;

			// Token: 0x04000749 RID: 1865
			private RequestSecurityTokenResponse _response;
		}
	}
}
