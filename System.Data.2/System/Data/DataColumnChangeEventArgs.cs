using System;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataTable.ColumnChanging" /> event.</summary>
	// Token: 0x020000A8 RID: 168
	public class DataColumnChangeEventArgs : EventArgs
	{
		// Token: 0x060008D6 RID: 2262 RVA: 0x0005AA78 File Offset: 0x00059E78
		internal DataColumnChangeEventArgs(DataRow row)
		{
			this._row = row;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataColumnChangeEventArgs" /> class.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> of the column with the changing value.</param>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> with the changing value.</param>
		/// <param name="value">The new value.</param>
		// Token: 0x060008D7 RID: 2263 RVA: 0x0005AA94 File Offset: 0x00059E94
		public DataColumnChangeEventArgs(DataRow row, DataColumn column, object value)
		{
			this._row = row;
			this._column = column;
			this._proposedValue = value;
		}

		/// <summary>Gets the <see cref="T:System.Data.DataColumn" /> with a changing value.</summary>
		/// <returns>The <see cref="T:System.Data.DataColumn" /> with a changing value.</returns>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0005AABC File Offset: 0x00059EBC
		public DataColumn Column
		{
			get
			{
				return this._column;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataRow" /> of the column with a changing value.</summary>
		/// <returns>The <see cref="T:System.Data.DataRow" /> of the column with a changing value.</returns>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0005AAD0 File Offset: 0x00059ED0
		public DataRow Row
		{
			get
			{
				return this._row;
			}
		}

		/// <summary>Gets or sets the proposed new value for the column.</summary>
		/// <returns>The proposed value, of type <see cref="T:System.Object" />.</returns>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0005AAE4 File Offset: 0x00059EE4
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x0005AAF8 File Offset: 0x00059EF8
		public object ProposedValue
		{
			get
			{
				return this._proposedValue;
			}
			set
			{
				this._proposedValue = value;
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0005AB0C File Offset: 0x00059F0C
		internal void InitializeColumnChangeEvent(DataColumn column, object value)
		{
			this._column = column;
			this._proposedValue = value;
		}

		// Token: 0x04000317 RID: 791
		private readonly DataRow _row;

		// Token: 0x04000318 RID: 792
		private DataColumn _column;

		// Token: 0x04000319 RID: 793
		private object _proposedValue;
	}
}
