using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D6 RID: 470
	public class KeyIdentifierMappingElement : ConfigurationElement
	{
		// Token: 0x06000DEA RID: 3562 RVA: 0x0003EF48 File Offset: 0x0003DF48
		public KeyIdentifierMappingElement()
		{
			this._properties.Add(this._valueType);
			this._properties.Add(this._tokenType);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0003EFC4 File Offset: 0x0003DFC4
		internal KeyIdentifierMappingElement(string valueType, string tokenType)
		{
			this._valueType = new ConfigurationProperty("valueType", typeof(string), valueType, ConfigurationPropertyOptions.IsKey);
			this._tokenType = new ConfigurationProperty("tokenType", typeof(string), tokenType, ConfigurationPropertyOptions.IsRequired);
			this._properties.Add(this._valueType);
			this._properties.Add(this._tokenType);
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0003F078 File Offset: 0x0003E078
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0003F080 File Offset: 0x0003E080
		internal string ValueType
		{
			get
			{
				return base[this._valueType] as string;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003F093 File Offset: 0x0003E093
		internal string TokenType
		{
			get
			{
				return base[this._tokenType] as string;
			}
		}

		// Token: 0x040008CD RID: 2253
		private ConfigurationProperty _valueType = new ConfigurationProperty("valueType", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040008CE RID: 2254
		private ConfigurationProperty _tokenType = new ConfigurationProperty("tokenType", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008CF RID: 2255
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
