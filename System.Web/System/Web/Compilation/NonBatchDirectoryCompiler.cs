using System;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200084C RID: 2124
	internal class NonBatchDirectoryCompiler
	{
		// Token: 0x060064D7 RID: 25815 RVA: 0x00161204 File Offset: 0x0015F404
		internal NonBatchDirectoryCompiler(VirtualDirectory vdir)
		{
			this._vdir = vdir;
			this._compConfig = MTConfigUtil.GetCompilationConfig(this._vdir.VirtualPath);
		}

		// Token: 0x060064D8 RID: 25816 RVA: 0x0016122C File Offset: 0x0015F42C
		internal void Process()
		{
			foreach (object obj in this._vdir.Files)
			{
				VirtualFile virtualFile = (VirtualFile)obj;
				string extension = UrlPath.GetExtension(virtualFile.VirtualPath);
				Type buildProviderTypeFromExtension = CompilationUtil.GetBuildProviderTypeFromExtension(this._compConfig, extension, BuildProviderAppliesTo.Web, false);
				if (!(buildProviderTypeFromExtension == null) && !(buildProviderTypeFromExtension == typeof(SourceFileBuildProvider)) && !(buildProviderTypeFromExtension == typeof(ResXBuildProvider)))
				{
					BuildManager.GetVPathBuildResult(virtualFile.VirtualPathObject);
				}
			}
		}

		// Token: 0x04003404 RID: 13316
		private CompilationSection _compConfig;

		// Token: 0x04003405 RID: 13317
		private VirtualDirectory _vdir;
	}
}
