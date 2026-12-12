using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026E RID: 622
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPARAMS
	{
		// Token: 0x0600266F RID: 9839 RVA: 0x001048B0 File Offset: 0x00103CB0
		internal tagDBPARAMS()
		{
		}

		// Token: 0x040017F2 RID: 6130
		internal IntPtr pData;

		// Token: 0x040017F3 RID: 6131
		internal int cParamSets;

		// Token: 0x040017F4 RID: 6132
		internal IntPtr hAccessor;
	}
}
