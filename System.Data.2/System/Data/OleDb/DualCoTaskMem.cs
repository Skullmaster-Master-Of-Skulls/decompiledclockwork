using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000284 RID: 644
	internal sealed class DualCoTaskMem : SafeHandle
	{
		// Token: 0x060026FC RID: 9980 RVA: 0x001083DC File Offset: 0x001077DC
		private DualCoTaskMem()
			: base(IntPtr.Zero, true)
		{
			this.handle2 = IntPtr.Zero;
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00108400 File Offset: 0x00107800
		internal DualCoTaskMem(UnsafeNativeMethods.IDBInfo dbInfo, int[] literals, out int literalCount, out IntPtr literalInfo, out OleDbHResult hr)
			: this()
		{
			int num = ((literals != null) ? literals.Length : 0);
			Bid.Trace("<oledb.IDBInfo.GetLiteralInfo|API|OLEDB>\n");
			hr = dbInfo.GetLiteralInfo(num, literals, out literalCount, out this.handle, out this.handle2);
			literalInfo = this.handle;
			Bid.Trace("<oledb.IDBInfo.GetLiteralInfo|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x00108458 File Offset: 0x00107858
		internal DualCoTaskMem(UnsafeNativeMethods.IColumnsInfo columnsInfo, out IntPtr columnCount, out IntPtr columnInfos, out OleDbHResult hr)
			: this()
		{
			Bid.Trace("<oledb.IColumnsInfo.GetColumnInfo|API|OLEDB>\n");
			hr = columnsInfo.GetColumnInfo(out columnCount, out this.handle, out this.handle2);
			columnInfos = this.handle;
			Bid.Trace("<oledb.IColumnsInfo.GetColumnInfo|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x001084A0 File Offset: 0x001078A0
		internal DualCoTaskMem(UnsafeNativeMethods.IDBSchemaRowset dbSchemaRowset, out int schemaCount, out IntPtr schemaGuids, out IntPtr schemaRestrictions, out OleDbHResult hr)
			: this()
		{
			Bid.Trace("<oledb.IDBSchemaRowset.GetSchemas|API|OLEDB>\n");
			hr = dbSchemaRowset.GetSchemas(out schemaCount, out this.handle, out this.handle2);
			schemaGuids = this.handle;
			schemaRestrictions = this.handle2;
			Bid.Trace("<oledb.IDBSchemaRowset.GetSchemas|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x001084F4 File Offset: 0x001078F4
		internal DualCoTaskMem(UnsafeNativeMethods.IColumnsRowset icolumnsRowset, out IntPtr cOptColumns, out OleDbHResult hr)
			: base(IntPtr.Zero, true)
		{
			Bid.Trace("<oledb.IColumnsRowset.GetAvailableColumns|API|OLEDB>\n");
			hr = icolumnsRowset.GetAvailableColumns(out cOptColumns, out this.handle);
			Bid.Trace("<oledb.IColumnsRowset.GetAvailableColumns|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x00108534 File Offset: 0x00107934
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle && IntPtr.Zero == this.handle2;
			}
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x00108568 File Offset: 0x00107968
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				SafeNativeMethods.CoTaskMemFree(handle);
			}
			handle = this.handle2;
			this.handle2 = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				SafeNativeMethods.CoTaskMemFree(handle);
			}
			return true;
		}

		// Token: 0x040019EC RID: 6636
		private IntPtr handle2;
	}
}
