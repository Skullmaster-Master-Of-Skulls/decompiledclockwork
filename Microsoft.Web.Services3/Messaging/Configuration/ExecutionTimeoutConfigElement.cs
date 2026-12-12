using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x0200007F RID: 127
	public class ExecutionTimeoutConfigElement : ConfigurationElement
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x0001132C File Offset: 0x0001032C
		public ExecutionTimeoutConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0001137D File Offset: 0x0001037D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00011385 File Offset: 0x00010385
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x04000437 RID: 1079
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 90, ConfigurationPropertyOptions.None);

		// Token: 0x04000438 RID: 1080
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
