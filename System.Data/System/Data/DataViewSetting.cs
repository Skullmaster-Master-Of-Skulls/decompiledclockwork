using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000AE RID: 174
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class DataViewSetting
	{
		// Token: 0x06000BE4 RID: 3044 RVA: 0x0020F0D8 File Offset: 0x0020E4D8
		internal DataViewSetting()
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0020F118 File Offset: 0x0020E518
		internal DataViewSetting(string sort, string rowFilter, DataViewRowState rowStateFilter)
		{
			this.sort = sort;
			this.rowFilter = rowFilter;
			this.rowStateFilter = rowStateFilter;
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0020F168 File Offset: 0x0020E568
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x0020F188 File Offset: 0x0020E588
		public bool ApplyDefaultSort
		{
			get
			{
				return this.applyDefaultSort;
			}
			set
			{
				if (this.applyDefaultSort != value)
				{
					this.applyDefaultSort = value;
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0020F1A8 File Offset: 0x0020E5A8
		[Browsable(false)]
		public DataViewManager DataViewManager
		{
			get
			{
				return this.dataViewManager;
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0020F1C8 File Offset: 0x0020E5C8
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
			if (this.dataViewManager != dataViewManager)
			{
				DataViewManager dataViewManager2 = this.dataViewManager;
				this.dataViewManager = dataViewManager;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0020F1F8 File Offset: 0x0020E5F8
		[Browsable(false)]
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0020F218 File Offset: 0x0020E618
		internal void SetDataTable(DataTable table)
		{
			if (this.table != table)
			{
				DataTable dataTable = this.table;
				this.table = table;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0020F248 File Offset: 0x0020E648
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x0020F268 File Offset: 0x0020E668
		public string RowFilter
		{
			get
			{
				return this.rowFilter;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.rowFilter != value)
				{
					this.rowFilter = value;
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0020F298 File Offset: 0x0020E698
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0020F2B8 File Offset: 0x0020E6B8
		public DataViewRowState RowStateFilter
		{
			get
			{
				return this.rowStateFilter;
			}
			set
			{
				if (this.rowStateFilter != value)
				{
					this.rowStateFilter = value;
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x0020F2D8 File Offset: 0x0020E6D8
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x0020F2F8 File Offset: 0x0020E6F8
		public string Sort
		{
			get
			{
				return this.sort;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (this.sort != value)
				{
					this.sort = value;
				}
			}
		}

		// Token: 0x04000871 RID: 2161
		private DataViewManager dataViewManager;

		// Token: 0x04000872 RID: 2162
		private DataTable table;

		// Token: 0x04000873 RID: 2163
		private string sort = "";

		// Token: 0x04000874 RID: 2164
		private string rowFilter = "";

		// Token: 0x04000875 RID: 2165
		private DataViewRowState rowStateFilter = DataViewRowState.CurrentRows;

		// Token: 0x04000876 RID: 2166
		private bool applyDefaultSort;
	}
}
