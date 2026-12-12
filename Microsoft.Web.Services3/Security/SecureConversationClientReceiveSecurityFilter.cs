using System;
using System.Collections.Generic;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200010E RID: 270
	public abstract class SecureConversationClientReceiveSecurityFilter : ReceiveSecurityFilter
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00025A0A File Offset: 0x00024A0A
		public bool RequireSignatureConfirmation
		{
			get
			{
				return this.requireSignatureConfirmation;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00025A12 File Offset: 0x00024A12
		public bool RequireDerivedKeys
		{
			get
			{
				return this.requireDerivedKeys;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00025A1A File Offset: 0x00024A1A
		public MessageProtectionOrder MessageProtectionOrder
		{
			get
			{
				return this.messageProtectionOrder;
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00025A24 File Offset: 0x00024A24
		protected SecureConversationClientReceiveSecurityFilter(SecurityPolicyAssertion assertion)
			: base(SecureConversationClientReceiveSecurityFilter.GetServiceActor(assertion), true, SecureConversationClientReceiveSecurityFilter.GetClientActor(assertion))
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			this.requireSignatureConfirmation = assertion.RequireSignatureConfirmation;
			this.requireDerivedKeys = assertion.RequireDerivedKeys;
			this.messageProtectionOrder = assertion.MessageProtectionOrder;
			this.establishSecurityContext = assertion.EstablishSecurityContext;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00025A82 File Offset: 0x00024A82
		private static string GetServiceActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ServiceActor;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00025A98 File Offset: 0x00024A98
		private static string GetClientActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ClientActor;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00025AB0 File Offset: 0x00024AB0
		public sealed override IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
		{
			if (this.establishSecurityContext)
			{
				SecureConversationCorrelationState secureConversationCorrelationState = context.SessionState.Get<SecureConversationCorrelationState>();
				if (secureConversationCorrelationState == null || secureConversationCorrelationState.Token == null)
				{
					throw new InvalidOperationException("Cannot verify security of incoming message on the client. The security context token cannot be retrieved from the session state.");
				}
				return new SecurityToken[] { secureConversationCorrelationState.Token };
			}
			else
			{
				if (context.Addressing.Action != null && (context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel" || context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Cancel"))
				{
					SecurityContextToken clientToken = context.Credentials[this.GetServiceActor(context.Envelope.CurrentSoap)].GetClientToken<SecurityContextToken>();
					return new SecurityToken[] { clientToken };
				}
				return this.GetUnattachedTokensCore(context);
			}
		}

		// Token: 0x060008F4 RID: 2292
		public abstract IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context);

		// Token: 0x060008F5 RID: 2293 RVA: 0x00025B7C File Offset: 0x00024B7C
		public sealed override void ValidateMessageSecurity(SoapEnvelope envelope, Security security)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (security == null)
			{
				throw new InvalidOperationException("Security requirements are not satisfied because the security header is not present in the incoming message.");
			}
			OperationProtectionRequirements operationProtectionRequirements = envelope.Context.OperationState.Get<OperationProtectionRequirements>(this.GetServiceActor(envelope.CurrentSoap));
			if (operationProtectionRequirements == null)
			{
				throw new InvalidOperationException("Receive security filter on the client could not retrieve the operation protection requirements from the operation state.");
			}
			MessageProtectionRequirements messageProtectionRequirements = ((envelope.Fault == null) ? operationProtectionRequirements.Response : operationProtectionRequirements.Fault);
			if (this.establishSecurityContext)
			{
				this.ValidateSecureConversationMessageSecurity(envelope, security, messageProtectionRequirements);
				return;
			}
			if (envelope.Context.Addressing.Action != null && (envelope.Context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel" || envelope.Context.Addressing.Action.Value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Cancel"))
			{
				this.ValidateCloseSecureConversationMessageSecurity(envelope, security);
				return;
			}
			this.ValidateMessageSecurity(envelope, security, messageProtectionRequirements);
		}

		// Token: 0x060008F6 RID: 2294
		public abstract void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response);

		// Token: 0x060008F7 RID: 2295 RVA: 0x00025C68 File Offset: 0x00024C68
		private void ValidateCloseSecureConversationMessageSecurity(SoapEnvelope envelope, Security security)
		{
			SecurityToken securityToken = null;
			foreach (object obj in security.Elements)
			{
				ISecurityElement securityElement = (ISecurityElement)obj;
				MessageSignature messageSignature = securityElement as MessageSignature;
				if (securityToken != null)
				{
					throw new SecurityFault("The cancel operation needs to be signed by one security token.");
				}
				if (messageSignature != null && STSUtility.CoverImportantParts(envelope, security, messageSignature))
				{
					securityToken = messageSignature.SigningToken;
					break;
				}
			}
			if (securityToken == null)
			{
				throw new SecurityFault(SR.GetString("WSE2255"));
			}
			CredentialSet credentialSet;
			if (envelope.Context.Credentials.UltimateReceiver != null)
			{
				credentialSet = envelope.Context.Credentials.UltimateReceiver;
			}
			else
			{
				credentialSet = envelope.Context.Credentials[this.GetServiceActor(envelope.CurrentSoap)];
			}
			if (credentialSet == null)
			{
				throw new TrustFormatException(SR.GetString("WSE3004"));
			}
			SecurityContextToken clientToken = credentialSet.GetClientToken<SecurityContextToken>();
			SecurityContextToken securityContextToken = Utility.GetRootToken(securityToken) as SecurityContextToken;
			if (clientToken == null || securityContextToken == null || !clientToken.Equals(securityContextToken))
			{
				throw new TrustFormatException(SR.GetString("WSE592"));
			}
			credentialSet.SetServiceToken<SecurityToken>(securityToken);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00025D98 File Offset: 0x00024D98
		private void ValidateSecureConversationMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
		{
			SecureConversationCorrelationState secureConversationCorrelationState = envelope.Context.SessionState.Get<SecureConversationCorrelationState>();
			if (secureConversationCorrelationState == null || secureConversationCorrelationState.Token == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE2017"));
			}
			if (!response.AreRequirementsSatisfied(this, envelope, security, this.requireDerivedKeys, this.messageProtectionOrder, false, typeof(SecurityContextToken), typeof(SecurityContextToken), null, secureConversationCorrelationState.Token))
			{
				throw new InvalidOperationException(SR.GetString("WSE2256"));
			}
		}

		// Token: 0x0400066A RID: 1642
		private bool establishSecurityContext;

		// Token: 0x0400066B RID: 1643
		private bool requireDerivedKeys;

		// Token: 0x0400066C RID: 1644
		private MessageProtectionOrder messageProtectionOrder;

		// Token: 0x0400066D RID: 1645
		private bool requireSignatureConfirmation;
	}
}
