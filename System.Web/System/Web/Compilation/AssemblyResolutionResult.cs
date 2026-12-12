using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Build.Framework;

namespace System.Web.Compilation
{
	// Token: 0x020007F6 RID: 2038
	internal class AssemblyResolutionResult
	{
		// Token: 0x17001B9B RID: 7067
		// (get) Token: 0x0600612E RID: 24878 RVA: 0x0014FF22 File Offset: 0x0014E122
		// (set) Token: 0x0600612F RID: 24879 RVA: 0x0014FF2A File Offset: 0x0014E12A
		internal ICollection<string> ResolvedFiles { get; set; }

		// Token: 0x17001B9C RID: 7068
		// (get) Token: 0x06006130 RID: 24880 RVA: 0x0014FF33 File Offset: 0x0014E133
		// (set) Token: 0x06006131 RID: 24881 RVA: 0x0014FF3B File Offset: 0x0014E13B
		internal ICollection<string> ResolvedFilesWithWarnings { get; set; }

		// Token: 0x17001B9D RID: 7069
		// (get) Token: 0x06006132 RID: 24882 RVA: 0x0014FF44 File Offset: 0x0014E144
		// (set) Token: 0x06006133 RID: 24883 RVA: 0x0014FF4C File Offset: 0x0014E14C
		internal ICollection<Assembly> UnresolvedAssemblies { get; set; }

		// Token: 0x17001B9E RID: 7070
		// (get) Token: 0x06006134 RID: 24884 RVA: 0x0014FF55 File Offset: 0x0014E155
		// (set) Token: 0x06006135 RID: 24885 RVA: 0x0014FF5D File Offset: 0x0014E15D
		internal ICollection<BuildErrorEventArgs> Errors { get; set; }

		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x06006136 RID: 24886 RVA: 0x0014FF66 File Offset: 0x0014E166
		// (set) Token: 0x06006137 RID: 24887 RVA: 0x0014FF6E File Offset: 0x0014E16E
		internal ICollection<BuildWarningEventArgs> Warnings { get; set; }
	}
}
