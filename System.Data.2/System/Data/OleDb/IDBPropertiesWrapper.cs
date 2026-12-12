using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000279 RID: 633
	internal struct IDBPropertiesWrapper : IDisposable
	{
		// Token: 0x06002695 RID: 9877 RVA: 0x00105484 File Offset: 0x00104884
		internal IDBPropertiesWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = unknown as UnsafeNativeMethods.IDBProperties;
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x001054A4 File Offset: 0x001048A4
		internal UnsafeNativeMethods.IDBProperties Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x001054B8 File Offset: 0x001048B8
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

		// Token: 0x0400183A RID: 6202
		private object _unknown;

		// Token: 0x0400183B RID: 6203
		private UnsafeNativeMethods.IDBProperties _value;
	}
}
