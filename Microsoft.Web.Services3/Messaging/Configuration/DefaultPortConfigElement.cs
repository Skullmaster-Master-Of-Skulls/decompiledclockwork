using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x0200008A RID: 138
	public class DefaultPortConfigElement : ConfigurationElement
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x00012078 File Offset: 0x00011078
		public DefaultPortConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x000120CC File Offset: 0x000110CC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000120D4 File Offset: 0x000110D4
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000464 RID: 1124
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 8081, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000465 RID: 1125
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
