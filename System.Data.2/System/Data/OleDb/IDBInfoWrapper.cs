using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000278 RID: 632
	internal struct IDBInfoWrapper : IDisposable
	{
		// Token: 0x06002692 RID: 9874 RVA: 0x00105424 File Offset: 0x00104824
		internal IDBInfoWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = unknown as UnsafeNativeMethods.IDBInfo;
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x00105444 File Offset: 0x00104844
		internal UnsafeNativeMethods.IDBInfo Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x00105458 File Offset: 0x00104858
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

		// Token: 0x04001838 RID: 6200
		private object _unknown;

		// Token: 0x04001839 RID: 6201
		private UnsafeNativeMethods.IDBInfo _value;
	}
}
