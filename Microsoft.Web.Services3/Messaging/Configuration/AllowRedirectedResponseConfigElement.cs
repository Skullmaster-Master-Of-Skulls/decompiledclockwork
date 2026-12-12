using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x0200007E RID: 126
	public class AllowRedirectedResponseConfigElement : ConfigurationElement
	{
		// Token: 0x06000433 RID: 1075 RVA: 0x000112C0 File Offset: 0x000102C0
		public AllowRedirectedResponseConfigElement()
		{
			this._properties.Add(this._enabled);
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00011310 File Offset: 0x00010310
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00011318 File Offset: 0x00010318
		internal bool Enabled
		{
			get
			{
				return (bool)base[this._enabled];
			}
		}

		// Token: 0x04000435 RID: 1077
		private ConfigurationProperty _enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000436 RID: 1078
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
