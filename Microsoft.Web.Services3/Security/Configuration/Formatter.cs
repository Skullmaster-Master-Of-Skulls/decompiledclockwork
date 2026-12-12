using System;
using System.Configuration;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DD RID: 477
	public class Formatter : ConfigurationElement
	{
		// Token: 0x06000E1C RID: 3612 RVA: 0x0003FC7C File Offset: 0x0003EC7C
		public Formatter()
		{
			this._properties.Add(this._uri);
			this._properties.Add(this._type);
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003FD00 File Offset: 0x0003ED00
		internal Formatter(string uri, Type type)
		{
			this._uri = new ConfigurationProperty("uri", typeof(string), uri, ConfigurationPropertyOptions.IsKey);
			this._type = new ConfigurationProperty("type", typeof(Type), type, new SystemTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);
			this._properties.Add(this._uri);
			this._properties.Add(this._type);
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0003FDC0 File Offset: 0x0003EDC0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x0003FDC8 File Offset: 0x0003EDC8
		internal string Uri
		{
			get
			{
				return base[this._uri] as string;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0003FDDB File Offset: 0x0003EDDB
		internal Type Type
		{
			get
			{
				return base[this._type] as Type;
			}
		}

		// Token: 0x040008DF RID: 2271
		private ConfigurationProperty _uri = new ConfigurationProperty("uri", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x040008E0 RID: 2272
		private ConfigurationProperty _type = new ConfigurationProperty("type", typeof(Type), null, new SystemTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x040008E1 RID: 2273
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
