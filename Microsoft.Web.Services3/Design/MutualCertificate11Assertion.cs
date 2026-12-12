using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200012F RID: 303
	public class MutualCertificate11Assertion : SecurityPolicyAssertion
	{
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00029F05 File Offset: 0x00028F05
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x00029F0D File Offset: 0x00028F0D
		public TokenProvider<X509SecurityToken> ClientX509TokenProvider
		{
			get
			{
				return this.clientX509TokenProvider;
			}
			set
			{
				this.clientX509TokenProvider = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00029F16 File Offset: 0x00028F16
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00029F1E File Offset: 0x00028F1E
		public TokenProvider<X509SecurityToken> ServiceX509TokenProvider
		{
			get
			{
				return this.serviceX509TokenProvider;
			}
			set
			{
				this.serviceX509TokenProvider = value;
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00029F2F File Offset: 0x00028F2F
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new MutualCertificate11Assertion.ClientInputFilter(this);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00029F45 File Offset: 0x00028F45
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new MutualCertificate11Assertion.ClientOutputFilter(this);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00029F5B File Offset: 0x00028F5B
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new MutualCertificate11Assertion.ServiceInputFilter(this);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00029F71 File Offset: 0x00028F71
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new MutualCertificate11Assertion.ServiceOutputFilter(this);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00029F88 File Offset: 0x00028F88
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("mutualCertificate11Security", base.GetType()));
			if (this.serviceX509TokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions = this.serviceX509TokenProvider.GetExtensions();
				if (extensions != null)
				{
					foreach (KeyValuePair<string, Type> keyValuePair in extensions)
					{
						list.Add(keyValuePair);
					}
				}
			}
			if (this.clientX509TokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions2 = this.clientX509TokenProvider.GetExtensions();
				if (extensions2 != null)
				{
					foreach (KeyValuePair<string, Type> keyValuePair2 in extensions2)
					{
						list.Add(keyValuePair2);
					}
				}
			}
			return list;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002A060 File Offset: 0x00029060
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("mutualCertificate11Security");
			base.WriteAttributes(writer);
			if (this.clientX509TokenProvider != null)
			{
				writer.WriteStartElement("clientToken");
				this.clientX509TokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			if (this.serviceX509TokenProvider != null)
			{
				writer.WriteStartElement("serviceToken");
				this.serviceX509TokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			base.WriteElements(writer);
			writer.WriteEndElement();
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002A0E4 File Offset: 0x000290E4
		public override void ReadXml(XmlReader reader, IDictionary<string, Type> extensions)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (extensions == null)
			{
				throw new ArgumentNullException("extensions");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			base.ReadAttributes(reader);
			reader.ReadStartElement("mutualCertificate11Security");
			if (!isEmptyElement)
			{
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "clientToken")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<X509SecurityToken> tokenProvider = PolicyAssertion.CreateExtensionInstance<TokenProvider<X509SecurityToken>>(reader.Name, extensions);
					tokenProvider.ReadXml(reader, extensions);
					this.ClientX509TokenProvider = tokenProvider;
					reader.ReadEndElement();
				}
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "serviceToken")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<X509SecurityToken> tokenProvider2 = PolicyAssertion.CreateExtensionInstance<TokenProvider<X509SecurityToken>>(reader.Name, extensions);
					tokenProvider2.ReadXml(reader, extensions);
					this.ServiceX509TokenProvider = tokenProvider2;
					reader.ReadEndElement();
				}
				base.ReadElements(reader, extensions);
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006A4 RID: 1700
		private TokenProvider<X509SecurityToken> serviceX509TokenProvider;

		// Token: 0x040006A5 RID: 1701
		private TokenProvider<X509SecurityToken> clientX509TokenProvider;

		// Token: 0x02000130 RID: 304
		protected class CorrelationState : SerializableTokenWrapper<EncryptedKeyToken>
		{
			// Token: 0x060009C9 RID: 2505 RVA: 0x0002A1CE File Offset: 0x000291CE
			public CorrelationState()
			{
			}

			// Token: 0x060009CA RID: 2506 RVA: 0x0002A1D6 File Offset: 0x000291D6
			public CorrelationState(EncryptedKeyToken token)
				: base(token)
			{
			}
		}

		// Token: 0x02000131 RID: 305
		protected class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
		{
			// Token: 0x060009CB RID: 2507 RVA: 0x0002A1DF File Offset: 0x000291DF
			public ClientInputFilter(MutualCertificate11Assertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x060009CC RID: 2508 RVA: 0x0002A1E8 File Offset: 0x000291E8
			public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
			{
				MutualCertificate11Assertion.CorrelationState correlationState = context.OperationState.Get<MutualCertificate11Assertion.CorrelationState>(this.GetServiceActor(context.Envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new SecurityFault(SR.GetString("WSE2010", new object[] { "MutualCertificate11Assertion" }));
				}
				return new SecurityToken[] { correlationState.Token };
			}

			// Token: 0x060009CD RID: 2509 RVA: 0x0002A250 File Offset: 0x00029250
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "MutualCertificate11Assertion" }));
				}
				if (response == null)
				{
					throw new ArgumentNullException("response");
				}
				MutualCertificate11Assertion.CorrelationState correlationState = envelope.Context.OperationState.Get<MutualCertificate11Assertion.CorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2017"));
				}
				if (!response.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, typeof(X509SecurityToken), typeof(X509SecurityToken), null, correlationState.Token))
				{
					throw new SecurityFault(SR.GetString("WSE2005", new object[] { "MutualCertificate11Assertion" }));
				}
			}
		}

		// Token: 0x02000132 RID: 306
		protected class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
		{
			// Token: 0x060009CE RID: 2510 RVA: 0x0002A32C File Offset: 0x0002932C
			public ServiceInputFilter(MutualCertificate11Assertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = assertion.ServiceX509TokenProvider.GetToken();
				}
			}

			// Token: 0x060009CF RID: 2511 RVA: 0x0002A350 File Offset: 0x00029350
			public override IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
			{
				return new SecurityToken[] { CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(context.Envelope.CurrentSoap)) };
			}

			// Token: 0x060009D0 RID: 2512 RVA: 0x0002A384 File Offset: 0x00029384
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "MutualCertificate11Assertion" }));
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				X509SecurityToken x509SecurityToken;
				EncryptedKeyToken encryptedKeyToken;
				if (!security.Tokens.TryGetUniqueToken<X509SecurityToken>(out x509SecurityToken))
				{
					if (x509SecurityToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "X509SecurityToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "X509SecurityToken" }));
				}
				else if (!security.Tokens.TryGetUniqueToken<EncryptedKeyToken>(out encryptedKeyToken))
				{
					if (encryptedKeyToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "EncryptedKeyToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "EncryptedKeyToken" }));
				}
				else
				{
					X509SecurityToken x509SecurityToken2 = CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap));
					if (!encryptedKeyToken.IsEncryptedFor(x509SecurityToken2))
					{
						throw new SecurityFault(SR.GetString("WSE2006"));
					}
					if (!request.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, false, typeof(X509SecurityToken), typeof(X509SecurityToken), null, null))
					{
						throw new SecurityFault(SR.GetString("WSE2005", new object[] { "MutualCertificate11Assertion" }));
					}
					envelope.Context.OperationState.Set<MutualCertificate11Assertion.CorrelationState>(new MutualCertificate11Assertion.CorrelationState(encryptedKeyToken));
					string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
					envelope.Context.Credentials.SetCredentials(new CredentialSet(x509SecurityToken, x509SecurityToken2), serviceActor);
					if (serviceActor == string.Empty)
					{
						envelope.Context.IdentityToken = x509SecurityToken;
					}
					return;
				}
			}

			// Token: 0x040006A6 RID: 1702
			private X509SecurityToken serviceX509Token;
		}

		// Token: 0x02000133 RID: 307
		protected class ClientOutputFilter : SecureConversationClientSendSecurityFilter
		{
			// Token: 0x060009D1 RID: 2513 RVA: 0x0002A55B File Offset: 0x0002955B
			public ClientOutputFilter(MutualCertificate11Assertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = assertion.ServiceX509TokenProvider.GetToken();
				}
				if (assertion.ClientX509TokenProvider != null)
				{
					this.clientX509Token = assertion.ClientX509TokenProvider.GetToken();
				}
			}

			// Token: 0x060009D2 RID: 2514 RVA: 0x0002A598 File Offset: 0x00029598
			public override void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new ArgumentNullException("security");
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				security.Tokens.Add(CredentialSet.ProvideClientToken<X509SecurityToken>(this.clientX509Token, this.GetServiceActor(envelope.CurrentSoap)));
				EncryptedKeyToken encryptedKeyToken = new EncryptedKeyToken(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap)));
				security.Tokens.Add(encryptedKeyToken);
				request.Protect(envelope, security, encryptedKeyToken, encryptedKeyToken, base.RequireDerivedKeys, base.MessageProtectionOrder, false, new SecurityToken[] { CredentialSet.ProvideClientToken<X509SecurityToken>(this.clientX509Token, this.GetServiceActor(envelope.CurrentSoap)) }, null, null);
				envelope.Context.OperationState.Set<MutualCertificate11Assertion.CorrelationState>(new MutualCertificate11Assertion.CorrelationState(encryptedKeyToken), this.GetServiceActor(envelope.CurrentSoap));
			}

			// Token: 0x040006A7 RID: 1703
			private X509SecurityToken serviceX509Token;

			// Token: 0x040006A8 RID: 1704
			private X509SecurityToken clientX509Token;
		}

		// Token: 0x02000134 RID: 308
		protected class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
		{
			// Token: 0x060009D3 RID: 2515 RVA: 0x0002A67A File Offset: 0x0002967A
			public ServiceOutputFilter(MutualCertificate11Assertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x060009D4 RID: 2516 RVA: 0x0002A684 File Offset: 0x00029684
			public override void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new ArgumentNullException("security");
				}
				if (response == null)
				{
					throw new ArgumentNullException("response");
				}
				MutualCertificate11Assertion.CorrelationState correlationState = envelope.Context.OperationState.Get<MutualCertificate11Assertion.CorrelationState>();
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2011", new object[] { "MutualCertificate11Assertion" }));
				}
				response.Protect(envelope, security, correlationState.Token, correlationState.Token, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, null, null, null);
			}
		}
	}
}
