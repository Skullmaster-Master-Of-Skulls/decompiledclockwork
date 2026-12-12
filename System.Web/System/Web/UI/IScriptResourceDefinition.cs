using System;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000268 RID: 616
	internal interface IScriptResourceDefinition
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001D41 RID: 7489
		string Path { get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001D42 RID: 7490
		string DebugPath { get; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001D43 RID: 7491
		string CdnPath { get; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001D44 RID: 7492
		string CdnDebugPath { get; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001D45 RID: 7493
		string CdnPathSecureConnection { get; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001D46 RID: 7494
		string CdnDebugPathSecureConnection { get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001D47 RID: 7495
		string ResourceName { get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001D48 RID: 7496
		Assembly ResourceAssembly { get; }
	}
}
