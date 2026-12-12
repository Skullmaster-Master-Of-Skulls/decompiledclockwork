using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000141 RID: 321
	public class UsernameOverTransportAssertion : PolicyAssertion
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0002BF00 File Offset: 0x0002AF00
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0002BF08 File Offset: 0x0002AF08
		public string ServiceActor
		{
			get
			{
				return this.serviceActor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.serviceActor = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0002BF1F File Offset: 0x0002AF1F
		// (set) Token: 0x06000A33 RID: 2611 RVA: 0x0002BF27 File Offset: 0x0002AF27
		public string ClientActor
		{
			get
			{
				return this.clientActor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.clientActor = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002BF3E File Offset: 0x0002AF3E
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x0002BF46 File Offset: 0x0002AF46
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

		// Token: 0x06000A36 RID: 2614 RVA: 0x0002BF4F File Offset: 0x0002AF4F
		public UsernameOverTransportAssertion()
		{
			this.serviceActor = string.Empty;
			this.clientActor = string.Empty;
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002BF6D File Offset: 0x0002AF6D
		public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new UsernameOverTransportAssertion.ClientInputFilter(this);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002BF83 File Offset: 0x0002AF83
		public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new UsernameOverTransportAssertion.ClientOutputFilter(this);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002BF99 File Offset: 0x0002AF99
		public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new UsernameOverTransportAssertion.ServiceInputFilter(this);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002BFAF File Offset: 0x0002AFAF
		public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return new UsernameOverTransportAssertion.ServiceOutputFilter(this);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002BFC8 File Offset: 0x0002AFC8
		public override IEnumerable<KeyValuePair<string, Type>> GetExtensions()
		{
			List<KeyValuePair<string, Type>> list = new List<KeyValuePair<string, Type>>();
			list.Add(new KeyValuePair<string, Type>("usernameOverTransportSecurity", base.GetType()));
			if (this.usernameTokenProvider != null)
			{
				IEnumerable<KeyValuePair<string, Type>> extensions = this.usernameTokenProvider.GetExtensions();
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

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002C044 File Offset: 0x0002B044
		public override void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("usernameOverTransportSecurity");
			if (this.serviceActor != null && this.serviceActor.Length > 0)
			{
				writer.WriteAttributeString("serviceActor", this.serviceActor);
			}
			if (this.clientActor != null && this.clientActor.Length > 0)
			{
				writer.WriteAttributeString("clientActor", this.clientActor);
			}
			if (this.usernameTokenProvider != null)
			{
				writer.WriteStartElement("clientToken");
				this.usernameTokenProvider.WriteXml(writer);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002C0E4 File Offset: 0x0002B0E4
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
			PolicyAssertion.TryGetAttribute<string>(reader, "serviceActor", ref this.serviceActor);
			PolicyAssertion.TryGetAttribute<string>(reader, "clientActor", ref this.clientActor);
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("usernameOverTransportSecurity");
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
				reader.ReadEndElement();
			}
		}

		// Token: 0x040006BB RID: 1723
		private string serviceActor;

		// Token: 0x040006BC RID: 1724
		private string clientActor;

		// Token: 0x040006BD RID: 1725
		private TokenProvider<UsernameToken> usernameTokenProvider;

		// Token: 0x02000142 RID: 322
		protected class ServiceInputFilter : ReceiveSecurityFilter
		{
			// Token: 0x06000A3E RID: 2622 RVA: 0x0002C196 File Offset: 0x0002B196
			public ServiceInputFilter(UsernameOverTransportAssertion assertion)
				: base(assertion.serviceActor, false)
			{
			}

			// Token: 0x06000A3F RID: 2623 RVA: 0x0002C1A8 File Offset: 0x0002B1A8
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new SecurityFault("Security requirements are not satisfied because the security header is not present in the incoming message.");
				}
				UsernameToken usernameToken;
				if (security.Tokens.TryGetUniqueToken<UsernameToken>(out usernameToken))
				{
					string serviceActor = this.GetServiceActor(envelope.CurrentSoap);
					envelope.Context.Credentials.SetCredentials(new CredentialSet(usernameToken), serviceActor);
					if (serviceActor == string.Empty)
					{
						envelope.Context.IdentityToken = usernameToken;
					}
					return;
				}
				if (usernameToken == null)
				{
					throw new SecurityFault("UsernameToken is expected but not present in the security header of the incoming message.");
				}
				throw new SecurityFault("More than one UsernameToken is present in the security header of the incoming message, but only one was expected.");
			}
		}

		// Token: 0x02000143 RID: 323
		protected class ClientInputFilter : ReceiveSecurityFilter
		{
			// Token: 0x06000A40 RID: 2624 RVA: 0x0002C237 File Offset: 0x0002B237
			public ClientInputFilter(UsernameOverTransportAssertion assertion)
				: base(assertion.serviceActor, true, assertion.clientActor)
			{
			}

			// Token: 0x06000A41 RID: 2625 RVA: 0x0002C24C File Offset: 0x0002B24C
			public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security)
			{
			}
		}

		// Token: 0x02000144 RID: 324
		protected class ClientOutputFilter : SendSecurityFilter
		{
			// Token: 0x06000A42 RID: 2626 RVA: 0x0002C24E File Offset: 0x0002B24E
			public ClientOutputFilter(UsernameOverTransportAssertion assertion)
				: base(assertion.serviceActor, true)
			{
				if (assertion.UsernameTokenProvider != null)
				{
					this.upToken = assertion.UsernameTokenProvider.GetToken();
				}
			}

			// Token: 0x06000A43 RID: 2627 RVA: 0x0002C278 File Offset: 0x0002B278
			public override void SecureMessage(SoapEnvelope envelope, Security security)
			{
				if (envelope == null)
				{
					throw new ArgumentNullException("envelope");
				}
				if (security == null)
				{
					throw new ArgumentNullException("security");
				}
				security.Tokens.Add(CredentialSet.ProvideClientToken<UsernameToken>(this.upToken, this.GetServiceActor(envelope.CurrentSoap)));
			}

			// Token: 0x040006BE RID: 1726
			private UsernameToken upToken;
		}

		// Token: 0x02000145 RID: 325
		protected class ServiceOutputFilter : SendSecurityFilter
		{
			// Token: 0x06000A44 RID: 2628 RVA: 0x0002C2C4 File Offset: 0x0002B2C4
			public ServiceOutputFilter(UsernameOverTransportAssertion assertion)
				: base(assertion.serviceActor, false, assertion.clientActor)
			{
			}

			// Token: 0x06000A45 RID: 2629 RVA: 0x0002C2D9 File Offset: 0x0002B2D9
			public override void SecureMessage(SoapEnvelope envelope, Security security)
			{
			}
		}
	}
}
