using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001EC RID: 492
	public class ServiceTokenConfiguration : ConfigurationElement
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x00040D78 File Offset: 0x0003FD78
		public ServiceTokenConfiguration()
		{
			this._properties.Add(this._uri);
			this._properties.Add(this._keyInfo);
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00040DF4 File Offset: 0x0003FDF4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00040DFC File Offset: 0x0003FDFC
		internal KeyInfoConfiguration KeyInfo
		{
			get
			{
				return base[this._keyInfo] as KeyInfoConfiguration;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00040E0F File Offset: 0x0003FE0F
		internal string Uri
		{
			get
			{
				return (string)base[this._uri];
			}
		}

		// Token: 0x04000906 RID: 2310
		private ConfigurationProperty _uri = new ConfigurationProperty("URI", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000907 RID: 2311
		private ConfigurationProperty _keyInfo = new ConfigurationProperty("KeyInfo", typeof(KeyInfoConfiguration), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000908 RID: 2312
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
