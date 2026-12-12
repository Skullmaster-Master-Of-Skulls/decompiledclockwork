using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020002AB RID: 683
	internal class MapPathBasedVirtualPathProvider : VirtualPathProvider
	{
		// Token: 0x060023D5 RID: 9173 RVA: 0x00099E6C File Offset: 0x00098E6C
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

		// Token: 0x060023D6 RID: 9174 RVA: 0x00099ED8 File Offset: 0x00098ED8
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

		// Token: 0x060023D7 RID: 9175 RVA: 0x00099F6C File Offset: 0x00098F6C
		public override bool FileExists(string virtualPath)
		{
			string text = HostingEnvironment.MapPathInternal(virtualPath);
			return File.Exists(text);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00099F88 File Offset: 0x00098F88
		public override bool DirectoryExists(string virtualDir)
		{
			string text = HostingEnvironment.MapPathInternal(virtualDir);
			return Directory.Exists(text);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00099FA2 File Offset: 0x00098FA2
		public override VirtualFile GetFile(string virtualPath)
		{
			return new MapPathBasedVirtualFile(virtualPath);
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00099FAA File Offset: 0x00098FAA
		public override VirtualDirectory GetDirectory(string virtualDir)
		{
			return new MapPathBasedVirtualDirectory(virtualDir);
		}
	}
}
