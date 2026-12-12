using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x0200006D RID: 109
	public class EnabledAttributeElement : ConfigurationElement
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0000F3BD File Offset: 0x0000E3BD
		public EnabledAttributeElement()
		{
			this._enabled = new ConfigurationProperty("enabled", typeof(bool), null, ConfigurationPropertyOptions.IsRequired);
			this._properties.Add(this._enabled);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000F400 File Offset: 0x0000E400
		internal EnabledAttributeElement(bool value)
		{
			this._enabled = new ConfigurationProperty("enabled", typeof(bool), value, ConfigurationPropertyOptions.IsRequired);
			this._properties.Add(this._enabled);
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000F450 File Offset: 0x0000E450
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000F458 File Offset: 0x0000E458
		internal bool Enabled
		{
			get
			{
				return (bool)base[this._enabled];
			}
		}

		// Token: 0x04000413 RID: 1043
		private ConfigurationProperty _enabled;

		// Token: 0x04000414 RID: 1044
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
