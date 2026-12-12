using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E7 RID: 487
	public class GenerationLimitConfigElement : ConfigurationElement
	{
		// Token: 0x06000E4E RID: 3662 RVA: 0x00040B68 File Offset: 0x0003FB68
		public GenerationLimitConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00040BB9 File Offset: 0x0003FBB9
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00040BC1 File Offset: 0x0003FBC1
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x040008FE RID: 2302
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 64, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008FF RID: 2303
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
