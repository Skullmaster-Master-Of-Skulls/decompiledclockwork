using System;

namespace System.Web.Compilation
{
	// Token: 0x0200015A RID: 346
	internal class PrecompiledSiteDiskBuildResultCache : PrecompBaseDiskBuildResultCache
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x00046487 File Offset: 0x00045487
		internal PrecompiledSiteDiskBuildResultCache(string cacheDir)
			: base(cacheDir)
		{
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00046490 File Offset: 0x00045490
		protected override bool PrecompilationMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00046493 File Offset: 0x00045493
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00046495 File Offset: 0x00045495
		internal override void RemoveAssemblyAndRelatedFiles(string baseName)
		{
		}
	}
}
