using System;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000800 RID: 2048
	internal class ApplicationBrowserCapabilitiesBuildProvider : BuildProvider
	{
		// Token: 0x060061C3 RID: 25027 RVA: 0x00155DDC File Offset: 0x00153FDC
		internal ApplicationBrowserCapabilitiesBuildProvider()
		{
			this._codeGenerator = new ApplicationBrowserCapabilitiesCodeGenerator(this);
		}

		// Token: 0x060061C4 RID: 25028 RVA: 0x00155DF0 File Offset: 0x00153FF0
		internal void AddFile(string virtualPath)
		{
			string text = HostingEnvironment.MapPathInternal(virtualPath);
			this._codeGenerator.AddFile(text);
		}

		// Token: 0x060061C5 RID: 25029 RVA: 0x00155E10 File Offset: 0x00154010
		public override void GenerateCode(AssemblyBuilder assemblyBuilder)
		{
			this._codeGenerator.GenerateCode(assemblyBuilder);
		}

		// Token: 0x040032D4 RID: 13012
		private ApplicationBrowserCapabilitiesCodeGenerator _codeGenerator;
	}
}
