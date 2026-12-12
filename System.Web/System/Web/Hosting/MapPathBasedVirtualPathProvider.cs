using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007CE RID: 1998
	internal class MapPathBasedVirtualPathProvider : VirtualPathProvider
	{
		// Token: 0x06005FFB RID: 24571 RVA: 0x0014B8EC File Offset: 0x00149AEC
		public override string GetFileHash(string virtualPath, IEnumerable virtualPathDependencies)
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			foreach (object obj in virtualPathDependencies)
			{
				string text = (string)obj;
				string text2 = HostingEnvironment.MapPathInternal(text);
				hashCodeCombiner.AddFile(text2);
			}
			return hashCodeCombiner.CombinedHashString;
		}

		// Token: 0x06005FFC RID: 24572 RVA: 0x0014B958 File Offset: 0x00149B58
		public override CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			if (virtualPathDependencies == null)
			{
				return null;
			}
			StringCollection stringCollection = null;
			foreach (object obj in virtualPathDependencies)
			{
				string text = (string)obj;
				string text2 = HostingEnvironment.MapPathInternal(text);
				if (stringCollection == null)
				{
					stringCollection = new StringCollection();
				}
				stringCollection.Add(text2);
			}
			if (stringCollection == null)
			{
				return null;
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return new CacheDependency(0, array, utcStart);
		}

		// Token: 0x06005FFD RID: 24573 RVA: 0x0014B9EC File Offset: 0x00149BEC
		private string CreateCacheKey(bool isFile, string physicalPath)
		{
			if (isFile)
			{
				return "Bf" + physicalPath;
			}
			return "Bd" + physicalPath;
		}

		// Token: 0x06005FFE RID: 24574 RVA: 0x0014BA08 File Offset: 0x00149C08
		private bool CacheLookupOrInsert(string virtualPath, bool isFile)
		{
			string text = HostingEnvironment.MapPathInternal(virtualPath);
			bool doNotCacheUrlMetadata = CachedPathData.DoNotCacheUrlMetadata;
			string text2 = null;
			if (!doNotCacheUrlMetadata)
			{
				text2 = this.CreateCacheKey(isFile, text);
				bool? flag = HttpRuntime.Cache.InternalCache.Get(text2) as bool?;
				if (flag != null)
				{
					return flag.Value;
				}
			}
			bool flag2 = (isFile ? File.Exists(text) : Directory.Exists(text));
			if (doNotCacheUrlMetadata)
			{
				return flag2;
			}
			string text3 = (flag2 ? text : FileUtil.GetFirstExistingDirectory(MapPathBasedVirtualPathProvider.AppRoot, text));
			if (text3 != null)
			{
				CacheDependency cacheDependency = new CacheDependency(text3);
				TimeSpan urlMetadataSlidingExpiration = CachedPathData.UrlMetadataSlidingExpiration;
				HttpRuntime.Cache.InternalCache.Insert(text2, flag2, new CacheInsertOptions
				{
					Dependencies = cacheDependency,
					SlidingExpiration = urlMetadataSlidingExpiration
				});
			}
			return flag2;
		}

		// Token: 0x17001B77 RID: 7031
		// (get) Token: 0x06005FFF RID: 24575 RVA: 0x0014BACC File Offset: 0x00149CCC
		private static string AppRoot
		{
			get
			{
				string text = MapPathBasedVirtualPathProvider._AppRoot;
				if (text == null)
				{
					InternalSecurityPermissions.AppPathDiscovery.Assert();
					text = Path.GetFullPath(HttpRuntime.AppDomainAppPathInternal);
					text = FileUtil.RemoveTrailingDirectoryBackSlash(text);
					MapPathBasedVirtualPathProvider._AppRoot = text;
				}
				return text;
			}
		}

		// Token: 0x06006000 RID: 24576 RVA: 0x0014BB05 File Offset: 0x00149D05
		public override bool FileExists(string virtualPath)
		{
			return this.CacheLookupOrInsert(virtualPath, true);
		}

		// Token: 0x06006001 RID: 24577 RVA: 0x0014BB0F File Offset: 0x00149D0F
		public override bool DirectoryExists(string virtualDir)
		{
			return this.CacheLookupOrInsert(virtualDir, false);
		}

		// Token: 0x06006002 RID: 24578 RVA: 0x0014BB19 File Offset: 0x00149D19
		public override VirtualFile GetFile(string virtualPath)
		{
			return new MapPathBasedVirtualFile(virtualPath);
		}

		// Token: 0x06006003 RID: 24579 RVA: 0x0014BB21 File Offset: 0x00149D21
		public override VirtualDirectory GetDirectory(string virtualDir)
		{
			return new MapPathBasedVirtualDirectory(virtualDir);
		}

		// Token: 0x04003231 RID: 12849
		private static string _AppRoot;
	}
}
