using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000820 RID: 2080
	internal class MemoryBuildResultCache : BuildResultCache
	{
		// Token: 0x06006374 RID: 25460 RVA: 0x0015C29F File Offset: 0x0015A49F
		internal MemoryBuildResultCache()
		{
			AppDomain.CurrentDomain.AssemblyLoad += this.OnAssemblyLoad;
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x0015C2C8 File Offset: 0x0015A4C8
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
		{
			Assembly loadedAssembly = args.LoadedAssembly;
			if (loadedAssembly.GlobalAssemblyCache)
			{
				return;
			}
			string name = loadedAssembly.GetName().Name;
			if (!StringUtil.StringStartsWith(name, "App_"))
			{
				return;
			}
			foreach (AssemblyName assemblyName in loadedAssembly.GetReferencedAssemblies())
			{
				if (StringUtil.StringStartsWith(assemblyName.Name, "App_"))
				{
					Hashtable dependentAssemblies = this._dependentAssemblies;
					lock (dependentAssemblies)
					{
						ArrayList arrayList = this._dependentAssemblies[assemblyName.Name] as ArrayList;
						if (arrayList == null)
						{
							arrayList = new ArrayList();
							this._dependentAssemblies[assemblyName.Name] = arrayList;
						}
						arrayList.Add(name);
					}
				}
			}
		}

		// Token: 0x06006376 RID: 25462 RVA: 0x0015C3A4 File Offset: 0x0015A5A4
		internal override BuildResult GetBuildResult(string cacheKey, VirtualPath virtualPath, long hashCode, bool ensureIsUpToDate)
		{
			string memoryCacheKey = MemoryBuildResultCache.GetMemoryCacheKey(cacheKey);
			BuildResult buildResult = (BuildResult)HttpRuntime.Cache.InternalCache.Get(memoryCacheKey);
			if (buildResult == null)
			{
				return null;
			}
			if (!buildResult.UsesCacheDependency && !buildResult.IsUpToDate(virtualPath, ensureIsUpToDate))
			{
				HttpRuntime.Cache.InternalCache.Remove(memoryCacheKey);
				return null;
			}
			return buildResult;
		}

		// Token: 0x06006377 RID: 25463 RVA: 0x0015C3FC File Offset: 0x0015A5FC
		internal override void CacheBuildResult(string cacheKey, BuildResult result, long hashCode, DateTime utcStart)
		{
			ICollection virtualPathDependencies = result.VirtualPathDependencies;
			CacheDependency cacheDependency = null;
			if (virtualPathDependencies != null)
			{
				cacheDependency = result.VirtualPath.GetCacheDependency(virtualPathDependencies, utcStart);
				if (cacheDependency != null)
				{
					result.UsesCacheDependency = true;
				}
			}
			if (!result.CacheToMemory)
			{
				return;
			}
			if (BuildResultCompiledType.UsesDelayLoadType(result))
			{
				return;
			}
			BuildResultCompiledAssemblyBase buildResultCompiledAssemblyBase = result as BuildResultCompiledAssemblyBase;
			if (buildResultCompiledAssemblyBase != null && buildResultCompiledAssemblyBase.ResultAssembly != null && !buildResultCompiledAssemblyBase.UsesExistingAssembly)
			{
				string assemblyCacheKey = BuildResultCache.GetAssemblyCacheKey(buildResultCompiledAssemblyBase.ResultAssembly);
				Assembly assembly = (Assembly)HttpRuntime.Cache.InternalCache.Get(assemblyCacheKey);
				if (assembly == null)
				{
					HttpRuntime.Cache.InternalCache.Insert(assemblyCacheKey, buildResultCompiledAssemblyBase.ResultAssembly, new CacheInsertOptions
					{
						Priority = CacheItemPriority.NotRemovable
					});
				}
				CacheDependency cacheDependency2 = new CacheDependency(0, null, new string[] { assemblyCacheKey });
				if (cacheDependency != null)
				{
					AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
					aggregateCacheDependency.Add(new CacheDependency[] { cacheDependency, cacheDependency2 });
					cacheDependency = aggregateCacheDependency;
				}
				else
				{
					cacheDependency = cacheDependency2;
				}
			}
			string memoryCacheKey = MemoryBuildResultCache.GetMemoryCacheKey(cacheKey);
			CacheItemPriority cacheItemPriority;
			if (result.IsUnloadable)
			{
				cacheItemPriority = CacheItemPriority.Normal;
			}
			else
			{
				cacheItemPriority = CacheItemPriority.NotRemovable;
			}
			CacheItemRemovedCallback cacheItemRemovedCallback = null;
			if (result.ShutdownAppDomainOnChange || result is BuildResultCompiledAssemblyBase)
			{
				if (this._onRemoveCallback == null)
				{
					this._onRemoveCallback = new CacheItemRemovedCallback(this.OnCacheItemRemoved);
				}
				cacheItemRemovedCallback = this._onRemoveCallback;
			}
			HttpRuntime.Cache.InternalCache.Insert(memoryCacheKey, result, new CacheInsertOptions
			{
				Dependencies = cacheDependency,
				AbsoluteExpiration = result.MemoryCacheExpiration,
				SlidingExpiration = result.MemoryCacheSlidingExpiration,
				Priority = cacheItemPriority,
				OnRemovedCallback = cacheItemRemovedCallback
			});
		}

		// Token: 0x06006378 RID: 25464 RVA: 0x0015C588 File Offset: 0x0015A788
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private void OnCacheItemRemoved(string key, object value, CacheItemRemovedReason reason)
		{
			if (reason == CacheItemRemovedReason.DependencyChanged)
			{
				if (HostingEnvironment.ShutdownInitiated)
				{
					this.RemoveAssemblyAndCleanupDependenciesShuttingDown(value as BuildResultCompiledAssembly);
					return;
				}
				this.RemoveAssemblyAndCleanupDependencies(value as BuildResultCompiledAssemblyBase);
				if (((BuildResult)value).ShutdownAppDomainOnChange)
				{
					ThreadPool.QueueUserWorkItem(new WaitCallback(MemoryBuildResultCache.ShutdownCallBack), "BuildResult change, cache key=" + key);
				}
			}
		}

		// Token: 0x06006379 RID: 25465 RVA: 0x0015C5E4 File Offset: 0x0015A7E4
		private static void ShutdownCallBack(object state)
		{
			string text = state as string;
			if (text != null)
			{
				HttpRuntime.SetShutdownReason(ApplicationShutdownReason.BuildManagerChange, text);
			}
			HostingEnvironment.InitiateShutdownWithoutDemand();
		}

		// Token: 0x0600637A RID: 25466 RVA: 0x0015C608 File Offset: 0x0015A808
		internal void RemoveAssemblyAndCleanupDependenciesShuttingDown(BuildResultCompiledAssemblyBase compiledResult)
		{
			if (compiledResult == null)
			{
				return;
			}
			if (compiledResult != null && compiledResult.ResultAssembly != null && !compiledResult.UsesExistingAssembly)
			{
				string name = compiledResult.ResultAssembly.GetName().Name;
				Hashtable dependentAssemblies = this._dependentAssemblies;
				lock (dependentAssemblies)
				{
					this.RemoveAssemblyAndCleanupDependenciesNoLock(name);
				}
			}
		}

		// Token: 0x0600637B RID: 25467 RVA: 0x0015C678 File Offset: 0x0015A878
		internal void RemoveAssemblyAndCleanupDependencies(BuildResultCompiledAssemblyBase compiledResult)
		{
			if (compiledResult == null)
			{
				return;
			}
			if (compiledResult != null && compiledResult.ResultAssembly != null && !compiledResult.UsesExistingAssembly)
			{
				this.RemoveAssemblyAndCleanupDependencies(compiledResult.ResultAssembly.GetName().Name);
			}
		}

		// Token: 0x0600637C RID: 25468 RVA: 0x0015C6B0 File Offset: 0x0015A8B0
		private void RemoveAssemblyAndCleanupDependencies(string assemblyName)
		{
			bool flag = false;
			try
			{
				CompilationLock.GetLock(ref flag);
				Hashtable dependentAssemblies = this._dependentAssemblies;
				lock (dependentAssemblies)
				{
					this.RemoveAssemblyAndCleanupDependenciesNoLock(assemblyName);
				}
			}
			finally
			{
				if (flag)
				{
					CompilationLock.ReleaseLock();
				}
				DiskBuildResultCache.ShutDownAppDomainIfRequired();
			}
		}

		// Token: 0x0600637D RID: 25469 RVA: 0x0015C714 File Offset: 0x0015A914
		private void RemoveAssemblyAndCleanupDependenciesNoLock(string assemblyName)
		{
			string assemblyCacheKeyFromName = BuildResultCache.GetAssemblyCacheKeyFromName(assemblyName);
			Assembly assembly = (Assembly)HttpRuntime.Cache.InternalCache.Get(assemblyCacheKeyFromName);
			if (assembly == null)
			{
				return;
			}
			string assemblyCodeBase = Util.GetAssemblyCodeBase(assembly);
			HttpRuntime.Cache.InternalCache.Remove(assemblyCacheKeyFromName);
			ICollection collection = this._dependentAssemblies[assemblyName] as ICollection;
			if (collection != null)
			{
				foreach (object obj in collection)
				{
					string text = (string)obj;
					this.RemoveAssemblyAndCleanupDependenciesNoLock(text);
				}
				this._dependentAssemblies.Remove(assemblyCacheKeyFromName);
			}
			MemoryBuildResultCache.RemoveAssembly(assemblyCodeBase);
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x0015C7D8 File Offset: 0x0015A9D8
		private static void RemoveAssembly(string path)
		{
			FileInfo fileInfo = new FileInfo(path);
			DiskBuildResultCache.RemoveAssembly(fileInfo);
			string text = Path.ChangeExtension(fileInfo.FullName, ".pdb");
			if (File.Exists(text))
			{
				DiskBuildResultCache.TryDeleteFile(new FileInfo(text));
			}
		}

		// Token: 0x0600637F RID: 25471 RVA: 0x0015C817 File Offset: 0x0015AA17
		private static string GetMemoryCacheKey(string cacheKey)
		{
			return "c" + cacheKey;
		}

		// Token: 0x04003386 RID: 13190
		private CacheItemRemovedCallback _onRemoveCallback;

		// Token: 0x04003387 RID: 13191
		private Hashtable _dependentAssemblies = new Hashtable();
	}
}
