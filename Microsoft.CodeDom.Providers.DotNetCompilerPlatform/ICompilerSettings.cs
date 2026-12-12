using System;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000005 RID: 5
	internal interface ICompilerSettings
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34
		string CompilerFullPath { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000023 RID: 35
		int CompilerServerTimeToLive { get; }
	}
}
