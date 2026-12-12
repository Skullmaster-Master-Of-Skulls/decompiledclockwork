using System;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200026C RID: 620
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal sealed class tagDBPROPSET
	{
		// Token: 0x0600266B RID: 9835 RVA: 0x00104834 File Offset: 0x00103C34
		internal tagDBPROPSET()
		{
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x00104848 File Offset: 0x00103C48
		internal tagDBPROPSET(int propertyCount, Guid propertySet)
		{
			this.cProperties = propertyCount;
			this.guidPropertySet = propertySet;
		}

		// Token: 0x040017EA RID: 6122
		internal IntPtr rgProperties;

		// Token: 0x040017EB RID: 6123
		internal int cProperties;

		// Token: 0x040017EC RID: 6124
		internal Guid guidPropertySet;
	}
}
