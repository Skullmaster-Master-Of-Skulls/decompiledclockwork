using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x0200006C RID: 108
	public class NameAttributeElement : ConfigurationElement
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x0000F322 File Offset: 0x0000E322
		public NameAttributeElement()
		{
			this._name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.None);
			this._properties.Add(this._name);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000F362 File Offset: 0x0000E362
		internal NameAttributeElement(string value)
		{
			this._name = new ConfigurationProperty("name", typeof(string), value, ConfigurationPropertyOptions.None);
			this._properties.Add(this._name);
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000F3A2 File Offset: 0x0000E3A2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000F3AA File Offset: 0x0000E3AA
		internal string Name
		{
			get
			{
				return (string)base[this._name];
			}
		}

		// Token: 0x04000411 RID: 1041
		private ConfigurationProperty _name;

		// Token: 0x04000412 RID: 1042
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
