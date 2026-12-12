using System;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000110 RID: 272
	public abstract class SecureConversationServiceReceiveSecurityFilter : ReceiveSecurityFilter
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00025F56 File Offset: 0x00024F56
		public bool RequireDerivedKeys
		{
			get
			{
				return this.requireDerivedKeys;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00025F5E File Offset: 0x00024F5E
		public MessageProtectionOrder MessageProtectionOrder
		{
			get
			{
				return this.messageProtectionOrder;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x00025F66 File Offset: 0x00024F66
		internal static MessageProtectionRequirements WsTrustRequest
		{
			get
			{
				if (SecureConversationServiceReceiveSecurityFilter.wsTrustRequest == null)
				{
					SecureConversationServiceReceiveSecurityFilter.wsTrustRequest = new MessageProtectionRequirements();
				}
				return SecureConversationServiceReceiveSecurityFilter.wsTrustRequest;
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00025F80 File Offset: 0x00024F80
		protected SecureConversationServiceReceiveSecurityFilter(SecurityPolicyAssertion assertion)
			: base(SecureConversationServiceReceiveSecurityFilter.GetServiceActor(assertion), false, SecureConversationServiceReceiveSecurityFilter.GetClientActor(assertion))
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			if (SecureConversationServiceReceiveSecurityFilter.GetServiceActor(assertion).Length > 0 && assertion.EstablishSecurityContext)
			{
				throw new InvalidOperationException(SR.GetString("WSE481"));
			}
			this.requireDerivedKeys = assertion.RequireDerivedKeys;
			this.messageProtectionOrder = assertion.MessageProtectionOrder;
			this.establishSecurityContext = assertion.EstablishSecurityContext;
			this.protection = new EndpointProtectionRequirements(assertion.Protection);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00026009 File Offset: 0x00025009
		private static string GetServiceActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ServiceActor;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0002601F File Offset: 0x0002501F
		private static string GetClientActor(SecurityPolicyAssertion assertion)
		{
			if (assertion == null)
			{
				throw new ArgumentNullException("assertion");
			}
			return assertion.ClientActor;
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00026038 File Offset: 0x00025038
		public override SoapServerMethod RouteRequest(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			SoapServerMethod soapServerMethod = null;
			string value;
			if (this.establishSecurityContext && (value = envelope.Context.Addressing.Action.Value) != null)
			{
				if (!(value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT"))
				{
					if (value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel")
					{
						soapServerMethod = SecurityContextTokenServiceAsmxShim.CancelMethod;
					}
				}
				else
				{
					soapServerMethod = SecurityContextTokenServiceAsmxShim.IssueMethod;
				}
			}
			return soapServerMethod;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000260A1 File Offset: 0x000250A1
		public virtual OperationProtectionRequirements GetOperationProtectionRequirements(SoapEnvelope request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return this.protection.GetRequirementsForRequest(request);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x000260C0 File Offset: 0x000250C0
		public sealed override void ValidateMessageSecurity(SoapEnvelope envelope, Security security)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (security == null)
			{
				throw new SecurityFault("Security requirements are not satisfied because the security header is not present in the incoming message.");
			}
			OperationProtectionRequirements operationProtectionRequirements = this.GetOperationProtectionRequirements(envelope);
			if (operationProtectionRequirements == null)
			{
				operationProtectionRequirements = this.protection.DefaultOperation;
			}
			envelope.Context.OperationState.Set<OperationProtectionRequirements>(operationProtectionRequirements, this.GetServiceActor(envelope.CurrentSoap));
			if (this.establishSecurityContext)
			{
				string value;
				if ((value = envelope.Context.Addressing.Action.Value) != null)
				{
					if (value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT" || value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Issue")
					{
						this.ValidateMessageSecurity(envelope, security, SecureConversationServiceReceiveSecurityFilter.WsTrustRequest);
						return;
					}
					if (value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/Cancel" || value == "http://schemas.xmlsoap.org/ws/2005/02/trust/RST/SCT/Cancel")
					{
						this.ValidateCloseSecureConversationSecurity(envelope, security);
						return;
					}
				}
				this.ValidateSecureConversationMessageSecurity(envelope, security, operationProtectionRequirements.Request);
				return;
			}
			this.ValidateMessageSecurity(envelope, security, operationProtectionRequirements.Request);
		}

		// Token: 0x06000905 RID: 2309
		public abstract void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request);

		// Token: 0x06000906 RID: 2310 RVA: 0x000261AC File Offset: 0x000251AC
		protected virtual void ValidateCloseSecureConversationSecurity(SoapEnvelope envelope, Security security)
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
				throw new SecurityFault(SR.GetString("WSE2257"));
			}
			envelope.Context.Credentials.SetCredentials(new CredentialSet(Utility.GetRootToken(securityToken)), this.GetServiceActor(envelope.CurrentSoap));
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0002626C File Offset: 0x0002526C
		private void ValidateSecureConversationMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
		{
			SecurityContextToken securityContextToken;
			if (!security.Tokens.TryGetUniqueToken<SecurityContextToken>(out securityContextToken))
			{
				if (securityContextToken == null)
				{
					throw new SecurityFault("SecurityContextToken is expected but not present in the security header of the incoming message.");
				}
				throw new SecurityFault("More than one SecurityContextToken is present in the security header of the incoming message, but only one was expected.");
			}
			else
			{
				if (!request.AreRequirementsSatisfied(this, envelope, security, this.requireDerivedKeys, this.messageProtectionOrder, false, typeof(SecurityContextToken), typeof(SecurityContextToken), null, null))
				{
					throw new SecurityFault("Protection requirements not satisfied");
				}
				envelope.Context.SessionState.Set<SecureConversationCorrelationState>(new SecureConversationCorrelationState(securityContextToken));
				string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
				envelope.Context.Credentials.SetCredentials(new CredentialSet(securityContextToken), serviceActor);
				if (serviceActor == string.Empty)
				{
					envelope.Context.IdentityToken = securityContextToken;
				}
				return;
			}
		}

		// Token: 0x0400066E RID: 1646
		private bool establishSecurityContext;

		// Token: 0x0400066F RID: 1647
		private EndpointProtectionRequirements protection;

		// Token: 0x04000670 RID: 1648
		private static MessageProtectionRequirements wsTrustRequest;

		// Token: 0x04000671 RID: 1649
		private bool requireDerivedKeys;

		// Token: 0x04000672 RID: 1650
		private MessageProtectionOrder messageProtectionOrder;
	}
}
