using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027B RID: 635
	internal struct IOpenRowsetWrapper : IDisposable
	{
		// Token: 0x0600269B RID: 9883 RVA: 0x00105544 File Offset: 0x00104944
		internal IOpenRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = unknown as UnsafeNativeMethods.IOpenRowset;
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x00105564 File Offset: 0x00104964
		internal UnsafeNativeMethods.IOpenRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x00105578 File Offset: 0x00104978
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

		// Token: 0x0400183E RID: 6206
		private object _unknown;

		// Token: 0x0400183F RID: 6207
		private UnsafeNativeMethods.IOpenRowset _value;
	}
}
