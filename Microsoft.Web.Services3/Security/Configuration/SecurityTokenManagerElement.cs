using System;
using System.Configuration;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E3 RID: 483
	public class SecurityTokenManagerElement : ConfigElementInterceptor
	{
		// Token: 0x06000E3E RID: 3646 RVA: 0x00040550 File Offset: 0x0003F550
		public SecurityTokenManagerElement()
		{
			this._properties.Add(this._localName);
			this._properties.Add(this._namespace);
			this._properties.Add(this._type);
			this._properties.Add(this._replayDetection);
			this._properties.Add(this._renewalWindowsInSeconds);
			this._properties.Add(this._cacheLimit);
			this._properties.Add(this._generationLimit);
			this._properties.Add(this._offsetlimit);
			this._properties.Add(this._label);
			this._properties.Add(this._keyAlgorithm);
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00040738 File Offset: 0x0003F738
		internal SecurityTokenManagerElement(string localName, string namespc, string type)
		{
			this._localName = new ConfigurationProperty("localName", typeof(string), localName, ConfigurationPropertyOptions.IsRequired);
			this._namespace = new ConfigurationProperty("namespace", typeof(string), namespc, ConfigurationPropertyOptions.IsRequired);
			this._type = new ConfigurationProperty("type", typeof(string), type, ConfigurationPropertyOptions.None);
			this._properties.Add(this._localName);
			this._properties.Add(this._namespace);
			this._properties.Add(this._type);
			this._properties.Add(this._replayDetection);
			this._properties.Add(this._renewalWindowsInSeconds);
			this._properties.Add(this._cacheLimit);
			this._properties.Add(this._generationLimit);
			this._properties.Add(this._offsetlimit);
			this._properties.Add(this._label);
			this._properties.Add(this._keyAlgorithm);
			this.LoadSecurityTokenManager(this.TokenType, null);
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00040981 File Offset: 0x0003F981
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00040989 File Offset: 0x0003F989
		internal ISecurityTokenManager Token
		{
			get
			{
				return this._stm;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00040991 File Offset: 0x0003F991
		internal string QName
		{
			get
			{
				return new XmlQualifiedName((string)base[this._localName], (string)base[this._namespace]).ToString();
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000409BF File Offset: 0x0003F9BF
		internal string LocalName
		{
			get
			{
				return (string)base[this._localName];
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000409D2 File Offset: 0x0003F9D2
		internal string TokenType
		{
			get
			{
				return (string)base[this._type];
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x000409E5 File Offset: 0x0003F9E5
		internal void LoadSecurityTokenManager(string tokenType, XmlNodeList childNodes)
		{
			this._stm = SecurityCryptographyConfiguration.LoadSecurityTokenManager(tokenType, "securityTokenManager", childNodes);
		}

		// Token: 0x040008EB RID: 2283
		private ConfigurationProperty _localName = new ConfigurationProperty("localName", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040008EC RID: 2284
		private ConfigurationProperty _namespace = new ConfigurationProperty("namespace", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008ED RID: 2285
		private ConfigurationProperty _type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008EE RID: 2286
		private ConfigurationProperty _replayDetection = new ConfigurationProperty("replayDetection", typeof(ReplayDetectionElement), new ReplayDetectionElement(), ConfigurationPropertyOptions.None);

		// Token: 0x040008EF RID: 2287
		private ConfigurationProperty _renewalWindowsInSeconds = new ConfigurationProperty("renewalWindowsInSeconds", typeof(RenewalWindowConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F0 RID: 2288
		private ConfigurationProperty _cacheLimit = new ConfigurationProperty("cacheLimit", typeof(CacheLimitConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F1 RID: 2289
		private ConfigurationProperty _generationLimit = new ConfigurationProperty("generationLimit", typeof(GenerationLimitConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F2 RID: 2290
		private ConfigurationProperty _offsetlimit = new ConfigurationProperty("offsetLimit", typeof(OffsetLimitConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F3 RID: 2291
		private ConfigurationProperty _label = new ConfigurationProperty("label", typeof(LabelConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F4 RID: 2292
		private ConfigurationProperty _keyAlgorithm = new ConfigurationProperty("keyAlgorithm", typeof(SecurityTokenKeyAlgorithmElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008F5 RID: 2293
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040008F6 RID: 2294
		private ISecurityTokenManager _stm;
	}
}
