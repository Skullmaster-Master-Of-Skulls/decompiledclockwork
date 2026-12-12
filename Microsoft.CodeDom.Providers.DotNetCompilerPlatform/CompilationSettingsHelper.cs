using System;
using System.IO;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000007 RID: 7
	internal static class CompilationSettingsHelper
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002F69 File Offset: 0x00001169
		public static ICompilerSettings CSC2
		{
			get
			{
				return CompilationSettingsHelper._csc;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002F70 File Offset: 0x00001170
		public static ICompilerSettings VBC2
		{
			get
			{
				return CompilationSettingsHelper._vb;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002F78 File Offset: 0x00001178
		private static string CompilerFullPath(string relativePath)
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
		}

		// Token: 0x04000009 RID: 9
		private const int DefaultCompilerServerTTL = 10;

		// Token: 0x0400000A RID: 10
		private static ICompilerSettings _csc = new CompilerSettings(CompilationSettingsHelper.CompilerFullPath("bin\\roslyn\\csc.exe"), 10);

		// Token: 0x0400000B RID: 11
		private static ICompilerSettings _vb = new CompilerSettings(CompilationSettingsHelper.CompilerFullPath("bin\\roslyn\\vbc.exe"), 10);
	}
}
