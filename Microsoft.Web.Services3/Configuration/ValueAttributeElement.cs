using System;
using System.Configuration;
using System.Globalization;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x0200006B RID: 107
	public class ValueAttributeElement : ConfigurationElement
	{
		// Token: 0x060003CF RID: 975 RVA: 0x0000F247 File Offset: 0x0000E247
		public ValueAttributeElement()
		{
			this._value = new ConfigurationProperty("value", typeof(string), null, ConfigurationPropertyOptions.None);
			this._properties.Add(this._value);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000F287 File Offset: 0x0000E287
		internal ValueAttributeElement(string value)
		{
			this._value = new ConfigurationProperty("value", typeof(string), value, ConfigurationPropertyOptions.None);
			this._properties.Add(this._value);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000F2C7 File Offset: 0x0000E2C7
		internal ValueAttributeElement(int value)
			: this()
		{
			this._value = new ConfigurationProperty("value", typeof(string), value.ToString(CultureInfo.InvariantCulture), ConfigurationPropertyOptions.None);
			this._properties.Add(this._value);
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000F307 File Offset: 0x0000E307
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000F30F File Offset: 0x0000E30F
		internal string Value
		{
			get
			{
				return base[this._value] as string;
			}
		}

		// Token: 0x0400040F RID: 1039
		private ConfigurationProperty _value;

		// Token: 0x04000410 RID: 1040
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
