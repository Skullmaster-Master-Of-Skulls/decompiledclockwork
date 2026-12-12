using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026D RID: 621
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROP
	{
		// Token: 0x0600266D RID: 9837 RVA: 0x0010486C File Offset: 0x00103C6C
		internal tagDBPROP()
		{
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x00104880 File Offset: 0x00103C80
		internal tagDBPROP(int propertyID, bool required, object value)
		{
			this.dwPropertyID = propertyID;
			this.dwOptions = (required ? 0 : 1);
			this.vValue = value;
		}

		// Token: 0x040017ED RID: 6125
		internal int dwPropertyID;

		// Token: 0x040017EE RID: 6126
		internal int dwOptions;

		// Token: 0x040017EF RID: 6127
		internal OleDbPropertyStatus dwStatus;

		// Token: 0x040017F0 RID: 6128
		internal tagDBIDX columnid;

		// Token: 0x040017F1 RID: 6129
		[MarshalAs(UnmanagedType.Struct)]
		internal object vValue;
	}
}
