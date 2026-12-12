using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027C RID: 636
	internal struct ITransactionJoinWrapper : IDisposable
	{
		// Token: 0x0600269E RID: 9886 RVA: 0x001055A4 File Offset: 0x001049A4
		internal ITransactionJoinWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = unknown as NativeMethods.ITransactionJoin;
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600269F RID: 9887 RVA: 0x001055C4 File Offset: 0x001049C4
		internal NativeMethods.ITransactionJoin Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x001055D8 File Offset: 0x001049D8
		public void Dispose()
		{
			object unknown = this._unknown;
			this._unknown = null;
			this._value = null;
			if (unknown != null)
			{
				Marshal.ReleaseComObject(unknown);
			}
		}

		// Token: 0x04001840 RID: 6208
		private object _unknown;

		// Token: 0x04001841 RID: 6209
		private NativeMethods.ITransactionJoin _value;
	}
}
