using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001ED RID: 493
	public class StatefulSCTConfiguration : ConfigurationElement
	{
		// Token: 0x06000E63 RID: 3683 RVA: 0x00040E24 File Offset: 0x0003FE24
		public StatefulSCTConfiguration()
		{
			this._properties.Add(this._enabled);
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00040E74 File Offset: 0x0003FE74
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00040E7C File Offset: 0x0003FE7C
		public bool Enabled
		{
			get
			{
				return (bool)base[this._enabled];
			}
		}

		// Token: 0x04000909 RID: 2313
		private ConfigurationProperty _enabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400090A RID: 2314
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
