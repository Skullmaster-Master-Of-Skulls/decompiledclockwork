using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027A RID: 634
	internal struct IDBSchemaRowsetWrapper : IDisposable
	{
		// Token: 0x06002698 RID: 9880 RVA: 0x001054E4 File Offset: 0x001048E4
		internal IDBSchemaRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = unknown as UnsafeNativeMethods.IDBSchemaRowset;
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002699 RID: 9881 RVA: 0x00105504 File Offset: 0x00104904
		internal UnsafeNativeMethods.IDBSchemaRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x00105518 File Offset: 0x00104918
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

		// Token: 0x0400183C RID: 6204
		private object _unknown;

		// Token: 0x0400183D RID: 6205
		private UnsafeNativeMethods.IDBSchemaRowset _value;
	}
}
