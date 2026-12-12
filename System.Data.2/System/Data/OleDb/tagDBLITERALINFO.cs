using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026B RID: 619
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBLITERALINFO
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x00104820 File Offset: 0x00103C20
		internal tagDBLITERALINFO()
		{
		}

		// Token: 0x040017E4 RID: 6116
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszLiteralValue;

		// Token: 0x040017E5 RID: 6117
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszInvalidChars;

		// Token: 0x040017E6 RID: 6118
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string pwszInvalidStartingChars;

		// Token: 0x040017E7 RID: 6119
		internal int it;

		// Token: 0x040017E8 RID: 6120
		internal int fSupported;

		// Token: 0x040017E9 RID: 6121
		internal int cchMaxLen;
	}
}
