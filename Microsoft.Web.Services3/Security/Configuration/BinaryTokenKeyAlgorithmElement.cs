using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001D2 RID: 466
	public class BinaryTokenKeyAlgorithmElement : ConfigurationElement
	{
		// Token: 0x06000DDB RID: 3547 RVA: 0x0003EC88 File Offset: 0x0003DC88
		public BinaryTokenKeyAlgorithmElement()
		{
			this._properties.Add(this._name);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0003ECD7 File Offset: 0x0003DCD7
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0003ECDF File Offset: 0x0003DCDF
		internal string Value
		{
			get
			{
				return (string)base[this._name];
			}
		}

		// Token: 0x040008C7 RID: 2247
		private ConfigurationProperty _name = new ConfigurationProperty("name", typeof(string), "RSA15", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008C8 RID: 2248
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
