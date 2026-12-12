using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003B RID: 59
	internal class TypeInformation
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000109E2 File Offset: 0x0000EBE2
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000109EA File Offset: 0x0000EBEA
		public Type Type { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000109F3 File Offset: 0x0000EBF3
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x000109FB File Offset: 0x0000EBFB
		public PrimitiveTypeCode TypeCode { get; set; }
	}
}
