using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E0 RID: 480
	public class SecurityLimitsConfiguration : ConfigurationElement
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x000400D4 File Offset: 0x0003F0D4
		public SecurityLimitsConfiguration()
		{
			this._properties.Add(this._maxTokens);
			this._properties.Add(this._maxSignedItems);
			this._properties.Add(this._maxEncryptedItems);
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000401AA File Offset: 0x0003F1AA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x000401B2 File Offset: 0x0003F1B2
		public int MaxTokens
		{
			get
			{
				return (int)base[this._maxTokens];
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000401C5 File Offset: 0x0003F1C5
		public int MaxSignedItems
		{
			get
			{
				return (int)base[this._maxSignedItems];
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x000401D8 File Offset: 0x0003F1D8
		public int MaxEncryptedItems
		{
			get
			{
				return (int)base[this._maxEncryptedItems];
			}
		}

		// Token: 0x040008E5 RID: 2277
		private ConfigurationProperty _maxTokens = new ConfigurationProperty("maxTokens", typeof(int), 5, null, new SecurityLimitsValidation("maxTokens"), ConfigurationPropertyOptions.None);

		// Token: 0x040008E6 RID: 2278
		private ConfigurationProperty _maxSignedItems = new ConfigurationProperty("maxSignedItems", typeof(int), 16, null, new SecurityLimitsValidation("maxSignedItems"), ConfigurationPropertyOptions.None);

		// Token: 0x040008E7 RID: 2279
		private ConfigurationProperty _maxEncryptedItems = new ConfigurationProperty("maxEncryptedItems", typeof(int), 5, null, new SecurityLimitsValidation("maxEncryptedItems"), ConfigurationPropertyOptions.None);

		// Token: 0x040008E8 RID: 2280
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
