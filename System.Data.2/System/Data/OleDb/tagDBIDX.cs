using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000269 RID: 617
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBIDX
	{
		// Token: 0x040017DE RID: 6110
		internal Guid uGuid;

		// Token: 0x040017DF RID: 6111
		internal int eKind;

		// Token: 0x040017E0 RID: 6112
		internal IntPtr ulPropid;
	}
}
