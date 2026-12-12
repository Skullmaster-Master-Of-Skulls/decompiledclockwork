using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000129 RID: 297
	public class MutualCertificate10Assertion : SecurityPolicyAssertion
	{
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x000295A4 File Offset: 0x000285A4
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x000295AC File Offset: 0x000285AC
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

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000295B5 File Offset: 0x000285B5
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x000295BD File Offset: 0x000285BD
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

		// Token: 0x060009A8 RID: 2472 RVA: 0x000295CE File Offset: 0x000285CE
		private void ValidateConfiguration()
		{
			if (base.MessageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				throw new InvalidOperationException(SR.GetString("WSE2018"));
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000295E9 File Offset: 0x000285E9
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.ValidateConfiguration();
			return new MutualCertificate10Assertion.ClientInputFilter(this);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00029605 File Offset: 0x00028605
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.ValidateConfiguration();
			return new MutualCertificate10Assertion.ClientOutputFilter(this);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00029621 File Offset: 0x00028621
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.ValidateConfiguration();
			return new MutualCertificate10Assertion.ServiceInputFilter(this);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0002963D File Offset: 0x0002863D
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.ValidateConfiguration();
			return new MutualCertificate10Assertion.ServiceOutputFilter(this);
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002965C File Offset: 0x0002865C
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("mutualCertificate10Security", base.GetType()));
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

		// Token: 0x060009AE RID: 2478 RVA: 0x00029734 File Offset: 0x00028734
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("mutualCertificate10Security");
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

		// Token: 0x060009AF RID: 2479 RVA: 0x000297B8 File Offset: 0x000287B8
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
			reader.ReadStartElement("mutualCertificate10Security");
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

		// Token: 0x060009B0 RID: 2480 RVA: 0x000298A2 File Offset: 0x000288A2
		private static X509SecurityToken ChangeReferenceToIssuerSerial(X509SecurityToken token)
		{
			if (token != null && !(token.Certificate.Extensions[X509Util.SubjectKeyIdentifierOID] is X509SubjectKeyIdentifierExtension) && !X509Util.IsIssuerSerialReference(token.UnattachedReference))
			{
				token.UnattachedReference = X509Util.CreateIssuerSerialReference(token.Certificate);
			}
			return token;
		}

		// Token: 0x0400069C RID: 1692
		private TokenProvider<X509SecurityToken> serviceX509TokenProvider;

		// Token: 0x0400069D RID: 1693
		private TokenProvider<X509SecurityToken> clientX509TokenProvider;

		// Token: 0x0200012A RID: 298
		protected class CorrelationState : SerializableTokenWrapper<X509SecurityToken>
		{
			// Token: 0x060009B1 RID: 2481 RVA: 0x000298E2 File Offset: 0x000288E2
			public CorrelationState()
			{
			}

			// Token: 0x060009B2 RID: 2482 RVA: 0x000298EA File Offset: 0x000288EA
			public CorrelationState(X509SecurityToken token)
				: base(token)
			{
			}
		}

		// Token: 0x0200012B RID: 299
		protected class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
		{
			// Token: 0x060009B3 RID: 2483 RVA: 0x000298F3 File Offset: 0x000288F3
			public ClientInputFilter(MutualCertificate10Assertion assertion)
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

			// Token: 0x060009B4 RID: 2484 RVA: 0x00029930 File Offset: 0x00028930
			public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
			{
				return new SecurityToken[]
				{
					MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(context.Envelope.CurrentSoap))),
					MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(CredentialSet.ProvideClientToken<X509SecurityToken>(this.clientX509Token, this.GetServiceActor(context.Envelope.CurrentSoap)))
				};
			}

			// Token: 0x060009B5 RID: 2485 RVA: 0x00029990 File Offset: 0x00028990
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "MutualCertificate10Assertion" }));
				}
				if (response == null)
				{
					throw new ArgumentNullException("response");
				}
				if (response.EncryptBody)
				{
					EncryptedKeyToken encryptedKeyToken;
					if (!security.Tokens.TryGetUniqueToken<EncryptedKeyToken>(out encryptedKeyToken))
					{
						if (encryptedKeyToken == null)
						{
							throw new SecurityFault(SR.GetString("WSE2008", new object[] { "EncryptedKeyToken" }));
						}
						throw new SecurityFault(SR.GetString("WSE2007", new object[] { "EncryptedKeyToken" }));
					}
					else if (!encryptedKeyToken.IsEncryptedFor(CredentialSet.ProvideClientToken<X509SecurityToken>(this.clientX509Token, this.GetServiceActor(envelope.CurrentSoap))))
					{
						throw new SecurityFault(SR.GetString("WSE2006"));
					}
				}
				if (!response.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, typeof(X509SecurityToken), typeof(X509SecurityToken), null, null))
				{
					throw new SecurityFault(SR.GetString("WSE2005", new object[] { "MutualCertificate10Assertion" }));
				}
			}

			// Token: 0x0400069E RID: 1694
			private X509SecurityToken serviceX509Token;

			// Token: 0x0400069F RID: 1695
			private X509SecurityToken clientX509Token;
		}

		// Token: 0x0200012C RID: 300
		protected class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
		{
			// Token: 0x060009B6 RID: 2486 RVA: 0x00029ABE File Offset: 0x00028ABE
			public ServiceInputFilter(MutualCertificate10Assertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = assertion.ServiceX509TokenProvider.GetToken();
				}
			}

			// Token: 0x060009B7 RID: 2487 RVA: 0x00029AE0 File Offset: 0x00028AE0
			public override IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
			{
				return new SecurityToken[] { MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(context.Envelope.CurrentSoap))) };
			}

			// Token: 0x060009B8 RID: 2488 RVA: 0x00029B1C File Offset: 0x00028B1C
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "MutualCertificate10Assertion" }));
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				X509SecurityToken x509SecurityToken;
				if (!security.Tokens.TryGetUniqueToken<X509SecurityToken>(out x509SecurityToken))
				{
					if (x509SecurityToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "X509SecurityToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "X509SecurityToken" }));
				}
				else
				{
					X509SecurityToken x509SecurityToken2 = CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap));
					if (request.EncryptBody)
					{
						EncryptedKeyToken encryptedKeyToken;
						if (!security.Tokens.TryGetUniqueToken<EncryptedKeyToken>(out encryptedKeyToken))
						{
							if (encryptedKeyToken == null)
							{
								throw new SecurityFault(SR.GetString("WSE2008", new object[] { "EncryptedKeyToken" }));
							}
							throw new SecurityFault(SR.GetString("WSE2007", new object[] { "EncryptedKeyToken" }));
						}
						else if (!encryptedKeyToken.IsEncryptedFor(x509SecurityToken2))
						{
							throw new SecurityFault(SR.GetString("WSE2006"));
						}
					}
					if (!request.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, false, typeof(X509SecurityToken), typeof(X509SecurityToken), null, null))
					{
						throw new SecurityFault(SR.GetString("WSE2005", new object[] { "MutualCertificate10Assertion" }));
					}
					envelope.Context.OperationState.Set<MutualCertificate10Assertion.CorrelationState>(new MutualCertificate10Assertion.CorrelationState(x509SecurityToken));
					string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
					envelope.Context.Credentials.SetCredentials(new CredentialSet(x509SecurityToken, x509SecurityToken2), serviceActor);
					if (serviceActor == string.Empty)
					{
						envelope.Context.IdentityToken = x509SecurityToken;
					}
					return;
				}
			}

			// Token: 0x040006A0 RID: 1696
			private X509SecurityToken serviceX509Token;
		}

		// Token: 0x0200012D RID: 301
		protected class ClientOutputFilter : SecureConversationClientSendSecurityFilter
		{
			// Token: 0x060009B9 RID: 2489 RVA: 0x00029CFB File Offset: 0x00028CFB
			public ClientOutputFilter(MutualCertificate10Assertion assertion)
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

			// Token: 0x060009BA RID: 2490 RVA: 0x00029D38 File Offset: 0x00028D38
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
				EncryptedKeyToken encryptedKeyToken = null;
				if (request.EncryptBody || base.MessageProtectionOrder == MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature)
				{
					encryptedKeyToken = new EncryptedKeyToken(MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap))));
					security.Tokens.Add(encryptedKeyToken);
				}
				request.Protect(envelope, security, CredentialSet.ProvideClientToken<X509SecurityToken>(this.clientX509Token, this.GetServiceActor(envelope.CurrentSoap)), encryptedKeyToken, base.RequireDerivedKeys, base.MessageProtectionOrder, false, null, null, null);
			}

			// Token: 0x040006A1 RID: 1697
			private X509SecurityToken serviceX509Token;

			// Token: 0x040006A2 RID: 1698
			private X509SecurityToken clientX509Token;
		}

		// Token: 0x0200012E RID: 302
		protected class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
		{
			// Token: 0x060009BB RID: 2491 RVA: 0x00029E04 File Offset: 0x00028E04
			public ServiceOutputFilter(MutualCertificate10Assertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(assertion.ServiceX509TokenProvider.GetToken());
				}
			}

			// Token: 0x060009BC RID: 2492 RVA: 0x00029E2C File Offset: 0x00028E2C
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
				MutualCertificate10Assertion.CorrelationState correlationState = envelope.Context.OperationState.Get<MutualCertificate10Assertion.CorrelationState>();
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2011", new object[] { "MutualCertificate10Assertion" }));
				}
				SecurityToken securityToken = null;
				if (response.EncryptBody || base.MessageProtectionOrder == MessageProtectionOrder.SignBeforeEncryptAndEncryptSignature)
				{
					securityToken = new EncryptedKeyToken(MutualCertificate10Assertion.ChangeReferenceToIssuerSerial(correlationState.Token));
					security.Tokens.Add(securityToken);
				}
				response.Protect(envelope, security, CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap)), securityToken, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, null, null, null);
			}

			// Token: 0x040006A3 RID: 1699
			private X509SecurityToken serviceX509Token;
		}
	}
}
