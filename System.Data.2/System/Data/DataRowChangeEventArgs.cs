using System;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataTable.RowChanged" />, <see cref="E:System.Data.DataTable.RowChanging" />, <see cref="M:System.Data.DataTable.OnRowDeleting(System.Data.DataRowChangeEventArgs)" />, and <see cref="M:System.Data.DataTable.OnRowDeleted(System.Data.DataRowChangeEventArgs)" /> events.</summary>
	// Token: 0x020000C0 RID: 192
	public class DataRowChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRowChangeEventArgs" /> class.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> upon which an action is occuring.</param>
		/// <param name="action">One of the <see cref="T:System.Data.DataRowAction" /> values.</param>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00062D44 File Offset: 0x00062144
		public DataRowChangeEventArgs(DataRow row, DataRowAction action)
		{
			this.row = row;
			this.action = action;
		}

		/// <summary>Gets the row upon which an action has occurred.</summary>
		/// <returns>The <see cref="T:System.Data.DataRow" /> upon which an action has occurred.</returns>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00062D68 File Offset: 0x00062168
		public DataRow Row
		{
			get
			{
				return this.row;
			}
		}

		/// <summary>Gets the action that has occurred on a <see cref="T:System.Data.DataRow" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.DataRowAction" /> values.</returns>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00062D7C File Offset: 0x0006217C
		public DataRowAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x04000363 RID: 867
		private DataRow row;

		// Token: 0x04000364 RID: 868
		private DataRowAction action;
	}
}
