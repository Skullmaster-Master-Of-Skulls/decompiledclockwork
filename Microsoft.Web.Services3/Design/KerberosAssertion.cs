using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200011E RID: 286
	public class KerberosAssertion : SecurityPolicyAssertion
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x000277A1 File Offset: 0x000267A1
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x000277A9 File Offset: 0x000267A9
		public TokenProvider<KerberosToken> KerberosTokenProvider
		{
			get
			{
				return this.kerberosTokenProvider;
			}
			set
			{
				this.kerberosTokenProvider = value;
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x000277BA File Offset: 0x000267BA
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new KerberosAssertion.ClientInputFilter(this);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x000277D0 File Offset: 0x000267D0
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new KerberosAssertion.ClientOutputFilter(this);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000277E6 File Offset: 0x000267E6
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new KerberosAssertion.ServiceInputFilter(this);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x000277FC File Offset: 0x000267FC
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new KerberosAssertion.ServiceOutputFilter(this);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00027814 File Offset: 0x00026814
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("kerberosSecurity", base.GetType()));
			if (this.kerberosTokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions = this.kerberosTokenProvider.GetExtensions();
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

		// Token: 0x06000966 RID: 2406 RVA: 0x00027890 File Offset: 0x00026890
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("kerberosSecurity");
			base.WriteAttributes(writer);
			if (this.kerberosTokenProvider != null)
			{
				writer.WriteStartElement("token");
				this.kerberosTokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			base.WriteElements(writer);
			writer.WriteEndElement();
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x000278F0 File Offset: 0x000268F0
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
			reader.ReadStartElement("kerberosSecurity");
			if (!isEmptyElement)
			{
				if (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "token")
				{
					reader.ReadStartElement();
					reader.MoveToContent();
					TokenProvider<KerberosToken> tokenProvider = PolicyAssertion.CreateExtensionInstance<TokenProvider<KerberosToken>>(reader.Name, extensions);
					tokenProvider.ReadXml(reader, extensions);
					this.KerberosTokenProvider = tokenProvider;
					reader.ReadEndElement();
				}
				base.ReadElements(reader, extensions);
				reader.ReadEndElement();
			}
		}

		// Token: 0x04000690 RID: 1680
		private TokenProvider<KerberosToken> kerberosTokenProvider;

		// Token: 0x0200011F RID: 287
		protected class CorrelationState : SerializableTokenWrapper<KerberosToken>
		{
			// Token: 0x06000968 RID: 2408 RVA: 0x0002798D File Offset: 0x0002698D
			public CorrelationState()
			{
			}

			// Token: 0x06000969 RID: 2409 RVA: 0x00027995 File Offset: 0x00026995
			public CorrelationState(KerberosToken token)
				: base(token)
			{
			}
		}

		// Token: 0x02000120 RID: 288
		protected class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
		{
			// Token: 0x0600096A RID: 2410 RVA: 0x0002799E File Offset: 0x0002699E
			public ClientInputFilter(KerberosAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x0600096B RID: 2411 RVA: 0x000279A8 File Offset: 0x000269A8
			public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
			{
				KerberosAssertion.CorrelationState correlationState = context.OperationState.Get<KerberosAssertion.CorrelationState>(this.GetServiceActor(context.Envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new SecurityFault(SR.GetString("WSE2010", new object[] { "KerberosAssertion" }));
				}
				return new SecurityToken[] { correlationState.Token };
			}

			// Token: 0x0600096C RID: 2412 RVA: 0x00027A10 File Offset: 0x00026A10
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "KerberosAssertion" }));
				}
				if (response == null)
				{
					throw new ArgumentNullException("response");
				}
				KerberosAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<KerberosAssertion.CorrelationState>(this.GetServiceActor(envelope.CurrentSoap));
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2017"));
				}
				if (!response.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, typeof(KerberosToken), typeof(KerberosToken), null, correlationState.Token))
				{
					throw new SecurityFault(SR.GetString("WSE2005", new object[] { "KerberosAssertion" }));
				}
			}
		}

		// Token: 0x02000121 RID: 289
		protected class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
		{
			// Token: 0x0600096D RID: 2413 RVA: 0x00027AEC File Offset: 0x00026AEC
			public ServiceInputFilter(KerberosAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x0600096E RID: 2414 RVA: 0x00027AF8 File Offset: 0x00026AF8
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault(SR.GetString("WSE2009", new object[] { "KerberosAssertion" }));
				}
				if (request == null)
				{
					throw new ArgumentNullException("request");
				}
				KerberosToken kerberosToken;
				if (!security.Tokens.TryGetUniqueToken<KerberosToken>(out kerberosToken))
				{
					if (kerberosToken == null)
					{
						throw new SecurityFault(SR.GetString("WSE2008", new object[] { "KerberosToken" }));
					}
					throw new SecurityFault(SR.GetString("WSE2007", new object[] { "KerberosToken" }));
				}
				else
				{
					if (!request.AreRequirementsSatisfied(this, envelope, security, base.RequireDerivedKeys, base.MessageProtectionOrder, false, typeof(KerberosToken), typeof(KerberosToken), null, null))
					{
						throw new SecurityFault(SR.GetString("WSE2005", new object[] { "KerberosAssertion" }));
					}
					envelope.Context.OperationState.Set<KerberosAssertion.CorrelationState>(new KerberosAssertion.CorrelationState(kerberosToken));
					string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
					envelope.Context.Credentials.SetCredentials(new CredentialSet(kerberosToken), serviceActor);
					if (serviceActor == string.Empty)
					{
						envelope.Context.IdentityToken = kerberosToken;
					}
					return;
				}
			}
		}

		// Token: 0x02000122 RID: 290
		protected class ClientOutputFilter : SecureConversationClientSendSecurityFilter
		{
			// Token: 0x0600096F RID: 2415 RVA: 0x00027C3F File Offset: 0x00026C3F
			public ClientOutputFilter(KerberosAssertion assertion)
				: base(assertion)
			{
				if (assertion.KerberosTokenProvider != null)
				{
					this.provider = assertion.KerberosTokenProvider;
				}
			}

			// Token: 0x06000970 RID: 2416 RVA: 0x00027C5C File Offset: 0x00026C5C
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
				if (this.provider != null)
				{
					this.kerberosToken = this.provider.GetToken();
				}
				KerberosToken kerberosToken = CredentialSet.ProvideClientToken<KerberosToken>(this.kerberosToken, this.GetServiceActor(envelope.CurrentSoap));
				security.Tokens.Add(kerberosToken);
				request.Protect(envelope, security, kerberosToken, kerberosToken, base.RequireDerivedKeys, base.MessageProtectionOrder, false, null, null, null);
				envelope.Context.OperationState.Set<KerberosAssertion.CorrelationState>(new KerberosAssertion.CorrelationState(kerberosToken), this.GetServiceActor(envelope.CurrentSoap));
			}

			// Token: 0x04000691 RID: 1681
			private KerberosToken kerberosToken;

			// Token: 0x04000692 RID: 1682
			private TokenProvider<KerberosToken> provider;
		}

		// Token: 0x02000123 RID: 291
		protected class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
		{
			// Token: 0x06000971 RID: 2417 RVA: 0x00027D0E File Offset: 0x00026D0E
			public ServiceOutputFilter(KerberosAssertion assertion)
				: base(assertion)
			{
			}

			// Token: 0x06000972 RID: 2418 RVA: 0x00027D18 File Offset: 0x00026D18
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
				KerberosAssertion.CorrelationState correlationState = envelope.Context.OperationState.Get<KerberosAssertion.CorrelationState>();
				if (correlationState == null || correlationState.Token == null)
				{
					throw new InvalidOperationException(SR.GetString("WSE2011", new object[] { "KerberosAssertion" }));
				}
				response.Protect(envelope, security, correlationState.Token, correlationState.Token, base.RequireDerivedKeys, base.MessageProtectionOrder, base.RequireSignatureConfirmation, null, null, null);
			}
		}
	}
}
