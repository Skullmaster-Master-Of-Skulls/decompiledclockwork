using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000272 RID: 626
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct tagDBPROPIDSET
	{
		// Token: 0x04001806 RID: 6150
		internal IntPtr rgPropertyIDs;

		// Token: 0x04001807 RID: 6151
		internal int cPropertyIDs;

		// Token: 0x04001808 RID: 6152
		internal Guid guidPropertySet;
	}
}
