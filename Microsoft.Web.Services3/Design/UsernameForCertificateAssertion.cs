using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200013B RID: 315
	public class UsernameForCertificateAssertion : SecurityPolicyAssertion
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0002B67C File Offset: 0x0002A67C
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x0002B684 File Offset: 0x0002A684
		public TokenProvider<UsernameToken> UsernameTokenProvider
		{
			get
			{
				return this.usernameTokenProvider;
			}
			set
			{
				this.usernameTokenProvider = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0002B68D File Offset: 0x0002A68D
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x0002B695 File Offset: 0x0002A695
		public TokenProvider<X509SecurityToken> X509TokenProvider
		{
			get
			{
				return this.x509TokenProvider;
			}
			set
			{
				this.x509TokenProvider = value;
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002B6A6 File Offset: 0x0002A6A6
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (base.MessageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				throw new InvalidOperationException(SR.GetString("WSE2014"));
			}
			return new UsernameForCertificateAssertion.ClientInputFilter(this);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002B6D5 File Offset: 0x0002A6D5
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (base.MessageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				throw new InvalidOperationException(SR.GetString("WSE2014"));
			}
			return new UsernameForCertificateAssertion.ClientOutputFilter(this);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002B704 File Offset: 0x0002A704
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (base.MessageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				throw new InvalidOperationException(SR.GetString("WSE2014"));
			}
			return new UsernameForCertificateAssertion.ServiceInputFilter(this);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0002B733 File Offset: 0x0002A733
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (base.MessageProtectionOrder == MessageProtectionOrder.EncryptBeforeSign)
			{
				throw new InvalidOperationException(SR.GetString("WSE2014"));
			}
			return new UsernameForCertificateAssertion.ServiceOutputFilter(this);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002B764 File Offset: 0x0002A764
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("usernameForCertificateSecurity", base.GetType()));
			if (this.x509TokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions = this.x509TokenProvider.GetExtensions();
				if (extensions != null)
				{
					foreach (KeyValuePair<string, Type> keyValuePair in extensions)
					{
						list.Add(keyValuePair);
					}
				}
			}
			if (this.usernameTokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions2 = this.usernameTokenProvider.GetExtensions();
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

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002B83C File Offset: 0x0002A83C
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("usernameForCertificateSecurity");
			base.WriteAttributes(writer);
			if (this.usernameTokenProvider != null)
			{
				writer.WriteStartElement("clientToken");
				this.usernameTokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			if (this.x509TokenProvider != null)
			{
				writer.WriteStartElement("serviceToken");
				this.x509TokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			base.WriteElements(writer);
			writer.WriteEndElement();
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002B8C0 File Offset: 0x0002A8C0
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
			reader.ReadStartElement("usernameForCertificateSecurity");
			if (!isEmptyElement)
			{
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "clientToken")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<UsernameToken> tokenProvider = PolicyAssertion.CreateExtensionInstance<TokenProvider<UsernameToken>>(reader.Name, extensions);
					tokenProvider.ReadXml(reader, extensions);
					this.UsernameTokenProvider = tokenProvider;
					reader.ReadEndElement();
				}
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "serviceToken")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<X509SecurityToken> tokenProvider2 = PolicyAssertion.CreateExtensionInstance<TokenProvider<X509SecurityToken>>(reader.Name, extensions);
					tokenProvider2.ReadXml(reader, extensions);
					this.X509TokenProvider = tokenProvider2;
					reader.ReadEndElement();
				}
				base.ReadElements(reader, extensions);
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006B6 RID: 1718
		private TokenProvider<X509SecurityToken> x509TokenProvider;

		// Token: 0x040006B7 RID: 1719
		private TokenProvider<UsernameToken> usernameTokenProvider;

		// Token: 0x0200013C RID: 316
		protected class CorrelationState : SerializableTokenWrapper<EncryptedKeyToken>
		{
			// Token: 0x06000A24 RID: 2596 RVA: 0x0002B9AA File Offset: 0x0002A9AA
			public CorrelationState()
			{
			}

			// Token: 0x06000A25 RID: 2597 RVA: 0x0002B9B2 File Offset: 0x0002A9B2
			public CorrelationState(EncryptedKeyToken token)
				: base(token)
			{
			}
		}

		// Token: 0x0200013D RID: 317
		protected class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
		{
			// Token: 0x06000A26 RID: 2598 RVA: 0x0002B9BB File Offset: 0x0002A9BB
			public ClientInputFilter(UsernameForCertificateAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x06000A27 RID: 2599 RVA: 0x0002B9C4 File Offset: 0x0002A9C4
			public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
			{
				UsernameForCertificateAssertion.CorrelationState correlationState = context.OperationState.Get<UsernameForCertificateAssertion.CorrelationState>(this.GetServiceActor(context.Envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2010", new object[] { "UsernameForCertificateAssertion" }));
				}
				return new SecurityToken[] { correlationState.Token };
			}

			// Token: 0x06000A28 RID: 2600 RVA: 0x0002BA2C File Offset: 0x0002AA2C
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "UsernameForCertificateAssertion" }));
				}
				UsernameForCertificateAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<UsernameForCertificateAssertion.CorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2017"));
				}
				if (!response.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, typeof(X509SecurityToken), typeof(X509SecurityToken), null, correlationState.Token))
				{
					throw new SecurityFault(SR.GetString("WSE2005", new object[] { "UsernameForCertificateAssertion" }));
				}
			}
		}

		// Token: 0x0200013E RID: 318
		protected class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
		{
			// Token: 0x06000A29 RID: 2601 RVA: 0x0002BAFA File Offset: 0x0002AAFA
			public ServiceInputFilter(UsernameForCertificateAssertion assertion)
				: base(assertion)
			{
				if (assertion.X509TokenProvider != null)
				{
					this.x509Token = assertion.X509TokenProvider.GetToken();
				}
			}

			// Token: 0x06000A2A RID: 2602 RVA: 0x0002BB1C File Offset: 0x0002AB1C
			public override IEnumerable<SecurityToken> GetUnattachedTokens(SoapContext context)
			{
				return new SecurityToken[] { CredentialSet.ProvideServiceToken<X509SecurityToken>(this.x509Token, this.GetServiceActor(context.Envelope.CurrentSoap)) };
			}

			// Token: 0x06000A2B RID: 2603 RVA: 0x0002BB50 File Offset: 0x0002AB50
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "UsernameForCertificateAssertion" }));
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				UsernameToken usernameToken;
				if (!security.Tokens.TryGetUniqueToken<UsernameToken>(out usernameToken))
				{
					if (usernameToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "UsernameToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "UsernameToken" }));
				}
				else
				{
					if (usernameToken != null && usernameToken.PasswordOption == PasswordOption.SendNone)
					{
						throw new InvalidOperationException(SR.GetString("WSE2016"));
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
						X509SecurityToken x509SecurityToken = CredentialSet.ProvideServiceToken<X509SecurityToken>(this.x509Token, this.GetServiceActor(envelope.CurrentSoap));
						if (!encryptedKeyToken.IsEncryptedFor(x509SecurityToken))
						{
							throw new SecurityFault(SR.GetString("WSE2006"));
						}
						if (!request.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, false, typeof(X509SecurityToken), typeof(X509SecurityToken), typeof(UsernameToken), null))
						{
							throw new SecurityFault(SR.GetString("WSE2005", new object[] { "UsernameForCertificateAssertion" }));
						}
						envelope.Context.OperationState.Set<UsernameForCertificateAssertion.CorrelationState>(new UsernameForCertificateAssertion.CorrelationState(encryptedKeyToken));
						string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
						envelope.Context.Credentials.SetCredentials(new CredentialSet(usernameToken, x509SecurityToken), serviceActor);
						if (serviceActor == string.Empty)
						{
							envelope.Context.IdentityToken = usernameToken;
						}
						return;
					}
				}
			}

			// Token: 0x040006B8 RID: 1720
			private X509SecurityToken x509Token;
		}

		// Token: 0x0200013F RID: 319
		protected class ClientOutputFilter : SecureConversationClientSendSecurityFilter
		{
			// Token: 0x06000A2C RID: 2604 RVA: 0x0002BD4B File Offset: 0x0002AD4B
			public ClientOutputFilter(UsernameForCertificateAssertion assertion)
				: base(assertion)
			{
				if (assertion.X509TokenProvider != null)
				{
					this.x509Token = assertion.X509TokenProvider.GetToken();
				}
				if (assertion.UsernameTokenProvider != null)
				{
					this.upToken = assertion.UsernameTokenProvider.GetToken();
				}
			}

			// Token: 0x06000A2D RID: 2605 RVA: 0x0002BD88 File Offset: 0x0002AD88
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
				UsernameToken usernameToken = CredentialSet.ProvideClientToken<UsernameToken>(this.upToken, this.GetServiceActor(envelope.CurrentSoap));
				if (usernameToken != null && usernameToken.PasswordOption == PasswordOption.SendNone)
				{
					throw new InvalidOperationException(SR.GetString("WSE2016"));
				}
				security.Tokens.Add(usernameToken);
				EncryptedKeyToken encryptedKeyToken = new EncryptedKeyToken(CredentialSet.ProvideServiceToken<X509SecurityToken>(this.x509Token, this.GetServiceActor(envelope.CurrentSoap)));
				security.Tokens.Add(encryptedKeyToken);
				request.Protect(envelope, security, encryptedKeyToken, encryptedKeyToken, base.RequireDerivedKeys, base.MessageProtectionOrder, false, null, null, usernameToken);
				envelope.Context.OperationState.Set<UsernameForCertificateAssertion.CorrelationState>(new UsernameForCertificateAssertion.CorrelationState(encryptedKeyToken), this.GetServiceActor(envelope.CurrentSoap));
			}

			// Token: 0x040006B9 RID: 1721
			private UsernameToken upToken;

			// Token: 0x040006BA RID: 1722
			private X509SecurityToken x509Token;
		}

		// Token: 0x02000140 RID: 320
		protected class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
		{
			// Token: 0x06000A2E RID: 2606 RVA: 0x0002BE58 File Offset: 0x0002AE58
			public ServiceOutputFilter(UsernameForCertificateAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x06000A2F RID: 2607 RVA: 0x0002BE64 File Offset: 0x0002AE64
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
				UsernameForCertificateAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<UsernameForCertificateAssertion.CorrelationState>();
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2011", new object[] { "UsernameForCertificateAssertion" }));
				}
				response.Protect(envelope, security, correlationState.Token, correlationState.Token, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, null, null, null);
			}
		}
	}
}
