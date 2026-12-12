using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000165 RID: 357
	public class CredentialSet : IXmlSerializable
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x0002FFFC File Offset: 0x0002EFFC
		public CredentialSet()
		{
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0003001A File Offset: 0x0002F01A
		public CredentialSet(SecurityToken clientToken)
		{
			this.SetClientToken<SecurityToken>(clientToken);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00030040 File Offset: 0x0002F040
		public CredentialSet(SecurityToken clientToken, SecurityToken serviceToken)
		{
			if (clientToken != null)
			{
				this.SetClientToken<SecurityToken>(clientToken);
			}
			if (serviceToken != null)
			{
				this.SetServiceToken<SecurityToken>(serviceToken);
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00030074 File Offset: 0x0002F074
		public TSecurityToken SetClientToken<TSecurityToken>(TSecurityToken token) where TSecurityToken : SecurityToken
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			Type type = token.GetType();
			SecurityToken securityToken = null;
			if (this.clientTokens.ContainsKey(type))
			{
				securityToken = this.clientTokens[type];
			}
			this.clientTokens[type] = token;
			return (TSecurityToken)((object)securityToken);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x000300D8 File Offset: 0x0002F0D8
		public TSecurityToken GetClientToken<TSecurityToken>() where TSecurityToken : SecurityToken
		{
			Type typeFromHandle = typeof(TSecurityToken);
			if (this.clientTokens.ContainsKey(typeFromHandle))
			{
				return (TSecurityToken)((object)this.clientTokens[typeFromHandle]);
			}
			return default(TSecurityToken);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00030119 File Offset: 0x0002F119
		public IEnumerable<SecurityToken> GetClientTokens()
		{
			return this.clientTokens.Values;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00030128 File Offset: 0x0002F128
		public TSecurityToken SetServiceToken<TSecurityToken>(TSecurityToken token) where TSecurityToken : SecurityToken
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			Type type = token.GetType();
			SecurityToken securityToken = null;
			if (this.serviceTokens.ContainsKey(type))
			{
				securityToken = this.serviceTokens[type];
			}
			this.serviceTokens[type] = token;
			return (TSecurityToken)((object)securityToken);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0003018B File Offset: 0x0002F18B
		public IEnumerable<SecurityToken> GetServiceTokens()
		{
			return this.serviceTokens.Values;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00030198 File Offset: 0x0002F198
		public TSecurityToken GetServiceToken<TSecurityToken>() where TSecurityToken : SecurityToken
		{
			Type typeFromHandle = typeof(TSecurityToken);
			if (this.serviceTokens.ContainsKey(typeFromHandle))
			{
				return (TSecurityToken)((object)this.serviceTokens[typeFromHandle]);
			}
			return default(TSecurityToken);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x000301DC File Offset: 0x0002F1DC
		internal SecurityToken GetUniqueClientToken()
		{
			if (this.clientTokens.Values.Count == 1)
			{
				using (Dictionary<Type, SecurityToken>.KeyCollection.Enumerator enumerator = this.clientTokens.Keys.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						Type type = enumerator.Current;
						return this.clientTokens[type];
					}
				}
				return null;
			}
			if (this.clientTokens.Values.Count == 0)
			{
				return null;
			}
			throw new InvalidOperationException("Cannot determine unique client token. More than one client token is set in the CredentialSet.");
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00030274 File Offset: 0x0002F274
		internal SecurityToken GetUniqueServiceToken()
		{
			if (this.serviceTokens.Values.Count == 1)
			{
				using (Dictionary<Type, SecurityToken>.KeyCollection.Enumerator enumerator = this.serviceTokens.Keys.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						Type type = enumerator.Current;
						return this.serviceTokens[type];
					}
				}
				return null;
			}
			if (this.serviceTokens.Values.Count == 0)
			{
				return null;
			}
			throw new InvalidOperationException("Cannot determine unique service token. More than one service token is set in the CredentialSet.");
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0003030C File Offset: 0x0002F30C
		internal static TSecurityToken ProvideClientToken<TSecurityToken>(TSecurityToken token, string actor) where TSecurityToken : SecurityToken
		{
			if (token != null)
			{
				return token;
			}
			TSecurityToken tsecurityToken = default(TSecurityToken);
			if (actor != null && SoapContext.Current != null)
			{
				CredentialSet credentialSet = SoapContext.Current.Credentials[actor];
				tsecurityToken = credentialSet.GetClientToken<TSecurityToken>();
			}
			if (tsecurityToken == default(TSecurityToken))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unable to determine client token to use. Client token type requested was '{0}'. The token must be provided either through policy by specifying the token in the policy assertion or through code by calling WebServicesClientProtocol.SetCredentials or using properties on the SoapContext.Credentials.", new object[] { typeof(TSecurityToken).ToString() }));
			}
			return tsecurityToken;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00030394 File Offset: 0x0002F394
		internal static TSecurityToken ProvideServiceToken<TSecurityToken>(TSecurityToken token, string actor) where TSecurityToken : SecurityToken
		{
			if (token != null)
			{
				return token;
			}
			TSecurityToken tsecurityToken = default(TSecurityToken);
			if (actor != null && SoapContext.Current != null)
			{
				CredentialSet credentialSet = SoapContext.Current.Credentials[actor];
				tsecurityToken = credentialSet.GetServiceToken<TSecurityToken>();
			}
			if (tsecurityToken == default(TSecurityToken))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unable to determine service token to use. Service token type requested was '{0}'. The token must be provided either through policy by specifying the token in the policy assertion or through code by calling WebServicesClientProtocol.SetCredentials or using properties on the SoapContext.Credentials.", new object[] { typeof(TSecurityToken).ToString() }));
			}
			return tsecurityToken;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0003041C File Offset: 0x0002F41C
		public void WriteXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("credentialSet");
			this.WriteTokens(writer, "clientTokens", this.clientTokens);
			this.WriteTokens(writer, "serviceTokens", this.serviceTokens);
			writer.WriteEndElement();
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0003046C File Offset: 0x0002F46C
		private void WriteTokens(XmlWriter writer, string element, Dictionary<Type, SecurityToken> tokens)
		{
			writer.WriteStartElement(element);
			foreach (Type type in tokens.Keys)
			{
				SecurityToken securityToken = tokens[type];
				new SerializableTokenWrapper<SecurityToken>().WriteToken(writer, securityToken);
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000304DC File Offset: 0x0002F4DC
		public void ReadXml(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement("credentialSet");
			this.ReadTokens(reader, "clientTokens", this.clientTokens);
			this.ReadTokens(reader, "serviceTokens", this.serviceTokens);
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00030538 File Offset: 0x0002F538
		private void ReadTokens(XmlReader reader, string element, Dictionary<Type, SecurityToken> tokens)
		{
			bool isEmptyElement = reader.IsEmptyElement;
			reader.ReadStartElement(element);
			while (reader.MoveToContent() == XmlNodeType.Element)
			{
				SecurityToken securityToken = new SerializableTokenWrapper<SecurityToken>().ReadToken(reader);
				if (securityToken != null)
				{
					tokens[securityToken.GetType()] = securityToken;
				}
			}
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00030583 File Offset: 0x0002F583
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x04000716 RID: 1814
		private Dictionary<Type, SecurityToken> clientTokens = new Dictionary<Type, SecurityToken>();

		// Token: 0x04000717 RID: 1815
		private Dictionary<Type, SecurityToken> serviceTokens = new Dictionary<Type, SecurityToken>();
	}
}
