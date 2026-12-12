using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E4 RID: 484
	public class ReplayDetectionElement : ConfigurationElement
	{
		// Token: 0x06000E46 RID: 3654 RVA: 0x000409FC File Offset: 0x0003F9FC
		public ReplayDetectionElement()
		{
			this._properties.Add(this._enabled);
			this._properties.Add(this._windowInSeconds);
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00040A82 File Offset: 0x0003FA82
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x040008F7 RID: 2295
		private ConfigurationProperty _enabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x040008F8 RID: 2296
		private ConfigurationProperty _windowInSeconds = new ConfigurationProperty("windowInSeconds", typeof(int), 300, ConfigurationPropertyOptions.None);

		// Token: 0x040008F9 RID: 2297
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
