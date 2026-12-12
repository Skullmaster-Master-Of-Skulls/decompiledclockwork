using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;
using System.Xml;

namespace System.Web.Compilation
{
	// Token: 0x02000854 RID: 2132
	internal class PreservationFileReader
	{
		// Token: 0x06006510 RID: 25872 RVA: 0x001633E6 File Offset: 0x001615E6
		internal PreservationFileReader(DiskBuildResultCache diskCache, bool precompilationMode)
		{
			this._diskCache = diskCache;
			this._precompilationMode = precompilationMode;
		}

		// Token: 0x06006511 RID: 25873 RVA: 0x001633FC File Offset: 0x001615FC
		internal BuildResult ReadBuildResultFromFile(VirtualPath virtualPath, string preservationFile, long hashCode, bool ensureIsUpToDate)
		{
			if (!FileUtil.FileExists(preservationFile))
			{
				return null;
			}
			BuildResult buildResult = null;
			try
			{
				buildResult = this.ReadFileInternal(virtualPath, preservationFile, hashCode, ensureIsUpToDate);
			}
			catch (SecurityException)
			{
				throw;
			}
			catch
			{
				if (!this._precompilationMode)
				{
					Util.RemoveOrRenameFile(preservationFile);
				}
			}
			return buildResult;
		}

		// Token: 0x06006512 RID: 25874 RVA: 0x00163454 File Offset: 0x00161654
		private BuildResult ReadFileInternal(VirtualPath virtualPath, string preservationFile, long hashCode, bool ensureIsUpToDate)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(preservationFile);
			this._root = xmlDocument.DocumentElement;
			if (this._root == null || this._root.Name != "preserve")
			{
				return null;
			}
			string attribute = this.GetAttribute("resultType");
			BuildResultTypeCode buildResultTypeCode = (BuildResultTypeCode)int.Parse(attribute, CultureInfo.InvariantCulture);
			if (virtualPath == null || AppSettings.VerifyVirtualPathFromDiskCache)
			{
				virtualPath = VirtualPath.Create(this.GetAttribute("virtualPath"));
			}
			long num = 0L;
			string text = null;
			if (!this._precompilationMode)
			{
				string attribute2 = this.GetAttribute("hash");
				if (attribute2 == null)
				{
					return null;
				}
				num = long.Parse(attribute2, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
				text = this.GetAttribute("filehash");
			}
			BuildResult buildResult = BuildResult.CreateBuildResultFromCode(buildResultTypeCode, virtualPath);
			if (!this._precompilationMode)
			{
				this.ReadDependencies();
				if (this._sourceDependencies != null)
				{
					buildResult.SetVirtualPathDependencies(this._sourceDependencies);
				}
				buildResult.VirtualPathDependenciesHash = text;
				bool flag = false;
				if (!buildResult.IsUpToDate(virtualPath, ensureIsUpToDate))
				{
					flag = true;
				}
				else
				{
					long num2 = buildResult.ComputeHashCode(hashCode);
					if (num2 == 0L || num2 != num)
					{
						flag = true;
					}
				}
				if (flag)
				{
					bool flag2 = false;
					try
					{
						CompilationLock.GetLock(ref flag2);
						buildResult.RemoveOutOfDateResources(this);
						File.Delete(preservationFile);
					}
					finally
					{
						if (flag2)
						{
							CompilationLock.ReleaseLock();
						}
					}
					return null;
				}
			}
			buildResult.GetPreservedAttributes(this);
			return buildResult;
		}

		// Token: 0x06006513 RID: 25875 RVA: 0x001635B8 File Offset: 0x001617B8
		private void ReadDependencies()
		{
			foreach (object obj in this._root.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					string name = xmlNode.Name;
					if (name == "filedeps")
					{
						this._sourceDependencies = this.ReadDependencies(xmlNode, "filedep");
					}
				}
			}
		}

		// Token: 0x06006514 RID: 25876 RVA: 0x0016361C File Offset: 0x0016181C
		private ArrayList ReadDependencies(XmlNode parent, string tagName)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in parent.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (!xmlNode.Name.Equals(tagName))
					{
						break;
					}
					string text = HandlerBase.RemoveAttribute(xmlNode, "name");
					if (text == null)
					{
						return null;
					}
					arrayList.Add(text);
				}
			}
			return arrayList;
		}

		// Token: 0x06006515 RID: 25877 RVA: 0x00163682 File Offset: 0x00161882
		internal string GetAttribute(string name)
		{
			return HandlerBase.RemoveAttribute(this._root, name);
		}

		// Token: 0x17001C6D RID: 7277
		// (get) Token: 0x06006516 RID: 25878 RVA: 0x00163690 File Offset: 0x00161890
		internal DiskBuildResultCache DiskCache
		{
			get
			{
				return this._diskCache;
			}
		}

		// Token: 0x04003422 RID: 13346
		private XmlNode _root;

		// Token: 0x04003423 RID: 13347
		private bool _precompilationMode;

		// Token: 0x04003424 RID: 13348
		private DiskBuildResultCache _diskCache;

		// Token: 0x04003425 RID: 13349
		private ArrayList _sourceDependencies;
	}
}
