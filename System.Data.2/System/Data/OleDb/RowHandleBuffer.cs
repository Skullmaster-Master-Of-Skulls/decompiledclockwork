using System;
using System.Data.Common;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000285 RID: 645
	internal sealed class RowHandleBuffer : DbBuffer
	{
		// Token: 0x06002703 RID: 9987 RVA: 0x001085C0 File Offset: 0x001079C0
		internal RowHandleBuffer(IntPtr rowHandleFetchCount)
			: base((int)rowHandleFetchCount * ADP.PtrSize)
		{
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x001085E0 File Offset: 0x001079E0
		internal IntPtr GetRowHandle(int index)
		{
			return base.ReadIntPtr(index * ADP.PtrSize);
		}
	}
}
