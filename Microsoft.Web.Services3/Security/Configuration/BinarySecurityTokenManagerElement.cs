using System;
using System.Configuration;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D1 RID: 465
	public class BinarySecurityTokenManagerElement : ConfigElementInterceptor
	{
		// Token: 0x06000DD4 RID: 3540 RVA: 0x0003E9F0 File Offset: 0x0003D9F0
		public BinarySecurityTokenManagerElement()
		{
			this._properties.Add(this._valueType);
			this._properties.Add(this._type);
			this._properties.Add(this._keyAlgorithm);
			this._properties.Add(this._sessionKeyAlgorithm);
			this._properties.Add(this._renewalWindowInSeconds);
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003EAF4 File Offset: 0x0003DAF4
		internal BinarySecurityTokenManagerElement(string valueType, string type)
		{
			this._valueType = new ConfigurationProperty("valueType", typeof(string), valueType, ConfigurationPropertyOptions.IsKey);
			this._type = new ConfigurationProperty("type", typeof(string), type, ConfigurationPropertyOptions.None);
			this._properties.Add(this._valueType);
			this._properties.Add(this._type);
			this._properties.Add(this._keyAlgorithm);
			this._properties.Add(this._sessionKeyAlgorithm);
			this._properties.Add(this._renewalWindowInSeconds);
			this.LoadSecurityTokenManager(this.TokenType, null);
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003EC3C File Offset: 0x0003DC3C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0003EC44 File Offset: 0x0003DC44
		internal string ValueType
		{
			get
			{
				return base[this._valueType] as string;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003EC57 File Offset: 0x0003DC57
		internal string TokenType
		{
			get
			{
				return (string)base[this._type];
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0003EC6A File Offset: 0x0003DC6A
		internal ISecurityTokenManager Token
		{
			get
			{
				return this._stm;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003EC72 File Offset: 0x0003DC72
		internal void LoadSecurityTokenManager(string tokenType, XmlNodeList childNodes)
		{
			this._stm = SecurityCryptographyConfiguration.LoadSecurityTokenManager(tokenType, "binarySecurityTokenManager", childNodes);
		}

		// Token: 0x040008C0 RID: 2240
		private ConfigurationProperty _valueType = new ConfigurationProperty("valueType", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040008C1 RID: 2241
		private ConfigurationProperty _type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008C2 RID: 2242
		private ConfigurationProperty _keyAlgorithm = new ConfigurationProperty("keyAlgorithm", typeof(BinaryTokenKeyAlgorithmElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008C3 RID: 2243
		private ConfigurationProperty _sessionKeyAlgorithm = new ConfigurationProperty("sessionKeyAlgorithm", typeof(BinaryTokenSessionKeyElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008C4 RID: 2244
		private ConfigurationProperty _renewalWindowInSeconds = new ConfigurationProperty("renewalWindowInSeconds", typeof(RenewalWindowConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x040008C5 RID: 2245
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040008C6 RID: 2246
		private ISecurityTokenManager _stm;
	}
}
