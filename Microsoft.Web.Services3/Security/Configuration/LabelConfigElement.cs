using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001E9 RID: 489
	public class LabelConfigElement : ConfigurationElement
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x00040C44 File Offset: 0x0003FC44
		public LabelConfigElement()
		{
			this._properties.Add(this._value);
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00040C93 File Offset: 0x0003FC93
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00040C9B File Offset: 0x0003FC9B
		internal string Value
		{
			get
			{
				return (string)base[this._value];
			}
		}

		// Token: 0x04000902 RID: 2306
		private ConfigurationProperty _value = new ConfigurationProperty("value", typeof(string), "WS-Security", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000903 RID: 2307
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
