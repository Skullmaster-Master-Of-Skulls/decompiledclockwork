using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E6 RID: 486
	public class CacheLimitConfigElement : ConfigurationElement
	{
		// Token: 0x06000E4B RID: 3659 RVA: 0x00040AF8 File Offset: 0x0003FAF8
		public CacheLimitConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00040B4C File Offset: 0x0003FB4C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00040B54 File Offset: 0x0003FB54
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x040008FC RID: 2300
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 2048, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008FD RID: 2301
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
