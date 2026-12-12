using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000271 RID: 625
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPINFO
	{
		// Token: 0x06002672 RID: 9842 RVA: 0x00104910 File Offset: 0x00103D10
		internal tagDBPROPINFO()
		{
		}

		// Token: 0x04001801 RID: 6145
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszDescription;

		// Token: 0x04001802 RID: 6146
		internal int dwPropertyID;

		// Token: 0x04001803 RID: 6147
		internal int dwFlags;

		// Token: 0x04001804 RID: 6148
		internal short vtType;

		// Token: 0x04001805 RID: 6149
		[MarshalAs(UnmanagedType.Struct)]
		internal object vValue;
	}
}
