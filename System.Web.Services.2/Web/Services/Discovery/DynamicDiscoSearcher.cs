using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace System.Web.Services.Discovery
{
	// Token: 0x020000B8 RID: 184
	internal abstract class DynamicDiscoSearcher
	{
		// Token: 0x06000679 RID: 1657 RVA: 0x000352AA File Offset: 0x000334AA
		internal DynamicDiscoSearcher(string[] excludeUrlsList)
		{
			this.excludedUrls = excludeUrlsList;
			this.filesFound = new ArrayList();
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000352CF File Offset: 0x000334CF
		internal virtual void SearchInit(string fileToSkipAtBegin)
		{
			this.subDirLevel = 0;
			this.fileToSkipFirst = fileToSkipAtBegin;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000352E0 File Offset: 0x000334E0
		protected bool IsExcluded(string url)
		{
			if (this.excludedUrlsTable == null)
			{
				this.excludedUrlsTable = new Hashtable();
				foreach (string text in this.excludedUrls)
				{
					this.excludedUrlsTable.Add(this.MakeAbsExcludedPath(text).ToLower(CultureInfo.InvariantCulture), null);
				}
			}
			return this.excludedUrlsTable.Contains(url.ToLower(CultureInfo.InvariantCulture));
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0003534C File Offset: 0x0003354C
		internal DiscoveryDocument DiscoveryDocument
		{
			get
			{
				return this.discoDoc;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00035354 File Offset: 0x00033554
		internal DiscoverySearchPattern[] PrimarySearchPattern
		{
			get
			{
				if (this.primarySearchPatterns == null)
				{
					this.primarySearchPatterns = new DiscoverySearchPattern[]
					{
						new DiscoveryDocumentSearchPattern()
					};
				}
				return this.primarySearchPatterns;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00035378 File Offset: 0x00033578
		internal DiscoverySearchPattern[] SecondarySearchPattern
		{
			get
			{
				if (this.secondarySearchPatterns == null)
				{
					this.secondarySearchPatterns = new DiscoverySearchPattern[]
					{
						new ContractSearchPattern(),
						new DiscoveryDocumentLinksPattern()
					};
				}
				return this.secondarySearchPatterns;
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000353A4 File Offset: 0x000335A4
		protected void ScanDirectory(string directory)
		{
			bool traceVerbose = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
			if (this.IsExcluded(directory))
			{
				return;
			}
			if (!this.ScanDirByPattern(directory, true, this.PrimarySearchPattern))
			{
				if (!this.IsVirtualSearch)
				{
					this.ScanDirByPattern(directory, false, this.SecondarySearchPattern);
				}
				else if (this.subDirLevel != 0)
				{
					DiscoverySearchPattern[] array = new DiscoverySearchPattern[]
					{
						new DiscoveryDocumentLinksPattern()
					};
					this.ScanDirByPattern(directory, false, array);
				}
				if (this.IsVirtualSearch && this.subDirLevel > 0)
				{
					return;
				}
				this.subDirLevel++;
				this.fileToSkipFirst = "";
				this.SearchSubDirectories(directory);
				this.subDirLevel--;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00035454 File Offset: 0x00033654
		protected bool ScanDirByPattern(string dir, bool IsPrimary, DiscoverySearchPattern[] patterns)
		{
			DirectoryInfo physicalDir = this.GetPhysicalDir(dir);
			if (physicalDir == null)
			{
				return false;
			}
			bool traceVerbose = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
			bool flag = false;
			for (int i = 0; i < patterns.Length; i++)
			{
				FileInfo[] files = physicalDir.GetFiles(patterns[i].Pattern);
				foreach (FileInfo fileInfo in files)
				{
					if ((fileInfo.Attributes & FileAttributes.Directory) == (FileAttributes)0)
					{
						bool traceVerbose2 = CompModSwitches.DynamicDiscoverySearcher.TraceVerbose;
						if (string.Compare(fileInfo.Name, this.fileToSkipFirst, StringComparison.OrdinalIgnoreCase) != 0)
						{
							string text = this.MakeResultPath(dir, fileInfo.Name);
							this.filesFound.Add(text);
							this.discoDoc.References.Add(patterns[i].GetDiscoveryReference(text));
							flag = true;
						}
					}
				}
			}
			return IsPrimary && flag;
		}

		// Token: 0x06000681 RID: 1665
		internal abstract void Search(string fileToSkipAtBegin);

		// Token: 0x06000682 RID: 1666
		protected abstract DirectoryInfo GetPhysicalDir(string dir);

		// Token: 0x06000683 RID: 1667
		protected abstract void SearchSubDirectories(string directory);

		// Token: 0x06000684 RID: 1668
		protected abstract string MakeResultPath(string dirName, string fileName);

		// Token: 0x06000685 RID: 1669
		protected abstract string MakeAbsExcludedPath(string pathRelativ);

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000686 RID: 1670
		protected abstract bool IsVirtualSearch { get; }

		// Token: 0x0400048C RID: 1164
		protected string origUrl;

		// Token: 0x0400048D RID: 1165
		protected string[] excludedUrls;

		// Token: 0x0400048E RID: 1166
		protected string fileToSkipFirst;

		// Token: 0x0400048F RID: 1167
		protected ArrayList filesFound;

		// Token: 0x04000490 RID: 1168
		protected DiscoverySearchPattern[] primarySearchPatterns;

		// Token: 0x04000491 RID: 1169
		protected DiscoverySearchPattern[] secondarySearchPatterns;

		// Token: 0x04000492 RID: 1170
		protected DiscoveryDocument discoDoc = new DiscoveryDocument();

		// Token: 0x04000493 RID: 1171
		protected Hashtable excludedUrlsTable;

		// Token: 0x04000494 RID: 1172
		protected int subDirLevel;
	}
}
