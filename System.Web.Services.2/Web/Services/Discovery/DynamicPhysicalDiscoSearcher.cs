using System;
using System.IO;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000BA RID: 186
	internal class DynamicPhysicalDiscoSearcher : DynamicDiscoSearcher
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x000355B1 File Offset: 0x000337B1
		internal DynamicPhysicalDiscoSearcher(string searchDir, string[] excludedUrls, string startUrl)
			: base(excludedUrls)
		{
			this.startDir = searchDir;
			this.origUrl = startUrl;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000355C8 File Offset: 0x000337C8
		internal override void Search(string fileToSkipAtBegin)
		{
			this.SearchInit(fileToSkipAtBegin);
			base.ScanDirectory(this.startDir);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000355E0 File Offset: 0x000337E0
		protected override void SearchSubDirectories(string localDir)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(localDir);
			if (!directoryInfo.Exists)
			{
				return;
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				if (!(directoryInfo2.Name == ".") && !(directoryInfo2.Name == ".."))
				{
					base.ScanDirectory(localDir + "\\" + directoryInfo2.Name);
				}
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00035658 File Offset: 0x00033858
		protected override DirectoryInfo GetPhysicalDir(string dir)
		{
			if (!Directory.Exists(dir))
			{
				return null;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(dir);
			if (!directoryInfo.Exists)
			{
				return null;
			}
			if ((directoryInfo.Attributes & (FileAttributes.Hidden | FileAttributes.System | FileAttributes.Temporary)) != (FileAttributes)0)
			{
				return null;
			}
			return directoryInfo;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00035694 File Offset: 0x00033894
		protected override string MakeResultPath(string dirName, string fileName)
		{
			return this.origUrl + dirName.Substring(this.startDir.Length, dirName.Length - this.startDir.Length).Replace('\\', '/') + "/" + fileName;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000356E0 File Offset: 0x000338E0
		protected override string MakeAbsExcludedPath(string pathRelativ)
		{
			return this.startDir + "\\" + pathRelativ.Replace('/', '\\');
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00007222 File Offset: 0x00005422
		protected override bool IsVirtualSearch
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000497 RID: 1175
		private string startDir;
	}
}
