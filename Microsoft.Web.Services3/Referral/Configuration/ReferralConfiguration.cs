using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Referral.Configuration
{
	// Token: 0x0200014B RID: 331
	public class ReferralConfiguration : ConfigurationElement
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x0002C847 File Offset: 0x0002B847
		public ReferralConfiguration()
		{
			this._properties.Add(this._cache);
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0002C887 File Offset: 0x0002B887
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0002C88F File Offset: 0x0002B88F
		public string CacheFile
		{
			get
			{
				return ((ReferralCacheConfiguration)base[this._cache]).Name;
			}
		}

		// Token: 0x040006CA RID: 1738
		private ConfigurationProperty _cache = new ConfigurationProperty("cache", typeof(ReferralCacheConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x040006CB RID: 1739
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
