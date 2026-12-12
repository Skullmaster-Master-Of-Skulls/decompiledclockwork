using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001EE RID: 494
	public class TimeToleranceConfigElement : ConfigurationElement
	{
		// Token: 0x06000E66 RID: 3686 RVA: 0x00040E90 File Offset: 0x0003FE90
		public TimeToleranceConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00040EE4 File Offset: 0x0003FEE4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00040EEC File Offset: 0x0003FEEC
		internal int Value
		{
			get
			{
				return (int)base[this._value];
			}
		}

		// Token: 0x0400090B RID: 2315
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(int), 300, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400090C RID: 2316
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
