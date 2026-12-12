using System;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.Xml;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000232 RID: 562
	public class IssuedTokenManager : SecurityTokenManager
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x00047618 File Offset: 0x00046618
		public IssuedTokenManager()
		{
			this._cacheLimit = 2048;
			this._renewalWindow = TimeSpan.FromMinutes(1.0);
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00047668 File Offset: 0x00046668
		public IssuedTokenManager(XmlNodeList configData)
		{
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "keyAlgorithm"))
							{
								if (!(localName == "cacheLimit"))
								{
									if (localName == "renewalWindowInSeconds")
									{
										if (this._renewalWindow != TimeSpan.MinValue)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
											{
												xmlElement.ParentNode.LocalName,
												xmlElement.LocalName
											}), xmlElement);
										}
										string attribute = xmlElement.GetAttribute("value");
										if (attribute == null || attribute.Length == 0)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), xmlElement);
										}
										int num = Convert.ToInt32(attribute, CultureInfo.CurrentCulture);
										if (num < 0)
										{
											throw new ConfigurationErrorsException(SR.GetString("WSE048", new object[] { xmlElement.LocalName, num }), xmlElement);
										}
										this._renewalWindow = TimeSpan.FromSeconds((double)num);
									}
								}
								else
								{
									if (this._cacheLimit != -1)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
										{
											xmlElement.ParentNode.LocalName,
											xmlElement.LocalName
										}), xmlElement);
									}
									string attribute2 = xmlElement.GetAttribute("value");
									if (attribute2 == null || attribute2.Length == 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), xmlElement);
									}
									this._cacheLimit = Convert.ToInt32(attribute2, CultureInfo.CurrentCulture);
									if (this._cacheLimit <= 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE033", new object[] { xmlElement.LocalName, this._cacheLimit }), xmlElement);
									}
								}
							}
							else
							{
								string attribute3 = xmlElement.GetAttribute("name");
								if (attribute3 == null || attribute3.Length == 0)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
								}
								this.DefaultKeyAlgorithm = xmlElement.GetAttribute("name");
							}
						}
					}
				}
			}
			if (this._cacheLimit == -1)
			{
				this._cacheLimit = 2048;
			}
			if (this._renewalWindow == TimeSpan.MinValue)
			{
				this._renewalWindow = TimeSpan.FromMinutes(1.0);
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00047990 File Offset: 0x00046990
		public override string TokenType
		{
			get
			{
				return "IssuedTokenType";
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x00047998 File Offset: 0x00046998
		protected virtual IssuedTokenCache IssuedTokenCache
		{
			get
			{
				if (this._cache == null)
				{
					lock (this._lock)
					{
						if (this._cache == null)
						{
							this._cache = new IssuedTokenCache(this._cacheLimit);
						}
					}
				}
				return this._cache;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x000479F4 File Offset: 0x000469F4
		public int CacheLimit
		{
			get
			{
				return this._cacheLimit;
			}
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000479FC File Offset: 0x000469FC
		public override void CacheSecurityToken(SecurityToken token)
		{
			IssuedToken issuedToken = token as IssuedToken;
			if (issuedToken != null)
			{
				this.EnsureCache();
				this.IssuedTokenCache.Add(issuedToken);
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00047A28 File Offset: 0x00046A28
		public override void RemoveSecurityTokenFromCache(SecurityToken token)
		{
			IssuedToken issuedToken = token as IssuedToken;
			if (issuedToken != null)
			{
				this.EnsureCache();
				this.IssuedTokenCache.Remove(issuedToken);
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00047A51 File Offset: 0x00046A51
		private void EnsureCache()
		{
			if (this.IssuedTokenCache == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE045"));
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00047A6C File Offset: 0x00046A6C
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			IssuedToken issuedToken = new IssuedToken(element);
			SecurityTokenReference securityTokenReference = new SecurityTokenReference(issuedToken);
			IssuedToken issuedToken2 = this.IssuedTokenCache[securityTokenReference] as IssuedToken;
			if (issuedToken2 != null)
			{
				issuedToken2.Id = issuedToken.Id;
				return issuedToken2;
			}
			return issuedToken;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00047AAC File Offset: 0x00046AAC
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			IssuedToken issuedToken = null;
			this.EnsureCache();
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					SecurityTokenReference securityTokenReference = keyInfoClause as SecurityTokenReference;
					issuedToken = this.IssuedTokenCache[securityTokenReference] as IssuedToken;
				}
				if (issuedToken != null)
				{
					break;
				}
			}
			return issuedToken;
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00047B38 File Offset: 0x00046B38
		public TimeSpan RenewalWindow
		{
			get
			{
				return this._renewalWindow;
			}
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x00047B40 File Offset: 0x00046B40
		public virtual IssuedToken RequestTokenFromIssuer(EndpointReference tokenIssuer, string tokenType, AppliesTo appliesTo, Policy policy, SoapProtocolVersion soapVersion, StateManager messageState, StateManager operationState, StateManager sessionState)
		{
			if (tokenIssuer == null)
			{
				throw new ArgumentNullException("tokenIssuer");
			}
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			GenericTokenServiceClient genericTokenServiceClient = new GenericTokenServiceClient(tokenIssuer);
			genericTokenServiceClient.SoapVersion = soapVersion;
			genericTokenServiceClient.SetPolicy(policy);
			genericTokenServiceClient.RequestSoapContext.MessageState = new StateManager(messageState);
			genericTokenServiceClient.RequestSoapContext.OperationState = new StateManager(operationState);
			genericTokenServiceClient.RequestSoapContext.SessionState = new StateManager(sessionState);
			return genericTokenServiceClient.IssueGenericToken(tokenType, appliesTo);
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00047BCC File Offset: 0x00046BCC
		public virtual void CancelTokenFromIssuer(IssuedToken cancelTarget)
		{
			if (cancelTarget == null)
			{
				throw new ArgumentNullException("cancelTarget");
			}
			EndpointReference tokenIssuer = cancelTarget.TokenIssuer;
			if (tokenIssuer == null)
			{
				throw new ArgumentException("The cancel target must contain token issuer in order to be cancelled", "cancelTarget");
			}
			GenericTokenServiceClient genericTokenServiceClient = new GenericTokenServiceClient(tokenIssuer);
			SoapContext soapContext = SoapContext.Current;
			AppliesTo appliesTo = cancelTarget.AppliesTo;
			if (tokenIssuer.Equals(appliesTo) && soapContext != null)
			{
				SoapHttpOutputChannel soapHttpOutputChannel = genericTokenServiceClient.Channel as SoapHttpOutputChannel;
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
			genericTokenServiceClient.CancelGenericToken(cancelTarget);
		}

		// Token: 0x04000974 RID: 2420
		public const string IssuedTokenType = "IssuedTokenType";

		// Token: 0x04000975 RID: 2421
		public const string NamespaceURI = "http://schemas.microsoft.com/wse/2005/01/IssuedToken";

		// Token: 0x04000976 RID: 2422
		public const string LocalName = "IssuedToken";

		// Token: 0x04000977 RID: 2423
		private IssuedTokenCache _cache;

		// Token: 0x04000978 RID: 2424
		private int _cacheLimit = -1;

		// Token: 0x04000979 RID: 2425
		private object _lock = new object();

		// Token: 0x0400097A RID: 2426
		private TimeSpan _renewalWindow = TimeSpan.MinValue;
	}
}
