using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x0200008C RID: 140
	public class TimeoutConfigElement : ConfigurationElement
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x00012158 File Offset: 0x00011158
		public TimeoutConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000121AC File Offset: 0x000111AC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000121B4 File Offset: 0x000111B4
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000468 RID: 1128
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 90000, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000469 RID: 1129
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
