using System;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000116 RID: 278
	public abstract class SecureConversationServiceSendSecurityFilter : SendSecurityFilter
	{
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x00026C14 File Offset: 0x00025C14
		public bool RequireSignatureConfirmation
		{
			get
			{
				return this.requireSignatureConfirmation;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00026C1C File Offset: 0x00025C1C
		public bool RequireDerivedKeys
		{
			get
			{
				return this.requireDerivedKeys;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00026C24 File Offset: 0x00025C24
		public MessageProtectionOrder MessageProtectionOrder
		{
			get
			{
				return this.messageProtectionOrder;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00026C2C File Offset: 0x00025C2C
		public int TtlInSeconds
		{
			get
			{
				return this.ttlInSeconds;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00026C34 File Offset: 0x00025C34
		internal static MessageProtectionRequirements WsTrustResponse
		{
			get
			{
				if (SecureConversationServiceSendSecurityFilter.wsTrustResponse == null)
				{
					SecureConversationServiceSendSecurityFilter.wsTrustResponse = new MessageProtectionRequirements();
				}
				return SecureConversationServiceSendSecurityFilter.wsTrustResponse;
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00026C4C File Offset: 0x00025C4C
		protected SecureConversationServiceSendSecurityFilter(SecurityPolicyAssertion assertion)
			: base(SecureConversationServiceSendSecurityFilter.GetServiceActor(assertion), false, SecureConversationServiceSendSecurityFilter.GetClientActor(assertion))
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			this.requireSignatureConfirmation = assertion.RequireSignatureConfirmation;
			this.requireDerivedKeys = assertion.RequireDerivedKeys;
			this.messageProtectionOrder = assertion.MessageProtectionOrder;
			this.establishSecurityContext = assertion.EstablishSecurityContext;
			this.ttlInSeconds = assertion.TtlInSeconds;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00026CB6 File Offset: 0x00025CB6
		private static string GetServiceActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ServiceActor;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00026CCC File Offset: 0x00025CCC
		private static string GetClientActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ClientActor;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00026CE4 File Offset: 0x00025CE4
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
			OperationProtectionRequirements operationProtectionRequirements = envelope.Context.OperationState.Get<OperationProtectionRequirements>(this.GetServiceActor(envelope.CurrentSoap));
			if (operationProtectionRequirements == null)
			{
				throw new InvalidOperationException("Send security filter on the server could not retrieve the operation protection requirements from the operation state.");
			}
			security.Timestamp.TtlInSeconds = (long)this.ttlInSeconds;
			MessageProtectionRequirements messageProtectionRequirements = ((envelope.Fault == null) ? operationProtectionRequirements.Response : operationProtectionRequirements.Fault);
			if (this.establishSecurityContext)
			{
				string value;
				if ((value = envelope.Context.Addressing.Action.Value) != null)
				{
					if (value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT" || value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Issue")
					{
						this.SecureMessage(envelope, security, SecureConversationServiceSendSecurityFilter.WsTrustResponse);
						return;
					}
					if (value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/SCT/Cancel" || value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RSTR/Cancel")
					{
						this.SecureCloseSecureConversationMessage(envelope, security);
						return;
					}
				}
				this.SecureSecurityConversationMessage(envelope, security, messageProtectionRequirements);
				return;
			}
			this.SecureMessage(envelope, security, messageProtectionRequirements);
		}

		// Token: 0x0600092B RID: 2347
		public abstract void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements response);

		// Token: 0x0600092C RID: 2348 RVA: 0x00026DE4 File Offset: 0x00025DE4
		private void SecureCloseSecureConversationMessage(SoapEnvelope envelope, Security security)
		{
			SecurityContextToken clientToken = envelope.Context.Credentials[this.GetServiceActor(envelope.CurrentSoap)].GetClientToken<SecurityContextToken>();
			security.Elements.Add(new MessageSignature(clientToken));
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00026E24 File Offset: 0x00025E24
		private void SecureSecurityConversationMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
		{
			SecureConversationCorrelationState secureConversationCorrelationState = envelope.Context.SessionState.Get<SecureConversationCorrelationState>();
			if (secureConversationCorrelationState == null || secureConversationCorrelationState.Token == null)
			{
				throw new InvalidOperationException("Cannot secure outgoing message from the service. The security context token cannot be retrieved from the session state.");
			}
			response.Protect(envelope, security, secureConversationCorrelationState.Token, secureConversationCorrelationState.Token, this.requireDerivedKeys, this.messageProtectionOrder, false, null, null, null);
		}

		// Token: 0x0400067F RID: 1663
		private bool establishSecurityContext;

		// Token: 0x04000680 RID: 1664
		private static MessageProtectionRequirements wsTrustResponse;

		// Token: 0x04000681 RID: 1665
		private bool requireDerivedKeys;

		// Token: 0x04000682 RID: 1666
		private MessageProtectionOrder messageProtectionOrder;

		// Token: 0x04000683 RID: 1667
		private bool requireSignatureConfirmation;

		// Token: 0x04000684 RID: 1668
		private int ttlInSeconds;
	}
}
