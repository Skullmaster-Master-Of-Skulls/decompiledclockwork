using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D4 RID: 468
	public class DefaultTtlConfigElement : ConfigurationElement
	{
		// Token: 0x06000DE1 RID: 3553 RVA: 0x0003ED60 File Offset: 0x0003DD60
		public DefaultTtlConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0003EDB4 File Offset: 0x0003DDB4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0003EDBC File Offset: 0x0003DDBC
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x040008CB RID: 2251
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 300, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008CC RID: 2252
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
