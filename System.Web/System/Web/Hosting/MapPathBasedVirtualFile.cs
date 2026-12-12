using System;
using System.IO;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007CF RID: 1999
	internal class MapPathBasedVirtualFile : VirtualFile
	{
		// Token: 0x06006005 RID: 24581 RVA: 0x0014BB31 File Offset: 0x00149D31
		internal MapPathBasedVirtualFile(string virtualPath)
			: base(virtualPath)
		{
		}

		// Token: 0x06006006 RID: 24582 RVA: 0x0014BB3A File Offset: 0x00149D3A
		internal MapPathBasedVirtualFile(string virtualPath, string physicalPath, FindFileData ffd)
			: base(virtualPath)
		{
			this._physicalPath = physicalPath;
			this._ffd = ffd;
		}

		// Token: 0x06006007 RID: 24583 RVA: 0x0014BB51 File Offset: 0x00149D51
		private void EnsureFileInfoObtained()
		{
			if (this._physicalPath == null)
			{
				this._physicalPath = HostingEnvironment.MapPathInternal(base.VirtualPath);
				FindFileData.FindFile(this._physicalPath, out this._ffd);
			}
		}

		// Token: 0x17001B78 RID: 7032
		// (get) Token: 0x06006008 RID: 24584 RVA: 0x0014BB7E File Offset: 0x00149D7E
		public override string Name
		{
			get
			{
				this.EnsureFileInfoObtained();
				if (this._ffd == null)
				{
					return base.Name;
				}
				return this._ffd.FileNameLong;
			}
		}

		// Token: 0x06006009 RID: 24585 RVA: 0x0014BBA0 File Offset: 0x00149DA0
		public override Stream Open()
		{
			this.EnsureFileInfoObtained();
			TimeStampChecker.AddFile(base.VirtualPath, this._physicalPath);
			return new FileStream(this._physicalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x17001B79 RID: 7033
		// (get) Token: 0x0600600A RID: 24586 RVA: 0x0014BBC7 File Offset: 0x00149DC7
		internal string PhysicalPath
		{
			get
			{
				this.EnsureFileInfoObtained();
				return this._physicalPath;
			}
		}

		// Token: 0x04003232 RID: 12850
		private string _physicalPath;

		// Token: 0x04003233 RID: 12851
		private FindFileData _ffd;
	}
}
