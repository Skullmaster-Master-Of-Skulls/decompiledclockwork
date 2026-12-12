using System;
using System.Collections;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Provides a set of methods that enable a Web application to retrieve resources from a virtual file system.</summary>
	// Token: 0x020007EA RID: 2026
	public abstract class VirtualPathProvider : MarshalByRefObject
	{
		/// <summary>Gives the <see cref="T:System.Web.Hosting.VirtualPathProvider" /> object an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x060060B2 RID: 24754 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060060B3 RID: 24755 RVA: 0x0014DBA7 File Offset: 0x0014BDA7
		internal virtual void Initialize(VirtualPathProvider previous)
		{
			this._previous = previous;
			this.Initialize();
		}

		/// <summary>Initializes the <see cref="T:System.Web.Hosting.VirtualPathProvider" /> instance.</summary>
		// Token: 0x060060B4 RID: 24756 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Initialize()
		{
		}

		/// <summary>Gets a reference to a previously registered <see cref="T:System.Web.Hosting.VirtualPathProvider" /> object in the compilation system.</summary>
		/// <returns>The next <see cref="T:System.Web.Hosting.VirtualPathProvider" /> object in the compilation system.</returns>
		// Token: 0x17001B87 RID: 7047
		// (get) Token: 0x060060B5 RID: 24757 RVA: 0x0014DBB6 File Offset: 0x0014BDB6
		protected internal VirtualPathProvider Previous
		{
			get
			{
				return this._previous;
			}
		}

		/// <summary>Returns a hash of the specified virtual paths.</summary>
		/// <param name="virtualPath">The path to the primary virtual resource.</param>
		/// <param name="virtualPathDependencies">An array of paths to other virtual resources required by the primary virtual resource.</param>
		/// <returns>A hash of the specified virtual paths.</returns>
		// Token: 0x060060B6 RID: 24758 RVA: 0x0014DBBE File Offset: 0x0014BDBE
		public virtual string GetFileHash(string virtualPath, IEnumerable virtualPathDependencies)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFileHash(virtualPath, virtualPathDependencies);
		}

		// Token: 0x060060B7 RID: 24759 RVA: 0x0014DBD7 File Offset: 0x0014BDD7
		internal string GetFileHash(VirtualPath virtualPath, IEnumerable virtualPathDependencies)
		{
			return this.GetFileHash(virtualPath.VirtualPathString, virtualPathDependencies);
		}

		/// <summary>Creates a cache dependency based on the specified virtual paths.</summary>
		/// <param name="virtualPath">The path to the primary virtual resource.</param>
		/// <param name="virtualPathDependencies">An array of paths to other resources required by the primary virtual resource.</param>
		/// <param name="utcStart">The UTC time at which the virtual resources were read.</param>
		/// <returns>A <see cref="T:System.Web.Caching.CacheDependency" /> object for the specified virtual resources.</returns>
		// Token: 0x060060B8 RID: 24760 RVA: 0x0014DBE6 File Offset: 0x0014BDE6
		public virtual CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
		}

		// Token: 0x060060B9 RID: 24761 RVA: 0x0014DC00 File Offset: 0x0014BE00
		internal CacheDependency GetCacheDependency(VirtualPath virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			return this.GetCacheDependency(virtualPath.VirtualPathString, virtualPathDependencies, utcStart);
		}

		/// <summary>Gets a value that indicates whether a file exists in the virtual file system.</summary>
		/// <param name="virtualPath">The path to the virtual file.</param>
		/// <returns>
		///     <see langword="true" /> if the file exists in the virtual file system; otherwise, <see langword="false" />.</returns>
		// Token: 0x060060BA RID: 24762 RVA: 0x0014DC10 File Offset: 0x0014BE10
		public virtual bool FileExists(string virtualPath)
		{
			return this._previous != null && this._previous.FileExists(virtualPath);
		}

		// Token: 0x060060BB RID: 24763 RVA: 0x0014DC28 File Offset: 0x0014BE28
		internal bool FileExists(VirtualPath virtualPath)
		{
			return this.FileExists(virtualPath.VirtualPathString);
		}

		/// <summary>Gets a value that indicates whether a directory exists in the virtual file system.</summary>
		/// <param name="virtualDir">The path to the virtual directory.</param>
		/// <returns>
		///     <see langword="true" /> if the directory exists in the virtual file system; otherwise, <see langword="false" />.</returns>
		// Token: 0x060060BC RID: 24764 RVA: 0x0014DC36 File Offset: 0x0014BE36
		public virtual bool DirectoryExists(string virtualDir)
		{
			return this._previous != null && this._previous.DirectoryExists(virtualDir);
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x0014DC4E File Offset: 0x0014BE4E
		internal bool DirectoryExists(VirtualPath virtualDir)
		{
			return this.DirectoryExists(virtualDir.VirtualPathString);
		}

		/// <summary>Gets a virtual file from the virtual file system.</summary>
		/// <param name="virtualPath">The path to the virtual file.</param>
		/// <returns>A descendent of the <see cref="T:System.Web.Hosting.VirtualFile" /> class that represents a file in the virtual file system.</returns>
		// Token: 0x060060BE RID: 24766 RVA: 0x0014DC5C File Offset: 0x0014BE5C
		public virtual VirtualFile GetFile(string virtualPath)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFile(virtualPath);
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x0014DC74 File Offset: 0x0014BE74
		internal VirtualFile GetFile(VirtualPath virtualPath)
		{
			return this.GetFileWithCheck(virtualPath.VirtualPathString);
		}

		// Token: 0x060060C0 RID: 24768 RVA: 0x0014DC84 File Offset: 0x0014BE84
		internal VirtualFile GetFileWithCheck(string virtualPath)
		{
			VirtualFile file = this.GetFile(virtualPath);
			if (file == null)
			{
				return null;
			}
			if (!StringUtil.EqualsIgnoreCase(virtualPath, file.VirtualPath))
			{
				throw new HttpException(SR.GetString("Bad_VirtualPath_in_VirtualFileBase", new object[] { "VirtualFile", file.VirtualPath, virtualPath }));
			}
			return file;
		}

		/// <summary>Gets a virtual directory from the virtual file system.</summary>
		/// <param name="virtualDir">The path to the virtual directory.</param>
		/// <returns>A descendent of the <see cref="T:System.Web.Hosting.VirtualDirectory" /> class that represents a directory in the virtual file system.</returns>
		// Token: 0x060060C1 RID: 24769 RVA: 0x0014DCD8 File Offset: 0x0014BED8
		public virtual VirtualDirectory GetDirectory(string virtualDir)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetDirectory(virtualDir);
		}

		// Token: 0x060060C2 RID: 24770 RVA: 0x0014DCF0 File Offset: 0x0014BEF0
		internal VirtualDirectory GetDirectory(VirtualPath virtualDir)
		{
			return this.GetDirectoryWithCheck(virtualDir.VirtualPathString);
		}

		// Token: 0x060060C3 RID: 24771 RVA: 0x0014DD00 File Offset: 0x0014BF00
		internal VirtualDirectory GetDirectoryWithCheck(string virtualPath)
		{
			VirtualDirectory directory = this.GetDirectory(virtualPath);
			if (directory == null)
			{
				return null;
			}
			if (!StringUtil.EqualsIgnoreCase(virtualPath, directory.VirtualPath))
			{
				throw new HttpException(SR.GetString("Bad_VirtualPath_in_VirtualFileBase", new object[] { "VirtualDirectory", directory.VirtualPath, virtualPath }));
			}
			return directory;
		}

		/// <summary>Returns a cache key to use for the specified virtual path.</summary>
		/// <param name="virtualPath">The path to the virtual resource.</param>
		/// <returns>A cache key for the specified virtual resource.</returns>
		// Token: 0x060060C4 RID: 24772 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual string GetCacheKey(string virtualPath)
		{
			return null;
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x0014DD54 File Offset: 0x0014BF54
		internal string GetCacheKey(VirtualPath virtualPath)
		{
			return this.GetCacheKey(virtualPath.VirtualPathString);
		}

		/// <summary>Combines a base path with a relative path to return a complete path to a virtual resource.</summary>
		/// <param name="basePath">The base path for the application.</param>
		/// <param name="relativePath">The path to the virtual resource, relative to the base path.</param>
		/// <returns>The complete path to a virtual resource.</returns>
		// Token: 0x060060C6 RID: 24774 RVA: 0x0014DD64 File Offset: 0x0014BF64
		public virtual string CombineVirtualPaths(string basePath, string relativePath)
		{
			string text = null;
			if (!string.IsNullOrEmpty(basePath))
			{
				text = UrlPath.GetDirectory(basePath);
			}
			return UrlPath.Combine(text, relativePath);
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x0014DD8C File Offset: 0x0014BF8C
		internal VirtualPath CombineVirtualPaths(VirtualPath basePath, VirtualPath relativePath)
		{
			string text = this.CombineVirtualPaths(basePath.VirtualPathString, relativePath.VirtualPathString);
			return VirtualPath.Create(text);
		}

		/// <summary>Returns a stream from a virtual file.</summary>
		/// <param name="virtualPath">The path to the virtual file.</param>
		/// <returns>A read-only <see cref="T:System.IO.Stream" /> object for the specified virtual file or resource.</returns>
		// Token: 0x060060C8 RID: 24776 RVA: 0x0014DDB4 File Offset: 0x0014BFB4
		public static Stream OpenFile(string virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			VirtualFile fileWithCheck = virtualPathProvider.GetFileWithCheck(virtualPath);
			return fileWithCheck.Open();
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x0014DDD5 File Offset: 0x0014BFD5
		internal static Stream OpenFile(VirtualPath virtualPath)
		{
			return VirtualPathProvider.OpenFile(virtualPath.VirtualPathString);
		}

		// Token: 0x060060CA RID: 24778 RVA: 0x0014DDE4 File Offset: 0x0014BFE4
		internal static CacheDependency GetCacheDependency(VirtualPath virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			return virtualPathProvider.GetCacheDependency(virtualPath, new SingleObjectCollection(virtualPath.VirtualPathString), DateTime.MaxValue);
		}

		// Token: 0x060060CB RID: 24779 RVA: 0x0014DE10 File Offset: 0x0014C010
		internal static VirtualPath CombineVirtualPathsInternal(VirtualPath basePath, VirtualPath relativePath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				return virtualPathProvider.CombineVirtualPaths(basePath, relativePath);
			}
			return basePath.Parent.Combine(relativePath);
		}

		// Token: 0x060060CC RID: 24780 RVA: 0x0014DE3C File Offset: 0x0014C03C
		internal static bool DirectoryExistsNoThrow(string virtualDir)
		{
			bool flag;
			try
			{
				flag = HostingEnvironment.VirtualPathProvider.DirectoryExists(virtualDir);
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060060CD RID: 24781 RVA: 0x0014DE70 File Offset: 0x0014C070
		internal static bool DirectoryExistsNoThrow(VirtualPath virtualDir)
		{
			return VirtualPathProvider.DirectoryExistsNoThrow(virtualDir.VirtualPathString);
		}

		// Token: 0x04003264 RID: 12900
		private VirtualPathProvider _previous;
	}
}
