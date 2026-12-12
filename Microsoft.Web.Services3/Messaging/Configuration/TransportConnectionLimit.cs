using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000088 RID: 136
	public class TransportConnectionLimit : ConfigurationElement
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x00011EF8 File Offset: 0x00010EF8
		public TransportConnectionLimit()
		{
			this._properties.Add(this._inbound);
			this._properties.Add(this._outbound);
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00011F7C File Offset: 0x00010F7C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x0400045D RID: 1117
		private ConfigurationProperty _inbound = new ConfigurationProperty("inbound", typeof(int), 16, ConfigurationPropertyOptions.None);

		// Token: 0x0400045E RID: 1118
		private ConfigurationProperty _outbound = new ConfigurationProperty("outbound", typeof(int), 16, ConfigurationPropertyOptions.None);

		// Token: 0x0400045F RID: 1119
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
