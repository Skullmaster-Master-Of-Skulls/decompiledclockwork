using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000080 RID: 128
	public class MaxMessageLengthConfigElement : ConfigurationElement
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x00011398 File Offset: 0x00010398
		public MaxMessageLengthConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x000113EC File Offset: 0x000103EC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000113F4 File Offset: 0x000103F4
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000439 RID: 1081
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 4096, ConfigurationPropertyOptions.None);

		// Token: 0x0400043A RID: 1082
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
