using System;
using System.IO;
using System.Reflection;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x0200081F RID: 2079
	internal abstract class BuildResultCache
	{
		// Token: 0x0600636C RID: 25452 RVA: 0x0015C23F File Offset: 0x0015A43F
		internal BuildResult GetBuildResult(string cacheKey)
		{
			return this.GetBuildResult(cacheKey, null, 0L, true);
		}

		// Token: 0x0600636D RID: 25453
		internal abstract BuildResult GetBuildResult(string cacheKey, VirtualPath virtualPath, long hashCode, bool ensureIsUpToDate = true);

		// Token: 0x0600636E RID: 25454 RVA: 0x0015C24C File Offset: 0x0015A44C
		internal void CacheBuildResult(string cacheKey, BuildResult result, DateTime utcStart)
		{
			this.CacheBuildResult(cacheKey, result, 0L, utcStart);
		}

		// Token: 0x0600636F RID: 25455
		internal abstract void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart);

		// Token: 0x06006370 RID: 25456 RVA: 0x0015C25C File Offset: 0x0015A45C
		internal static string GetAssemblyCacheKey(string assemblyPath)
		{
			string assemblyNameFromFileName = Util.GetAssemblyNameFromFileName(Path.GetFileName(assemblyPath));
			return BuildResultCache.GetAssemblyCacheKeyFromName(assemblyNameFromFileName);
		}

		// Token: 0x06006371 RID: 25457 RVA: 0x0015C27B File Offset: 0x0015A47B
		internal static string GetAssemblyCacheKey(Assembly assembly)
		{
			return BuildResultCache.GetAssemblyCacheKeyFromName(assembly.GetName().Name);
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x0015C28D File Offset: 0x0015A48D
		internal static string GetAssemblyCacheKeyFromName(string assemblyName)
		{
			return "y" + assemblyName.ToLowerInvariant();
		}
	}
}
