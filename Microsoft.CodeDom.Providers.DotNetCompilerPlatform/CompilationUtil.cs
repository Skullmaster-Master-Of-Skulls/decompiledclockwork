using System;
using System.CodeDom.Compiler;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000008 RID: 8
	internal static class CompilationUtil
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002FC5 File Offset: 0x000011C5
		internal static void PrependCompilerOption(CompilerParameters compilParams, string compilerOptions)
		{
			if (compilParams.CompilerOptions == null)
			{
				compilParams.CompilerOptions = compilerOptions;
				return;
			}
			compilParams.CompilerOptions = compilerOptions + " " + compilParams.CompilerOptions;
		}
	}
}
