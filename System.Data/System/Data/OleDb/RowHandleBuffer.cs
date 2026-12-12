using System;
using System.Data.Common;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000260 RID: 608
	internal sealed class RowHandleBuffer : DbBuffer
	{
		// Token: 0x060020C5 RID: 8389 RVA: 0x002824D8 File Offset: 0x002818D8
		internal RowHandleBuffer(IntPtr rowHandleFetchCount)
			: base((int)rowHandleFetchCount * ADP.PtrSize)
		{
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x002824F8 File Offset: 0x002818F8
		internal IntPtr GetRowHandle(int index)
		{
			return base.ReadIntPtr(index * ADP.PtrSize);
		}
	}
}
