using System;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x0200006D RID: 109
	public class ServiceType
	{
		// Token: 0x06000370 RID: 880 RVA: 0x000106E3 File Offset: 0x0000F6E3
		public ServiceType(Type type)
		{
			this._type = type;
			this._url = null;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x000106F9 File Offset: 0x0000F6F9
		public ServiceType(Type type, string url)
		{
			this._type = type;
			this._url = url;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0001070F File Offset: 0x0000F70F
		public Type ObjectType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00010717 File Offset: 0x0000F717
		public string Url
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x04000279 RID: 633
		private Type _type;

		// Token: 0x0400027A RID: 634
		private string _url;
	}
}
