using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001EA RID: 490
	public class SecurityTokenKeyAlgorithmElement : ConfigurationElement
	{
		// Token: 0x06000E57 RID: 3671 RVA: 0x00040CB0 File Offset: 0x0003FCB0
		public SecurityTokenKeyAlgorithmElement()
		{
			this._properties.Add(this._name);
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00040CFF File Offset: 0x0003FCFF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00040D07 File Offset: 0x0003FD07
		internal string Value
		{
			get
			{
				return (string)base[this._name];
			}
		}

		// Token: 0x04000904 RID: 2308
		private ConfigurationProperty _name = new ConfigurationProperty("name", typeof(string), "AES256", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000905 RID: 2309
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
