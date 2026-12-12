using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E5 RID: 485
	public class RenewalWindowConfigElement : ConfigurationElement
	{
		// Token: 0x06000E48 RID: 3656 RVA: 0x00040A8C File Offset: 0x0003FA8C
		public RenewalWindowConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00040ADD File Offset: 0x0003FADD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00040AE5 File Offset: 0x0003FAE5
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x040008FA RID: 2298
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 60, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008FB RID: 2299
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
