using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026F RID: 623
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBCOLUMNINFO
	{
		// Token: 0x06002670 RID: 9840 RVA: 0x001048C4 File Offset: 0x00103CC4
		internal tagDBCOLUMNINFO()
		{
		}

		// Token: 0x040017F5 RID: 6133
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszName;

		// Token: 0x040017F6 RID: 6134
		internal IntPtr pTypeInfo = (IntPtr)0;

		// Token: 0x040017F7 RID: 6135
		internal IntPtr iOrdinal = (IntPtr)0;

		// Token: 0x040017F8 RID: 6136
		internal int dwFlags;

		// Token: 0x040017F9 RID: 6137
		internal IntPtr ulColumnSize = (IntPtr)0;

		// Token: 0x040017FA RID: 6138
		internal short wType;

		// Token: 0x040017FB RID: 6139
		internal byte bPrecision;

		// Token: 0x040017FC RID: 6140
		internal byte bScale;

		// Token: 0x040017FD RID: 6141
		internal tagDBIDX columnid;
	}
}
