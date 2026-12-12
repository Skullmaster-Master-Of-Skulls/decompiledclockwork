using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000266 RID: 614
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBPARAMBINDINFO
	{
		// Token: 0x040017C0 RID: 6080
		internal IntPtr pwszDataSourceType;

		// Token: 0x040017C1 RID: 6081
		internal IntPtr pwszName;

		// Token: 0x040017C2 RID: 6082
		internal IntPtr ulParamSize;

		// Token: 0x040017C3 RID: 6083
		internal int dwFlags;

		// Token: 0x040017C4 RID: 6084
		internal byte bPrecision;

		// Token: 0x040017C5 RID: 6085
		internal byte bScale;
	}
}
