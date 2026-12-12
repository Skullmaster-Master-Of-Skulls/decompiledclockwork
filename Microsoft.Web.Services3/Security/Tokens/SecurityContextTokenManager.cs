using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000237 RID: 567
	public class SecurityContextTokenManager : IssuedTokenManager
	{
		// Token: 0x060010CC RID: 4300 RVA: 0x000491AB File Offset: 0x000481AB
		public SecurityContextTokenManager()
		{
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x000491BE File Offset: 0x000481BE
		public SecurityContextTokenManager(XmlNodeList configData)
			: base(configData)
		{
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x000491D4 File Offset: 0x000481D4
		public override void CacheSecurityToken(SecurityToken token)
		{
			SecurityContextToken securityContextToken = token as SecurityContextToken;
			if (securityContextToken != null)
			{
				this.EnsureCache();
				this.TokenCache.Add(securityContextToken.Identifier, securityContextToken);
			}
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00049204 File Offset: 0x00048204
		public override void CancelTokenFromIssuer(IssuedToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			SecurityContextToken securityContextToken = cancelTarget as SecurityContextToken;
			if (securityContextToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2417"), "cancelTarget");
			}
			EndpointReference tokenIssuer = securityContextToken.TokenIssuer;
			if (tokenIssuer == null)
			{
				throw new ArgumentException("The cancel target must contain token issuer in order to be cancelled", "cancelTarget");
			}
			SecurityContextTokenServiceClient securityContextTokenServiceClient = new SecurityContextTokenServiceClient(tokenIssuer);
			securityContextTokenServiceClient.SetPolicy(SecurityContextTokenManager.RstCancelSctPolicyAssertion.PolicyInstance);
			securityContextTokenServiceClient.SoapVersion = cancelTarget.SoapVersion;
			SoapContext soapContext = SoapContext.Current;
			AppliesTo appliesTo = securityContextToken.AppliesTo;
			if (appliesTo != null && tokenIssuer.Equals(appliesTo) && soapContext != null)
			{
				SoapHttpOutputChannel soapHttpOutputChannel = securityContextTokenServiceClient.Channel as SoapHttpOutputChannel;
				if (soapHttpOutputChannel != null)
				{
					SoapHttpOutputChannel soapHttpOutputChannel2 = soapContext.Channel as SoapHttpOutputChannel;
					HttpWebRequest httpWebRequest = soapContext.WebRequest as HttpWebRequest;
					if (soapHttpOutputChannel2 != null)
					{
						soapHttpOutputChannel.Options.ImportFrom(soapHttpOutputChannel2.Options);
					}
					else if (httpWebRequest != null)
					{
						soapHttpOutputChannel.Options.ImportFrom(httpWebRequest);
					}
				}
			}
			securityContextTokenServiceClient.CancelSecurityContextToken(securityContextToken);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000492F8 File Offset: 0x000482F8
		private byte[] ComputeHash(XmlElement element)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(element.InnerXml);
			return SHA1.Create().ComputeHash(bytes);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00049324 File Offset: 0x00048324
		public virtual XmlElement EncryptTokenInfo(SecurityContextToken sct, XmlDocument document)
		{
			if (sct == null)
			{
				throw new ArgumentNullException("sct");
			}
			if (sct.KeyBytes == null || sct.KeyBytes.Length == 0)
			{
				throw new ArgumentException(SR.GetString("WSE2420"), "sct");
			}
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement tokenInfoData = this.GetTokenInfoData(sct, document);
			if (tokenInfoData == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE598"));
			}
			XmlElement xmlElement = this.EncodeTokenInfo(sct, document, tokenInfoData);
			if (xmlElement == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE599"));
			}
			return xmlElement;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x000493B0 File Offset: 0x000483B0
		protected virtual XmlElement GetTokenInfoData(SecurityContextToken sct, XmlDocument document)
		{
			if (sct == null)
			{
				throw new ArgumentNullException("sct");
			}
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (sct.BaseToken is KerberosToken)
			{
				throw new InvalidOperationException(SR.GetString("WSE596"));
			}
			XmlElement xmlElement = document.CreateElement("p", "TokenInfo", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
			XmlAttribute xmlAttribute = document.CreateAttribute("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			xmlAttribute.InnerText = "Id-" + Guid.NewGuid().ToString();
			xmlElement.Attributes.Append(xmlAttribute);
			XmlElement xmlElement2 = document.CreateElement("p", "Key", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
			xmlElement2.InnerText = Convert.ToBase64String(sct.KeyBytes);
			xmlElement.AppendChild(xmlElement2);
			xmlElement.AppendChild(sct.LifeTime.GetXml(document));
			if (sct.BaseToken != null)
			{
				xmlElement.AppendChild(sct.BaseToken.GetXml(document));
			}
			XmlElement xmlElement3 = document.CreateElement("p", "Hash", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
			xmlElement3.InnerText = Convert.ToBase64String(this.ComputeHash(xmlElement));
			xmlElement.AppendChild(xmlElement3);
			return xmlElement;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x000494E4 File Offset: 0x000484E4
		protected virtual XmlElement EncodeTokenInfo(SecurityContextToken sct, XmlDocument document, XmlElement tokenInfo)
		{
			if (sct.ServiceToken != null)
			{
				XmlElement xmlElement = document.CreateElement("p", "EncodedElement", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
				EncryptedData encryptedData = new EncryptedData(sct.ServiceToken);
				encryptedData.KeyInfo = sct.ServiceToken.UnattachedReference;
				tokenInfo.InnerXml = encryptedData.EncryptContent(document, tokenInfo, "Enc-" + Guid.NewGuid().ToString()).OuterXml;
				if (encryptedData.EncryptedKey != null)
				{
					xmlElement.AppendChild(encryptedData.EncryptedKey.GetXml(document));
				}
				xmlElement.AppendChild(tokenInfo);
				return xmlElement;
			}
			XmlElement xmlElement2 = document.CreateElement("p", "EncodedData", "http://schemas.microsoft.com/wse/2005/03/StatefulSCT");
			byte[] bytes = new UTF8Encoding().GetBytes(tokenInfo.OuterXml);
			byte[] array = new DataProtectionSecurityStateEncoder().EncodeSecurityState(bytes);
			xmlElement2.InnerText = Convert.ToBase64String(array);
			return xmlElement2;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x000495C8 File Offset: 0x000485C8
		protected virtual XmlElement DecodeTokenInfo(XmlElement encodedTokenInfo)
		{
			if (encodedTokenInfo.NamespaceURI == "http://schemas.microsoft.com/wse/2005/03/StatefulSCT" && encodedTokenInfo.LocalName == "EncodedElement")
			{
				if (encodedTokenInfo.ChildNodes.Count < 1)
				{
					throw new SecurityFormatException(SR.GetString("WSE2419"));
				}
				UnattachedTokens unattachedTokens;
				if (SoapContext.Current != null)
				{
					unattachedTokens = SoapContext.Current.MessageState.Set<UnattachedTokens>(null);
				}
				else
				{
					unattachedTokens = null;
				}
				XmlElement targetElement;
				try
				{
					if (encodedTokenInfo.FirstChild.NextSibling == null || encodedTokenInfo.FirstChild.NextSibling.FirstChild == null)
					{
						throw new SecurityFormatException(SR.GetString("WSE2419"));
					}
					EncryptedData encryptedData;
					if (encodedTokenInfo.FirstChild.LocalName == "EncryptedKey" && encodedTokenInfo.FirstChild.NamespaceURI == "http://www.w3.org/2001/04/xmlenc#")
					{
						EncryptedKey encryptedKey = new EncryptedKey(encodedTokenInfo.FirstChild as XmlElement);
						encryptedData = new EncryptedData(encodedTokenInfo.FirstChild.NextSibling.FirstChild as XmlElement, encryptedKey);
					}
					else
					{
						encryptedData = new EncryptedData(encodedTokenInfo.FirstChild.NextSibling.FirstChild as XmlElement);
					}
					encryptedData.Decrypt();
					targetElement = encryptedData.TargetElement;
				}
				finally
				{
					if (SoapContext.Current != null && unattachedTokens != null)
					{
						SoapContext.Current.MessageState.Set<UnattachedTokens>(unattachedTokens);
					}
				}
				return targetElement;
			}
			else
			{
				if (encodedTokenInfo.NamespaceURI == "http://schemas.microsoft.com/wse/2005/03/StatefulSCT" && encodedTokenInfo.LocalName == "EncodedData")
				{
					byte[] array = Convert.FromBase64String(encodedTokenInfo.InnerText);
					byte[] array2 = new DataProtectionSecurityStateEncoder().DecodeSecurityState(array);
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(new UTF8Encoding().GetString(array2));
					return xmlDocument.DocumentElement;
				}
				throw new SecurityFormatException(SR.GetString("WSE2418"));
			}
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00049794 File Offset: 0x00048794
		public virtual void DecryptTokenInfo(SecurityContextToken sct, XmlElement encodedData)
		{
			if (sct == null)
			{
				throw new ArgumentNullException("sct");
			}
			if (encodedData == null)
			{
				throw new ArgumentNullException("encodedData");
			}
			XmlElement xmlElement = this.DecodeTokenInfo(encodedData);
			if (xmlElement == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE3001"));
			}
			this.LoadTokenInfoData(sct, xmlElement);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x000497E0 File Offset: 0x000487E0
		protected virtual void LoadTokenInfoData(SecurityContextToken sct, XmlElement tokenInfo)
		{
			if (tokenInfo == null)
			{
				throw new ArgumentNullException("tokenInfo");
			}
			if (tokenInfo.NamespaceURI != "http://schemas.microsoft.com/wse/2005/03/StatefulSCT" || tokenInfo.LocalName != "TokenInfo")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "TokenInfo", tokenInfo.LocalName, tokenInfo.NamespaceURI }));
			}
			byte[] array = null;
			SecurityToken securityToken = null;
			LifeTime lifeTime = null;
			XmlElement xmlElement = null;
			foreach (object obj in tokenInfo.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "Hash" && xmlNode.NamespaceURI == "http://schemas.microsoft.com/wse/2005/03/StatefulSCT")
				{
					xmlElement = xmlNode as XmlElement;
				}
			}
			if (xmlElement == null)
			{
				throw new ArgumentException(SR.GetString("WSE588"));
			}
			tokenInfo.RemoveChild(xmlElement);
			byte[] array2 = Convert.FromBase64String(xmlElement.InnerText);
			byte[] array3 = this.ComputeHash(tokenInfo);
			if (!Utility.CompareArray(array2, array3))
			{
				throw new ArgumentException(SR.GetString("WSE588"));
			}
			foreach (object obj2 in tokenInfo.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj2;
				if (xmlNode2 is XmlElement)
				{
					XmlElement xmlElement2 = xmlNode2 as XmlElement;
					string namespaceURI;
					if ((namespaceURI = xmlElement2.NamespaceURI) != null)
					{
						string localName2;
						if (!(namespaceURI == "http://schemas.microsoft.com/wse/2005/03/StatefulSCT"))
						{
							if (namespaceURI == "http://schemas.xmlsoap.org/ws/2005/02/trust")
							{
								string localName;
								if ((localName = xmlElement2.LocalName) != null && localName == "Lifetime")
								{
									if (lifeTime != null)
									{
										throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "TokenInfo", "Lifetime" }));
									}
									lifeTime = new LifeTime(xmlElement2);
									continue;
								}
								else
								{
									if (securityToken != null)
									{
										throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "TokenInfo", xmlElement2.LocalName }));
									}
									securityToken = SecurityTokenManager.GetTokenFromXml(xmlElement2);
									continue;
								}
							}
						}
						else if ((localName2 = xmlElement2.LocalName) != null && localName2 == "Key")
						{
							if (array != null)
							{
								throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "TokenInfo", "Key" }));
							}
							if (xmlElement2.InnerText.Length == 0)
							{
								throw new SecurityFormatException(SR.GetString("WSE2423"));
							}
							array = Convert.FromBase64String(xmlElement2.InnerText);
							continue;
						}
						else
						{
							if (securityToken != null)
							{
								throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "TokenInfo", xmlElement2.LocalName }));
							}
							securityToken = SecurityTokenManager.GetTokenFromXml(xmlElement2);
							continue;
						}
					}
					if (securityToken != null)
					{
						throw new SecurityFormatException(SR.GetString("WSE001", new object[] { "TokenInfo", xmlElement2.LocalName }));
					}
					securityToken = SecurityTokenManager.GetTokenFromXml(xmlElement2);
				}
			}
			if (array == null)
			{
				throw new SecurityFormatException(SR.GetString("WSE2421"));
			}
			if (lifeTime == null)
			{
				throw new SecurityFormatException(SR.GetString("WSE2422"));
			}
			sct.KeyBytes = array;
			sct.LifeTime = lifeTime;
			if (securityToken != null)
			{
				sct.BaseToken = securityToken;
			}
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00049B90 File Offset: 0x00048B90
		private void EnsureCache()
		{
			if (this.TokenCache == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE045"));
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00049BAC File Offset: 0x00048BAC
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			SecurityContextToken securityContextToken = new SecurityContextToken(element);
			if (securityContextToken.Identifier == null)
			{
				throw new SecurityFormatException(SR.GetString("WSE025", new object[] { "SecurityContextToken", "Identifier" }));
			}
			this.EnsureCache();
			SecurityContextToken securityContextToken2 = this.TokenCache[securityContextToken.Identifier] as SecurityContextToken;
			SecurityToken securityToken;
			if (securityContextToken2 != null)
			{
				securityContextToken2.Id = securityContextToken.Id;
				securityToken = securityContextToken2;
			}
			else
			{
				securityToken = securityContextToken;
			}
			return securityToken;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00049C28 File Offset: 0x00048C28
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			this.EnsureCache();
			SecurityContextToken securityContextToken = null;
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					SecurityTokenReference securityTokenReference = keyInfoClause as SecurityTokenReference;
					if (securityTokenReference.Reference != null)
					{
						securityContextToken = this.TokenCache[securityTokenReference.Reference] as SecurityContextToken;
					}
				}
				if (securityContextToken != null)
				{
					break;
				}
			}
			return securityContextToken;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00049CC0 File Offset: 0x00048CC0
		public override IssuedToken RequestTokenFromIssuer(EndpointReference tokenIssuer, string tokenType, AppliesTo appliesTo, Policy policy, SoapProtocolVersion soapVersion, StateManager messageState, StateManager operationState, StateManager sessionState)
		{
			if (tokenIssuer == null)
			{
				throw new ArgumentNullException("tokenIssuer");
			}
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			if (tokenType != "http://schemas.xmlsoap.org/ws/2005/02/sc/sct")
			{
				throw new ArgumentException("Unsupported token type", "tokenType");
			}
			SecurityContextTokenServiceClient securityContextTokenServiceClient = new SecurityContextTokenServiceClient(tokenIssuer);
			securityContextTokenServiceClient.SoapVersion = soapVersion;
			securityContextTokenServiceClient.SetPolicy(policy);
			securityContextTokenServiceClient.RequestSoapContext.MessageState = new StateManager(messageState);
			securityContextTokenServiceClient.RequestSoapContext.OperationState = new StateManager(operationState);
			securityContextTokenServiceClient.RequestSoapContext.SessionState = new StateManager(sessionState);
			SecurityContextToken securityContextToken = securityContextTokenServiceClient.IssueSecurityContextToken(appliesTo);
			securityContextToken.SoapVersion = soapVersion;
			return securityContextToken;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00049D74 File Offset: 0x00048D74
		public override void RemoveSecurityTokenFromCache(SecurityToken token)
		{
			SecurityContextToken securityContextToken = token as SecurityContextToken;
			if (securityContextToken != null)
			{
				this.EnsureCache();
				this.TokenCache.Remove(securityContextToken.Identifier);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x00049DA2 File Offset: 0x00048DA2
		public override string TokenType
		{
			get
			{
				return "http://schemas.xmlsoap.org/ws/2005/02/sc/sct";
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00049DAC File Offset: 0x00048DAC
		protected virtual ISecurityTokenCache TokenCache
		{
			get
			{
				if (this._cache == null)
				{
					lock (this._lock)
					{
						if (this._cache == null)
						{
							this._cache = new MRUSecurityTokenCache(base.CacheLimit);
						}
					}
				}
				return this._cache;
			}
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00049E08 File Offset: 0x00048E08
		public override void VerifyToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			SecurityContextToken securityContextToken = token as SecurityContextToken;
			if (securityContextToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2424") + typeof(SecurityContextToken).FullName, "token");
			}
			securityContextToken.CheckValid();
		}

		// Token: 0x04000991 RID: 2449
		internal const string Prefix = "p";

		// Token: 0x04000992 RID: 2450
		internal const string Cookie = "Cookie";

		// Token: 0x04000993 RID: 2451
		internal const string Key = "Key";

		// Token: 0x04000994 RID: 2452
		internal const string TokenInfo = "TokenInfo";

		// Token: 0x04000995 RID: 2453
		internal const string EncodedData = "EncodedData";

		// Token: 0x04000996 RID: 2454
		internal const string Hash = "Hash";

		// Token: 0x04000997 RID: 2455
		internal const string EncodedElement = "EncodedElement";

		// Token: 0x04000998 RID: 2456
		internal const string NamespaceUri = "http://schemas.microsoft.com/wse/2005/03/StatefulSCT";

		// Token: 0x04000999 RID: 2457
		private ISecurityTokenCache _cache;

		// Token: 0x0400099A RID: 2458
		private object _lock = new object();

		// Token: 0x02000238 RID: 568
		private class RstCancelSctPolicyAssertion : SecurityPolicyAssertion
		{
			// Token: 0x17000441 RID: 1089
			// (get) Token: 0x060010DF RID: 4319 RVA: 0x00049E5C File Offset: 0x00048E5C
			public static Policy PolicyInstance
			{
				get
				{
					if (SecurityContextTokenManager.RstCancelSctPolicyAssertion.policyInstance == null)
					{
						SecurityContextTokenManager.RstCancelSctPolicyAssertion.policyInstance = new Policy(new PolicyAssertion[] { SecurityContextTokenManager.RstCancelSctPolicyAssertion.Instance });
					}
					return SecurityContextTokenManager.RstCancelSctPolicyAssertion.policyInstance;
				}
			}

			// Token: 0x17000442 RID: 1090
			// (get) Token: 0x060010E0 RID: 4320 RVA: 0x00049E8F File Offset: 0x00048E8F
			public static SecurityPolicyAssertion Instance
			{
				get
				{
					if (SecurityContextTokenManager.RstCancelSctPolicyAssertion.instance == null)
					{
						SecurityContextTokenManager.RstCancelSctPolicyAssertion.instance = new SecurityContextTokenManager.RstCancelSctPolicyAssertion();
					}
					return SecurityContextTokenManager.RstCancelSctPolicyAssertion.instance;
				}
			}

			// Token: 0x060010E1 RID: 4321 RVA: 0x00049EA7 File Offset: 0x00048EA7
			public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
			{
				return SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientInputFilter.Instance;
			}

			// Token: 0x060010E2 RID: 4322 RVA: 0x00049EAE File Offset: 0x00048EAE
			public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
			{
				return SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientOutputFilter.Instance;
			}

			// Token: 0x060010E3 RID: 4323 RVA: 0x00049EB5 File Offset: 0x00048EB5
			public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
			{
				return null;
			}

			// Token: 0x060010E4 RID: 4324 RVA: 0x00049EB8 File Offset: 0x00048EB8
			public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
			{
				return null;
			}

			// Token: 0x0400099B RID: 2459
			private static Policy policyInstance;

			// Token: 0x0400099C RID: 2460
			private static SecurityPolicyAssertion instance;

			// Token: 0x02000239 RID: 569
			private class ClientOutputFilter : SecureConversationClientSendSecurityFilter
			{
				// Token: 0x17000443 RID: 1091
				// (get) Token: 0x060010E6 RID: 4326 RVA: 0x00049EC3 File Offset: 0x00048EC3
				public static SoapFilter Instance
				{
					get
					{
						if (SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientOutputFilter.instance == null)
						{
							SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientOutputFilter.instance = new SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientOutputFilter(SecurityContextTokenManager.RstCancelSctPolicyAssertion.Instance);
						}
						return SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientOutputFilter.instance;
					}
				}

				// Token: 0x060010E7 RID: 4327 RVA: 0x00049EE0 File Offset: 0x00048EE0
				private ClientOutputFilter(SecurityPolicyAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x060010E8 RID: 4328 RVA: 0x00049EE9 File Offset: 0x00048EE9
				public override void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
				{
					throw new NotImplementedException();
				}

				// Token: 0x0400099D RID: 2461
				private static SoapFilter instance;
			}

			// Token: 0x0200023A RID: 570
			private class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
			{
				// Token: 0x17000444 RID: 1092
				// (get) Token: 0x060010E9 RID: 4329 RVA: 0x00049EF0 File Offset: 0x00048EF0
				public static SoapFilter Instance
				{
					get
					{
						if (SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientInputFilter.instance == null)
						{
							SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientInputFilter.instance = new SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientInputFilter(SecurityContextTokenManager.RstCancelSctPolicyAssertion.Instance);
						}
						return SecurityContextTokenManager.RstCancelSctPolicyAssertion.ClientInputFilter.instance;
					}
				}

				// Token: 0x060010EA RID: 4330 RVA: 0x00049F0D File Offset: 0x00048F0D
				private ClientInputFilter(SecurityPolicyAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x060010EB RID: 4331 RVA: 0x00049F16 File Offset: 0x00048F16
				public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
				{
					throw new NotImplementedException();
				}

				// Token: 0x060010EC RID: 4332 RVA: 0x00049F1D File Offset: 0x00048F1D
				public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
				{
					throw new NotImplementedException();
				}

				// Token: 0x0400099E RID: 2462
				private static SoapFilter instance;
			}
		}
	}
}
