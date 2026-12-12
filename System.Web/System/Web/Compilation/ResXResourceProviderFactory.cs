using System;

namespace System.Web.Compilation
{
	// Token: 0x0200085A RID: 2138
	internal class ResXResourceProviderFactory : ResourceProviderFactory
	{
		// Token: 0x0600653D RID: 25917 RVA: 0x001644BE File Offset: 0x001626BE
		public override IResourceProvider CreateGlobalResourceProvider(string classKey)
		{
			return new GlobalResXResourceProvider(classKey);
		}

		// Token: 0x0600653E RID: 25918 RVA: 0x001644C6 File Offset: 0x001626C6
		public override IResourceProvider CreateLocalResourceProvider(string virtualPath)
		{
			return new LocalResXResourceProvider(VirtualPath.Create(virtualPath));
		}
	}
}
