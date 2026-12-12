using System;

namespace System.Web.Compilation
{
	// Token: 0x02000824 RID: 2084
	internal class PrecompilerDiskBuildResultCache : PrecompBaseDiskBuildResultCache
	{
		// Token: 0x060063A0 RID: 25504 RVA: 0x0015D2C5 File Offset: 0x0015B4C5
		internal PrecompilerDiskBuildResultCache(string cacheDir)
			: base(cacheDir)
		{
			base.EnsureDiskCacheDirectoryCreated();
		}
	}
}
