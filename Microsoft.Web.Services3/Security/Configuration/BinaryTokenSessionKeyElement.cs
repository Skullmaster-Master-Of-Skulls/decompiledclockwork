using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D3 RID: 467
	public class BinaryTokenSessionKeyElement : ConfigurationElement
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x0003ECF4 File Offset: 0x0003DCF4
		public BinaryTokenSessionKeyElement()
		{
			this._properties.Add(this._name);
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0003ED43 File Offset: 0x0003DD43
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0003ED4B File Offset: 0x0003DD4B
		internal string Value
		{
			get
			{
				return (string)base[this._name];
			}
		}

		// Token: 0x040008C9 RID: 2249
		private ConfigurationProperty _name = new ConfigurationProperty("name", typeof(string), "AES256", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008CA RID: 2250
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
