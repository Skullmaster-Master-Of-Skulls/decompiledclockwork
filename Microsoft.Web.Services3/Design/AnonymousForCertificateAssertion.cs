using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200010A RID: 266
	public class AnonymousForCertificateAssertion : SecurityPolicyAssertion
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002557A File Offset: 0x0002457A
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x00025582 File Offset: 0x00024582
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

		// Token: 0x060008D2 RID: 2258 RVA: 0x00025593 File Offset: 0x00024593
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new AnonymousForCertificateAssertion.ClientInputFilter(this);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x000255A9 File Offset: 0x000245A9
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new AnonymousForCertificateAssertion.ClientOutputFilter(this);
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x000255BF File Offset: 0x000245BF
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new AnonymousForCertificateAssertion.ServiceInputFilter(this);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000255D5 File Offset: 0x000245D5
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new AnonymousForCertificateAssertion.ServiceOutputFilter(this);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x000255EC File Offset: 0x000245EC
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("anonymousForCertificateSecurity", base.GetType()));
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
			return list;
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00025668 File Offset: 0x00024668
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("anonymousForCertificateSecurity");
			base.WriteAttributes(writer);
			if (this.serviceX509TokenProvider != null)
			{
				writer.WriteStartElement("serviceToken");
				this.serviceX509TokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			base.WriteElements(writer);
			writer.WriteEndElement();
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x000256C8 File Offset: 0x000246C8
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
			reader.ReadStartElement("anonymousForCertificateSecurity");
			if (!isEmptyElement)
			{
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "serviceToken")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<X509SecurityToken> tokenProvider = PolicyAssertion.CreateExtensionInstance<TokenProvider<X509SecurityToken>>(reader.Name, extensions);
					tokenProvider.ReadXml(reader, extensions);
					this.ServiceX509TokenProvider = tokenProvider;
					reader.ReadEndElement();
				}
				base.ReadElements(reader, extensions);
				reader.ReadEndElement();
			}
		}

		// Token: 0x04000665 RID: 1637
		private TokenProvider<X509SecurityToken> serviceX509TokenProvider;

		// Token: 0x0200010C RID: 268
		protected class CorrelationState : SerializableTokenWrapper<EncryptedKeyToken>
		{
			// Token: 0x060008E3 RID: 2275 RVA: 0x00025914 File Offset: 0x00024914
			public CorrelationState()
			{
			}

			// Token: 0x060008E4 RID: 2276 RVA: 0x0002591C File Offset: 0x0002491C
			public CorrelationState(EncryptedKeyToken token)
				: base(token)
			{
			}
		}

		// Token: 0x0200010F RID: 271
		protected class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
		{
			// Token: 0x060008F9 RID: 2297 RVA: 0x00025E14 File Offset: 0x00024E14
			public ClientInputFilter(AnonymousForCertificateAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x060008FA RID: 2298 RVA: 0x00025E20 File Offset: 0x00024E20
			public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
			{
				AnonymousForCertificateAssertion.CorrelationState correlationState = context.OperationState.Get<AnonymousForCertificateAssertion.CorrelationState>(this.GetServiceActor(context.Envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2010", new object[] { "AnonymousForCertificateAssertion" }));
				}
				return new SecurityToken[] { correlationState.Token };
			}

			// Token: 0x060008FB RID: 2299 RVA: 0x00025E88 File Offset: 0x00024E88
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2009", new object[] { "AnonymousForCertificateAssertion" }));
				}
				AnonymousForCertificateAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<AnonymousForCertificateAssertion.CorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2017"));
				}
				if (!response.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, typeof(X509SecurityToken), typeof(X509SecurityToken), null, correlationState.Token))
				{
					throw new SecurityFault(SR.GetString("WSE2005", new object[] { "AnonymousForCertificateAssertion" }));
				}
			}
		}

		// Token: 0x02000111 RID: 273
		protected class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
		{
			// Token: 0x06000908 RID: 2312 RVA: 0x0002632F File Offset: 0x0002532F
			public ServiceInputFilter(AnonymousForCertificateAssertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = assertion.ServiceX509TokenProvider.GetToken();
				}
			}

			// Token: 0x06000909 RID: 2313 RVA: 0x00026354 File Offset: 0x00025354
			public override IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
			{
				return new SecurityToken[] { CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(context.Envelope.CurrentSoap)) };
			}

			// Token: 0x0600090A RID: 2314 RVA: 0x00026388 File Offset: 0x00025388
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "AnonymousForCertificateAssertion" }));
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				EncryptedKeyToken encryptedKeyToken;
				if (!security.Tokens.TryGetUniqueToken<EncryptedKeyToken>(out encryptedKeyToken))
				{
					if (encryptedKeyToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "EncryptedKeyToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "EncryptedKeyToken" }));
				}
				else
				{
					X509SecurityToken x509SecurityToken = CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap));
					if (!encryptedKeyToken.IsEncryptedFor(x509SecurityToken))
					{
						throw new SecurityFault(SR.GetString("WSE2006"));
					}
					if (!request.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, false, typeof(X509SecurityToken), typeof(X509SecurityToken), null, null))
					{
						throw new SecurityFault(SR.GetString("WSE2005", new object[] { "AnonymousForCertificateAssertion" }));
					}
					CredentialSet credentialSet = new CredentialSet();
					credentialSet.SetServiceToken<X509SecurityToken>(x509SecurityToken);
					envelope.Context.Credentials.SetCredentials(credentialSet, this.GetServiceActor(envelope.CurrentSoap));
					envelope.Context.OperationState.Set<AnonymousForCertificateAssertion.CorrelationState>(new AnonymousForCertificateAssertion.CorrelationState(encryptedKeyToken), this.GetServiceActor(envelope.CurrentSoap));
					return;
				}
			}

			// Token: 0x04000673 RID: 1651
			private X509SecurityToken serviceX509Token;
		}

		// Token: 0x02000115 RID: 277
		protected class ClientOutputFilter : SecureConversationClientSendSecurityFilter
		{
			// Token: 0x06000920 RID: 2336 RVA: 0x00026B5F File Offset: 0x00025B5F
			public ClientOutputFilter(AnonymousForCertificateAssertion assertion)
				: base(assertion)
			{
				if (assertion.ServiceX509TokenProvider != null)
				{
					this.serviceX509Token = assertion.ServiceX509TokenProvider.GetToken();
				}
			}

			// Token: 0x06000921 RID: 2337 RVA: 0x00026B84 File Offset: 0x00025B84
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
				EncryptedKeyToken encryptedKeyToken = new EncryptedKeyToken(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.serviceX509Token, this.GetServiceActor(envelope.CurrentSoap)));
				security.Tokens.Add(encryptedKeyToken);
				request.Protect(envelope, security, encryptedKeyToken, encryptedKeyToken, base.RequireDerivedKeys, base.MessageProtectionOrder, false, null, null, null);
				envelope.Context.OperationState.Set<AnonymousForCertificateAssertion.CorrelationState>(new AnonymousForCertificateAssertion.CorrelationState(encryptedKeyToken), this.GetServiceActor(envelope.CurrentSoap));
			}

			// Token: 0x0400067E RID: 1662
			private X509SecurityToken serviceX509Token;
		}

		// Token: 0x02000117 RID: 279
		protected class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
		{
			// Token: 0x0600092E RID: 2350 RVA: 0x00026E7C File Offset: 0x00025E7C
			public ServiceOutputFilter(AnonymousForCertificateAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x0600092F RID: 2351 RVA: 0x00026E88 File Offset: 0x00025E88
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
				AnonymousForCertificateAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<AnonymousForCertificateAssertion.CorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2011", new object[] { "AnonymousForCertificateAssertion" }));
				}
				SecurityToken token = correlationState.Token;
				response.Protect(envelope, security, token, token, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, null, null, null);
			}
		}
	}
}
