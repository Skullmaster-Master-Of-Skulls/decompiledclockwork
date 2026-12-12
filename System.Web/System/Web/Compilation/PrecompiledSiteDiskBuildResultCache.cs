using System;

namespace System.Web.Compilation
{
	// Token: 0x02000826 RID: 2086
	internal class PrecompiledSiteDiskBuildResultCache : PrecompBaseDiskBuildResultCache
	{
		// Token: 0x060063A3 RID: 25507 RVA: 0x0015D2F3 File Offset: 0x0015B4F3
		internal PrecompiledSiteDiskBuildResultCache(string cacheDir)
			: base(cacheDir)
		{
		}

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x060063A4 RID: 25508 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool PrecompilationMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060063A5 RID: 25509 RVA: 0x00006164 File Offset: 0x00004364
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
		}

		// Token: 0x060063A6 RID: 25510 RVA: 0x00006164 File Offset: 0x00004364
		internal override void RemoveAssemblyAndRelatedFiles(string baseName)
		{
		}
	}
}
