using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x0200008B RID: 139
	public class IdleTimeoutConfigElement : ConfigurationElement
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x000120E8 File Offset: 0x000110E8
		public IdleTimeoutConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0001213C File Offset: 0x0001113C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00012144 File Offset: 0x00011144
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000466 RID: 1126
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 120000, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000467 RID: 1127
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
