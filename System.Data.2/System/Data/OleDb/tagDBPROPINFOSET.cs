using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000270 RID: 624
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPINFOSET
	{
		// Token: 0x06002671 RID: 9841 RVA: 0x001048FC File Offset: 0x00103CFC
		internal tagDBPROPINFOSET()
		{
		}

		// Token: 0x040017FE RID: 6142
		internal IntPtr rgPropertyInfos;

		// Token: 0x040017FF RID: 6143
		internal int cPropertyInfos;

		// Token: 0x04001800 RID: 6144
		internal Guid guidPropertySet;
	}
}
