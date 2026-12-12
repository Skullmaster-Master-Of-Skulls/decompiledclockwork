using System;

namespace System.Web.Compilation
{
	// Token: 0x0200080F RID: 2063
	internal enum BuildResultTypeCode
	{
		// Token: 0x04003356 RID: 13142
		Invalid = -1,
		// Token: 0x04003357 RID: 13143
		BuildResultCompiledAssembly = 1,
		// Token: 0x04003358 RID: 13144
		BuildResultCompiledType,
		// Token: 0x04003359 RID: 13145
		BuildResultCompiledTemplateType,
		// Token: 0x0400335A RID: 13146
		BuildResultCustomString = 5,
		// Token: 0x0400335B RID: 13147
		BuildResultMainCodeAssembly,
		// Token: 0x0400335C RID: 13148
		BuildResultCodeCompileUnit,
		// Token: 0x0400335D RID: 13149
		BuildResultCompiledGlobalAsaxType,
		// Token: 0x0400335E RID: 13150
		BuildResultResourceAssembly
	}
}
