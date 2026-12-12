using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000A0 RID: 160
	internal sealed class DataTablePropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00209908 File Offset: 0x00208D08
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00209928 File Offset: 0x00208D28
		internal DataTablePropertyDescriptor(DataTable dataTable)
			: base(dataTable.TableName, null)
		{
			this.table = dataTable;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00209958 File Offset: 0x00208D58
		public override Type ComponentType
		{
			get
			{
				return typeof(DataRowView);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00209978 File Offset: 0x00208D78
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00209988 File Offset: 0x00208D88
		public override Type PropertyType
		{
			get
			{
				return typeof(IBindingList);
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x002099A8 File Offset: 0x00208DA8
		public override bool Equals(object other)
		{
			if (other is DataTablePropertyDescriptor)
			{
				DataTablePropertyDescriptor dataTablePropertyDescriptor = (DataTablePropertyDescriptor)other;
				return dataTablePropertyDescriptor.Table == this.Table;
			}
			return false;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x002099D8 File Offset: 0x00208DD8
		public override int GetHashCode()
		{
			return this.Table.GetHashCode();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x002099F8 File Offset: 0x00208DF8
		public override bool CanResetValue(object component)
		{
			return false;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00209A08 File Offset: 0x00208E08
		public override object GetValue(object component)
		{
			DataViewManagerListItemTypeDescriptor dataViewManagerListItemTypeDescriptor = (DataViewManagerListItemTypeDescriptor)component;
			return dataViewManagerListItemTypeDescriptor.GetDataView(this.table);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00209A28 File Offset: 0x00208E28
		public override void ResetValue(object component)
		{
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00209A38 File Offset: 0x00208E38
		public override void SetValue(object component, object value)
		{
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00209A48 File Offset: 0x00208E48
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		// Token: 0x04000827 RID: 2087
		private DataTable table;
	}
}
