using System;
using System.Configuration;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DF RID: 479
	public class KeyAlgorithmElement : ConfigurationElement
	{
		// Token: 0x06000E28 RID: 3624 RVA: 0x0003FF60 File Offset: 0x0003EF60
		public KeyAlgorithmElement()
		{
			this._properties.Add(this._name);
			this._properties.Add(this._type);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0003FFE4 File Offset: 0x0003EFE4
		internal KeyAlgorithmElement(string name, Type type)
		{
			this._name = new ConfigurationProperty("name", typeof(string), name, ConfigurationPropertyOptions.IsKey);
			this._type = new ConfigurationProperty("type", typeof(Type), type, new SystemTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);
			this._properties.Add(this._name);
			this._properties.Add(this._type);
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000400A4 File Offset: 0x0003F0A4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x000400AC File Offset: 0x0003F0AC
		internal string Name
		{
			get
			{
				return base[this._name] as string;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x000400BF File Offset: 0x0003F0BF
		internal Type Type
		{
			get
			{
				return base[this._type] as Type;
			}
		}

		// Token: 0x040008E2 RID: 2274
		private ConfigurationProperty _name = new ConfigurationProperty("name", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040008E3 RID: 2275
		private ConfigurationProperty _type = new ConfigurationProperty("type", typeof(Type), null, new SystemTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008E4 RID: 2276
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
