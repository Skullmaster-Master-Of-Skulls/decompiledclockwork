using System;
using System.ComponentModel;

namespace System.Data
{
	/// <summary>Represents the default settings for <see cref="P:System.Data.DataView.ApplyDefaultSort" />, <see cref="P:System.Data.DataView.DataViewManager" />, <see cref="P:System.Data.DataView.RowFilter" />, <see cref="P:System.Data.DataView.RowStateFilter" />, <see cref="P:System.Data.DataView.Sort" />, and <see cref="P:System.Data.DataView.Table" /> for DataViews created from the <see cref="T:System.Data.DataViewManager" />.</summary>
	// Token: 0x020000DD RID: 221
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class DataViewSetting
	{
		// Token: 0x06000EEB RID: 3819 RVA: 0x000789B8 File Offset: 0x00077DB8
		internal DataViewSetting()
		{
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000789EC File Offset: 0x00077DEC
		internal DataViewSetting(string sort, string rowFilter, DataViewRowState rowStateFilter)
		{
			this.sort = sort;
			this.rowFilter = rowFilter;
			this.rowStateFilter = rowStateFilter;
		}

		/// <summary>Gets or sets a value indicating whether to use the default sort.</summary>
		/// <returns>
		///   <see langword="true" /> if the default sort is used; otherwise <see langword="false" />.</returns>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00078A34 File Offset: 0x00077E34
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00078A48 File Offset: 0x00077E48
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

		/// <summary>Gets the <see cref="T:System.Data.DataViewManager" /> that contains this <see cref="T:System.Data.DataViewSetting" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataViewManager" /> object.</returns>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00078A68 File Offset: 0x00077E68
		[Browsable(false)]
		public DataViewManager DataViewManager
		{
			get
			{
				return this.dataViewManager;
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00078A7C File Offset: 0x00077E7C
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
			if (this.dataViewManager != dataViewManager)
			{
				DataViewManager dataViewManager2 = this.dataViewManager;
				this.dataViewManager = dataViewManager;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> to which the <see cref="T:System.Data.DataViewSetting" /> properties apply.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> object.</returns>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00078AA0 File Offset: 0x00077EA0
		[Browsable(false)]
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00078AB4 File Offset: 0x00077EB4
		internal void SetDataTable(DataTable table)
		{
			if (this.table != table)
			{
				DataTable dataTable = this.table;
				this.table = table;
			}
		}

		/// <summary>Gets or sets the filter to apply in the <see cref="T:System.Data.DataView" />. See <see cref="P:System.Data.DataView.RowFilter" /> for a code sample using RowFilter.</summary>
		/// <returns>A string that contains the filter to apply.</returns>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00078AD8 File Offset: 0x00077ED8
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x00078AEC File Offset: 0x00077EEC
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

		/// <summary>Gets or sets a value indicating whether to display Current, Deleted, Modified Current, ModifiedOriginal, New, Original, Unchanged, or no rows in the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>A value that indicates which rows to display.</returns>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00078B18 File Offset: 0x00077F18
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x00078B2C File Offset: 0x00077F2C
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

		/// <summary>Gets or sets a value indicating the sort to apply in the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>The sort to apply in the <see cref="T:System.Data.DataView" />.</returns>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00078B4C File Offset: 0x00077F4C
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x00078B60 File Offset: 0x00077F60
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

		// Token: 0x0400044D RID: 1101
		private DataViewManager dataViewManager;

		// Token: 0x0400044E RID: 1102
		private DataTable table;

		// Token: 0x0400044F RID: 1103
		private string sort = "";

		// Token: 0x04000450 RID: 1104
		private string rowFilter = "";

		// Token: 0x04000451 RID: 1105
		private DataViewRowState rowStateFilter = DataViewRowState.CurrentRows;

		// Token: 0x04000452 RID: 1106
		private bool applyDefaultSort;
	}
}
