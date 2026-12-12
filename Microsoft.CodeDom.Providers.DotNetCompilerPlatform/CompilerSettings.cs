using System;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000006 RID: 6
	internal sealed class CompilerSettings : ICompilerSettings
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002F30 File Offset: 0x00001130
		public CompilerSettings(string compilerFullPath, int compilerServerTimeToLive)
		{
			if (string.IsNullOrEmpty(compilerFullPath))
			{
				throw new ArgumentNullException("compilerFullPath");
			}
			this._compilerFullPath = compilerFullPath;
			this._compilerServerTimeToLive = compilerServerTimeToLive;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002F59 File Offset: 0x00001159
		string ICompilerSettings.CompilerFullPath
		{
			get
			{
				return this._compilerFullPath;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002F61 File Offset: 0x00001161
		int ICompilerSettings.CompilerServerTimeToLive
		{
			get
			{
				return this._compilerServerTimeToLive;
			}
		}

		// Token: 0x04000007 RID: 7
		private readonly string _compilerFullPath;

		// Token: 0x04000008 RID: 8
		private readonly int _compilerServerTimeToLive;
	}
}
