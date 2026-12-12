using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026A RID: 618
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBID
	{
		// Token: 0x040017E1 RID: 6113
		internal Guid uGuid;

		// Token: 0x040017E2 RID: 6114
		internal int eKind;

		// Token: 0x040017E3 RID: 6115
		internal IntPtr ulPropid;
	}
}
