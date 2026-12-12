using System;
using System.Configuration;
using System.Globalization;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000229 RID: 553
	public abstract class KeyIdentifierCachedSecurityTokenManager : SecurityTokenManager
	{
		// Token: 0x06001010 RID: 4112 RVA: 0x00046722 File Offset: 0x00045722
		protected KeyIdentifierCachedSecurityTokenManager()
		{
			this._cacheLimit = 2048;
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00046748 File Offset: 0x00045748
		protected KeyIdentifierCachedSecurityTokenManager(XmlNodeList configData)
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
						if ((localName = xmlElement.LocalName) != null && localName == "cacheLimit")
						{
							if (this._cacheLimit != -1)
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
								throw new ConfigurationErrorsException(SR.GetString(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), new object[] { xmlElement }));
							}
							this._cacheLimit = Convert.ToInt32(attribute, CultureInfo.CurrentCulture);
							if (this._cacheLimit <= 0)
							{
								throw new ConfigurationErrorsException(SR.GetString("WSE033", new object[] { xmlElement.LocalName, this._cacheLimit }), xmlElement);
							}
						}
					}
				}
			}
			if (this._cacheLimit == -1)
			{
				this._cacheLimit = 2048;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x000468F0 File Offset: 0x000458F0
		public int CacheCapacity
		{
			get
			{
				return this._cacheLimit;
			}
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x000468F8 File Offset: 0x000458F8
		public override void CacheSecurityToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			ISecurityTokenCache tokenCache = this.TokenCache;
			if (tokenCache != null)
			{
				tokenCache.Add(token.KeyIdentifier.Identifier, token);
			}
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00046930 File Offset: 0x00045930
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			SecurityToken securityToken = null;
			ISecurityTokenCache tokenCache = this.TokenCache;
			if (tokenCache != null)
			{
				foreach (object obj in keyInfo)
				{
					KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
					if (keyInfoClause is SecurityTokenReference)
					{
						SecurityTokenReference securityTokenReference = keyInfoClause as SecurityTokenReference;
						if (securityTokenReference.KeyIdentifier != null)
						{
							securityToken = tokenCache[securityTokenReference.KeyIdentifier.Identifier];
						}
					}
					if (securityToken != null)
					{
						break;
					}
				}
			}
			return securityToken;
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x000469CC File Offset: 0x000459CC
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
							this._cache = new MRUSecurityTokenCache(this._cacheLimit);
						}
					}
				}
				return this._cache;
			}
		}

		// Token: 0x0400095E RID: 2398
		private MRUSecurityTokenCache _cache;

		// Token: 0x0400095F RID: 2399
		private int _cacheLimit = -1;

		// Token: 0x04000960 RID: 2400
		private object _lock = new object();
	}
}
