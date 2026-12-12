using System;
using System.Collections;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000852 RID: 2130
	internal class GlobalPageThemeBuildProvider : PageThemeBuildProvider
	{
		// Token: 0x060064FD RID: 25853 RVA: 0x00162A96 File Offset: 0x00160C96
		internal GlobalPageThemeBuildProvider(VirtualPath virtualDirPath)
			: base(virtualDirPath)
		{
			this._virtualDirPath = virtualDirPath;
		}

		// Token: 0x17001C6A RID: 7274
		// (get) Token: 0x060064FE RID: 25854 RVA: 0x00162AA6 File Offset: 0x00160CA6
		internal override string AssemblyNamePrefix
		{
			get
			{
				return "App_GlobalTheme_";
			}
		}

		// Token: 0x17001C6B RID: 7275
		// (get) Token: 0x060064FF RID: 25855 RVA: 0x00162AB0 File Offset: 0x00160CB0
		public override ICollection VirtualPathDependencies
		{
			get
			{
				ICollection virtualPathDependencies = base.VirtualPathDependencies;
				string fileName = this._virtualDirPath.FileName;
				CaseInsensitiveStringSet caseInsensitiveStringSet = new CaseInsensitiveStringSet();
				caseInsensitiveStringSet.AddCollection(virtualPathDependencies);
				string text = UrlPath.SimpleCombine(HttpRuntime.AppDomainAppVirtualPathString, "App_Themes");
				string text2 = text + "/" + fileName;
				if (HostingEnvironment.VirtualPathProvider.DirectoryExists(text2))
				{
					caseInsensitiveStringSet.Add(text2);
				}
				else
				{
					caseInsensitiveStringSet.Add(text);
				}
				return caseInsensitiveStringSet;
			}
		}

		// Token: 0x04003417 RID: 13335
		private VirtualPath _virtualDirPath;
	}
}
