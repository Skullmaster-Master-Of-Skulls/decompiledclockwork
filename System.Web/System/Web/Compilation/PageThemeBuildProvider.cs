using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x02000851 RID: 2129
	internal class PageThemeBuildProvider : BaseTemplateBuildProvider
	{
		// Token: 0x060064F7 RID: 25847 RVA: 0x001629F2 File Offset: 0x00160BF2
		internal PageThemeBuildProvider(VirtualPath virtualDirPath)
		{
			this._virtualDirPath = virtualDirPath;
			base.SetVirtualPath(virtualDirPath);
		}

		// Token: 0x17001C69 RID: 7273
		// (get) Token: 0x060064F8 RID: 25848 RVA: 0x00162A08 File Offset: 0x00160C08
		internal virtual string AssemblyNamePrefix
		{
			get
			{
				return "App_Theme_";
			}
		}

		// Token: 0x060064F9 RID: 25849 RVA: 0x00162A0F File Offset: 0x00160C0F
		internal void AddSkinFile(VirtualPath virtualPath)
		{
			if (this._skinFileList == null)
			{
				this._skinFileList = new StringCollection();
			}
			this._skinFileList.Add(virtualPath.VirtualPathString);
		}

		// Token: 0x060064FA RID: 25850 RVA: 0x00162A36 File Offset: 0x00160C36
		internal void AddCssFile(VirtualPath virtualPath)
		{
			if (this._cssFileList == null)
			{
				this._cssFileList = new ArrayList();
			}
			this._cssFileList.Add(virtualPath.AppRelativeVirtualPathString);
		}

		// Token: 0x060064FB RID: 25851 RVA: 0x00162A5D File Offset: 0x00160C5D
		protected override TemplateParser CreateParser()
		{
			if (this._cssFileList != null)
			{
				this._cssFileList.Sort();
			}
			return new PageThemeParser(this._virtualDirPath, this._skinFileList, this._cssFileList);
		}

		// Token: 0x060064FC RID: 25852 RVA: 0x00162A89 File Offset: 0x00160C89
		internal override BaseCodeDomTreeGenerator CreateCodeDomTreeGenerator(TemplateParser parser)
		{
			return new PageThemeCodeDomTreeGenerator((PageThemeParser)parser);
		}

		// Token: 0x04003414 RID: 13332
		private VirtualPath _virtualDirPath;

		// Token: 0x04003415 RID: 13333
		private IList _skinFileList;

		// Token: 0x04003416 RID: 13334
		private ArrayList _cssFileList;
	}
}
