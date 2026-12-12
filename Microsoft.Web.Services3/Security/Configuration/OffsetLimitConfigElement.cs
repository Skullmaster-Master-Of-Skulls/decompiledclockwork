using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E8 RID: 488
	public class OffsetLimitConfigElement : ConfigurationElement
	{
		// Token: 0x06000E51 RID: 3665 RVA: 0x00040BD4 File Offset: 0x0003FBD4
		public OffsetLimitConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00040C28 File Offset: 0x0003FC28
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00040C30 File Offset: 0x0003FC30
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000900 RID: 2304
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 1024, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000901 RID: 2305
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
