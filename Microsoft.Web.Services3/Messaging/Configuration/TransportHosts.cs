using System;
using System.Configuration;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000089 RID: 137
	public class TransportHosts : ConfigurationElement
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00011F84 File Offset: 0x00010F84
		public TransportHosts()
		{
			this._properties.Add(this._default);
			this._properties.Add(this._allow);
			this._properties.Add(this._deny);
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001202D File Offset: 0x0001102D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00012035 File Offset: 0x00011035
		internal string Default
		{
			get
			{
				return (string)base[this._deny];
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00012048 File Offset: 0x00011048
		internal string Allow
		{
			get
			{
				return ((ValueAttributeElement)base[this._allow]).Value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00012060 File Offset: 0x00011060
		internal string Deny
		{
			get
			{
				return ((ValueAttributeElement)base[this._deny]).Value;
			}
		}

		// Token: 0x04000460 RID: 1120
		private ConfigurationProperty _default = new ConfigurationProperty("default", typeof(string), "allow", ConfigurationPropertyOptions.None);

		// Token: 0x04000461 RID: 1121
		private ConfigurationProperty _allow = new ConfigurationProperty("allow", typeof(ValueAttributeElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000462 RID: 1122
		private ConfigurationProperty _deny = new ConfigurationProperty("deny", typeof(ValueAttributeElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000463 RID: 1123
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
