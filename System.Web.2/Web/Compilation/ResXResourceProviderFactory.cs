using System;

namespace System.Web.Compilation
{
	// Token: 0x0200018E RID: 398
	internal class ResXResourceProviderFactory : ResourceProviderFactory
	{
		// Token: 0x06001108 RID: 4360 RVA: 0x0004C944 File Offset: 0x0004B944
		public override IResourceProvider CreateGlobalResourceProvider(string classKey)
		{
			return new GlobalResXResourceProvider(classKey);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0004C94C File Offset: 0x0004B94C
		public override IResourceProvider CreateLocalResourceProvider(string virtualPath)
		{
			return new LocalResXResourceProvider(VirtualPath.Create(virtualPath));
		}
	}
}
