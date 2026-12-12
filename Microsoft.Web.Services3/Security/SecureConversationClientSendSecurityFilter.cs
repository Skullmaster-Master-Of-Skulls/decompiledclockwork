using System;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000114 RID: 276
	public abstract class SecureConversationClientSendSecurityFilter : SendSecurityFilter, ISecureConversationEvents
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000913 RID: 2323 RVA: 0x000265FC File Offset: 0x000255FC
		// (remove) Token: 0x06000914 RID: 2324 RVA: 0x00026615 File Offset: 0x00025615
		public event EventHandler<SecureConversationEventArgs> SecureConversationCreated;

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0002662E File Offset: 0x0002562E
		public bool RequireDerivedKeys
		{
			get
			{
				return this.requireDerivedKeys;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00026636 File Offset: 0x00025636
		public MessageProtectionOrder MessageProtectionOrder
		{
			get
			{
				return this.messageProtectionOrder;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002663E File Offset: 0x0002563E
		public int TtlInSeconds
		{
			get
			{
				return this.ttlInSeconds;
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00026646 File Offset: 0x00025646
		public override T GetBehavior<T>()
		{
			if (typeof(ISecureConversationEvents).IsAssignableFrom(typeof(T)) && this.establishSecurityContext)
			{
				return (T)((object)this);
			}
			return base.GetBehavior<T>();
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00026678 File Offset: 0x00025678
		protected SecureConversationClientSendSecurityFilter(SecurityPolicyAssertion assertion)
			: base(assertion.ServiceActor, true, assertion.ClientActor)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			if (assertion.EstablishSecurityContext && assertion.ServiceActor.Length > 0)
			{
				throw new InvalidOperationException(SR.GetString("WSE481"));
			}
			this.requireDerivedKeys = assertion.RequireDerivedKeys;
			this.messageProtectionOrder = assertion.MessageProtectionOrder;
			this.establishSecurityContext = assertion.EstablishSecurityContext;
			this.renewExpiredSecurityContext = assertion.RenewExpiredSecurityContext;
			this.protection = new EndpointProtectionRequirements(assertion.Protection);
			this.ttlInSeconds = assertion.TtlInSeconds;
			if (this.establishSecurityContext)
			{
				this.wsTrustAssertion = (SecurityPolicyAssertion)assertion.DeepClone();
				this.wsTrustAssertion.EstablishSecurityContext = false;
				this.wsTrustAssertion.Protection.Request.SignatureOptions = SecureConversationServiceReceiveSecurityFilter.WsTrustRequest.SignatureOptions;
				this.wsTrustAssertion.Protection.Request.EncryptBody = SecureConversationServiceReceiveSecurityFilter.WsTrustRequest.EncryptBody;
				this.wsTrustAssertion.Protection.Request.CustomSignedHeaders.Clear();
				this.wsTrustAssertion.Protection.Response.SignatureOptions = SecureConversationServiceSendSecurityFilter.WsTrustResponse.SignatureOptions;
				this.wsTrustAssertion.Protection.Response.EncryptBody = SecureConversationServiceSendSecurityFilter.WsTrustResponse.EncryptBody;
				this.wsTrustAssertion.Protection.Response.CustomSignedHeaders.Clear();
				this.wsTrustAssertion.Protection.Fault.SignatureOptions = SignatureOptions.IncludeNone;
				this.wsTrustAssertion.Protection.Fault.EncryptBody = false;
				this.wsTrustAssertion.Protection.Fault.CustomSignedHeaders.Clear();
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00026837 File Offset: 0x00025837
		public virtual OperationProtectionRequirements GetOperationProtectionRequirements(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.protection.GetRequirementsForRequest(request);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00026854 File Offset: 0x00025854
		public sealed override void SecureMessage(SoapEnvelope envelope, Security security)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			OperationProtectionRequirements operationProtectionRequirements = this.GetOperationProtectionRequirements(envelope);
			if (operationProtectionRequirements == null)
			{
				operationProtectionRequirements = this.protection.DefaultOperation;
			}
			envelope.Context.OperationState.Set<OperationProtectionRequirements>(operationProtectionRequirements, this.GetServiceActor(envelope.CurrentSoap));
			security.Timestamp.TtlInSeconds = (long)this.ttlInSeconds;
			if (this.establishSecurityContext)
			{
				SecureConversationCorrelationState secureConversationCorrelationState = envelope.Context.SessionState.Get<SecureConversationCorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				SecurityContextToken securityContextToken;
				if (secureConversationCorrelationState == null || secureConversationCorrelationState.Token == null)
				{
					securityContextToken = this.EstablishSecureConversation(envelope);
				}
				else if (secureConversationCorrelationState.Token.RequiresRenewal)
				{
					if (!this.renewExpiredSecurityContext)
					{
						throw new InvalidOperationException("Security context established between the client and the service has expired and its automatic renewal is disabled. You need to enable automatic renewal or create a new proxy to the service.");
					}
					securityContextToken = this.EstablishSecureConversation(envelope);
				}
				else
				{
					securityContextToken = secureConversationCorrelationState.Token;
				}
				if (securityContextToken != null)
				{
					this.SecureSecurityConversationMessage(envelope, security, securityContextToken, operationProtectionRequirements.Request);
					return;
				}
			}
			else
			{
				if (envelope.Context.Addressing.Action != null && (envelope.Context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel" || envelope.Context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel"))
				{
					this.SecureCloseSecureConversationMessage(envelope, security);
					return;
				}
				this.SecureMessage(envelope, security, operationProtectionRequirements.Request);
			}
		}

		// Token: 0x0600091C RID: 2332
		public abstract void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements request);

		// Token: 0x0600091D RID: 2333 RVA: 0x000269B8 File Offset: 0x000259B8
		private void SecureSecurityConversationMessage(SoapEnvelope envelope, Security security, SecurityContextToken token, MessageProtectionRequirements request)
		{
			security.Tokens.Add(token);
			request.Protect(envelope, security, token, token, this.requireDerivedKeys, this.messageProtectionOrder, false, null, null, null);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x000269F0 File Offset: 0x000259F0
		private void SecureCloseSecureConversationMessage(SoapEnvelope envelope, Security security)
		{
			SecurityContextToken clientToken = envelope.Context.Credentials[this.GetServiceActor(envelope.CurrentSoap)].GetClientToken<SecurityContextToken>();
			security.Tokens.Add(clientToken);
			MessageSignature messageSignature = new MessageSignature(clientToken);
			security.Elements.Add(messageSignature);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00026A40 File Offset: 0x00025A40
		private SecurityContextToken EstablishSecureConversation(SoapEnvelope envelope)
		{
			SecurityContextToken securityContextToken = envelope.Context.Credentials[this.GetServiceActor(envelope.CurrentSoap)].GetClientToken<SecurityContextToken>();
			if (securityContextToken == null)
			{
				Policy policy = new Policy(new PolicyAssertion[] { this.wsTrustAssertion });
				SecurityContextTokenManager securityContextTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://schemas.xmlsoap.org/ws/2005/02/sc/sct") as SecurityContextTokenManager;
				securityContextToken = securityContextTokenManager.RequestTokenFromIssuer(envelope.Context.Addressing.Destination, "http://schemas.xmlsoap.org/ws/2005/02/sc/sct", null, policy, envelope.SoapVersion, envelope.Context.MessageState, envelope.Context.OperationState, envelope.Context.SessionState) as SecurityContextToken;
				if (securityContextToken == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE597", new object[] { envelope.Context.Addressing.Destination.Address.Value }));
				}
				if (this.SecureConversationCreated != null)
				{
					this.SecureConversationCreated(this, new SecureConversationEventArgs(securityContextToken));
				}
			}
			envelope.Context.SessionState.Set<SecureConversationCorrelationState>(new SecureConversationCorrelationState(securityContextToken), this.GetServiceActor(envelope.CurrentSoap));
			return securityContextToken;
		}

		// Token: 0x04000676 RID: 1654
		private bool establishSecurityContext;

		// Token: 0x04000677 RID: 1655
		private bool renewExpiredSecurityContext;

		// Token: 0x04000678 RID: 1656
		private EndpointProtectionRequirements protection;

		// Token: 0x04000679 RID: 1657
		private SecurityPolicyAssertion wsTrustAssertion;

		// Token: 0x0400067A RID: 1658
		private bool requireDerivedKeys;

		// Token: 0x0400067B RID: 1659
		private MessageProtectionOrder messageProtectionOrder;

		// Token: 0x0400067C RID: 1660
		private int ttlInSeconds;
	}
}
