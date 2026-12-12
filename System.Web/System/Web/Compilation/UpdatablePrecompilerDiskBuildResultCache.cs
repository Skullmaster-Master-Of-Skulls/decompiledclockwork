using System;

namespace System.Web.Compilation
{
	// Token: 0x02000825 RID: 2085
	internal class UpdatablePrecompilerDiskBuildResultCache : PrecompilerDiskBuildResultCache
	{
		// Token: 0x060063A1 RID: 25505 RVA: 0x0015D2D4 File Offset: 0x0015B4D4
		internal UpdatablePrecompilerDiskBuildResultCache(string cacheDir)
			: base(cacheDir)
		{
		}

		// Token: 0x060063A2 RID: 25506 RVA: 0x0015D2DD File Offset: 0x0015B4DD
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
			if (result is BuildResultCompiledTemplateType)
			{
				return;
			}
			base.CacheBuildResult(cacheKey, result, hashCode, utcStart);
		}
	}
}
