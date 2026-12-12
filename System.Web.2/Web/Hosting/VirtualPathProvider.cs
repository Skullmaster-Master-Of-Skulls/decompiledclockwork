using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x02000137 RID: 311
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Medium)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.High)]
	public abstract class VirtualPathProvider : MarshalByRefObject
	{
		// Token: 0x06000EC2 RID: 3778 RVA: 0x0004320D File Offset: 0x0004220D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00043210 File Offset: 0x00042210
		internal virtual void Initialize(VirtualPathProvider previous)
		{
			this._previous = previous;
			this.Initialize();
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0004321F File Offset: 0x0004221F
		protected virtual void Initialize()
		{
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00043221 File Offset: 0x00042221
		protected internal VirtualPathProvider Previous
		{
			get
			{
				return this._previous;
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00043229 File Offset: 0x00042229
		public virtual string GetFileHash(string virtualPath, IEnumerable virtualPathDependencies)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFileHash(virtualPath, virtualPathDependencies);
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00043242 File Offset: 0x00042242
		internal string GetFileHash(VirtualPath virtualPath, IEnumerable virtualPathDependencies)
		{
			return this.GetFileHash(virtualPath.VirtualPathString, virtualPathDependencies);
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00043251 File Offset: 0x00042251
		public virtual CacheDependency GetCacheDependency(string virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetCacheDependency(virtualPath, virtualPathDependencies, utcStart);
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0004326B File Offset: 0x0004226B
		internal CacheDependency GetCacheDependency(VirtualPath virtualPath, IEnumerable virtualPathDependencies, DateTime utcStart)
		{
			return this.GetCacheDependency(virtualPath.VirtualPathString, virtualPathDependencies, utcStart);
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0004327B File Offset: 0x0004227B
		public virtual bool FileExists(string virtualPath)
		{
			return this._previous != null && this._previous.FileExists(virtualPath);
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x00043293 File Offset: 0x00042293
		internal bool FileExists(VirtualPath virtualPath)
		{
			return this.FileExists(virtualPath.VirtualPathString);
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000432A1 File Offset: 0x000422A1
		public virtual bool DirectoryExists(string virtualDir)
		{
			return this._previous != null && this._previous.DirectoryExists(virtualDir);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000432B9 File Offset: 0x000422B9
		internal bool DirectoryExists(VirtualPath virtualDir)
		{
			return this.DirectoryExists(virtualDir.VirtualPathString);
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000432C7 File Offset: 0x000422C7
		public virtual VirtualFile GetFile(string virtualPath)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetFile(virtualPath);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000432DF File Offset: 0x000422DF
		internal VirtualFile GetFile(VirtualPath virtualPath)
		{
			return this.GetFileWithCheck(virtualPath.VirtualPathString);
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000432F0 File Offset: 0x000422F0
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

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00043346 File Offset: 0x00042346
		public virtual VirtualDirectory GetDirectory(string virtualDir)
		{
			if (this._previous == null)
			{
				return null;
			}
			return this._previous.GetDirectory(virtualDir);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0004335E File Offset: 0x0004235E
		internal VirtualDirectory GetDirectory(VirtualPath virtualDir)
		{
			return this.GetDirectoryWithCheck(virtualDir.VirtualPathString);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0004336C File Offset: 0x0004236C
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

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000433C2 File Offset: 0x000423C2
		public virtual string GetCacheKey(string virtualPath)
		{
			return null;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000433C5 File Offset: 0x000423C5
		internal string GetCacheKey(VirtualPath virtualPath)
		{
			return this.GetCacheKey(virtualPath.VirtualPathString);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x000433D4 File Offset: 0x000423D4
		public virtual string CombineVirtualPaths(string basePath, string relativePath)
		{
			string text = null;
			if (!string.IsNullOrEmpty(basePath))
			{
				text = UrlPath.GetDirectory(basePath);
			}
			return UrlPath.Combine(text, relativePath);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x000433FC File Offset: 0x000423FC
		internal VirtualPath CombineVirtualPaths(VirtualPath basePath, VirtualPath relativePath)
		{
			string text = this.CombineVirtualPaths(basePath.VirtualPathString, relativePath.VirtualPathString);
			return VirtualPath.Create(text);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00043424 File Offset: 0x00042424
		public static Stream OpenFile(string virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			VirtualFile fileWithCheck = virtualPathProvider.GetFileWithCheck(virtualPath);
			return fileWithCheck.Open();
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00043445 File Offset: 0x00042445
		internal static Stream OpenFile(VirtualPath virtualPath)
		{
			return VirtualPathProvider.OpenFile(virtualPath.VirtualPathString);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00043454 File Offset: 0x00042454
		internal static CacheDependency GetCacheDependency(VirtualPath virtualPath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			return virtualPathProvider.GetCacheDependency(virtualPath, new SingleObjectCollection(virtualPath.VirtualPathString), DateTime.MaxValue);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00043480 File Offset: 0x00042480
		internal static VirtualPath CombineVirtualPathsInternal(VirtualPath basePath, VirtualPath relativePath)
		{
			VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
			if (virtualPathProvider != null)
			{
				return virtualPathProvider.CombineVirtualPaths(basePath, relativePath);
			}
			return basePath.Parent.Combine(relativePath);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000434AC File Offset: 0x000424AC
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

		// Token: 0x06000EDD RID: 3805 RVA: 0x000434E0 File Offset: 0x000424E0
		internal static bool DirectoryExistsNoThrow(VirtualPath virtualDir)
		{
			return VirtualPathProvider.DirectoryExistsNoThrow(virtualDir.VirtualPathString);
		}

		// Token: 0x040015A8 RID: 5544
		private VirtualPathProvider _previous;
	}
}
