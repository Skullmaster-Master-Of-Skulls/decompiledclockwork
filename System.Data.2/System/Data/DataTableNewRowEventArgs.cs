using System;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="M:System.Data.DataTable.NewRow" /> method.</summary>
	// Token: 0x020000D2 RID: 210
	public sealed class DataTableNewRowEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Data.DataTableNewRowEventArgs" />.</summary>
		/// <param name="dataRow">The <see cref="T:System.Data.DataRow" /> being added.</param>
		// Token: 0x06000DCA RID: 3530 RVA: 0x00073B5C File Offset: 0x00072F5C
		public DataTableNewRowEventArgs(DataRow dataRow)
		{
			this.dataRow = dataRow;
		}

		/// <summary>Gets the row that is being added.</summary>
		/// <returns>The <see cref="T:System.Data.DataRow" /> that is being added.</returns>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00073B78 File Offset: 0x00072F78
		public DataRow Row
		{
			get
			{
				return this.dataRow;
			}
		}

		// Token: 0x04000404 RID: 1028
		private readonly DataRow dataRow;
	}
}
