using System;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="M:System.Data.DataTable.Clear" /> method.</summary>
	// Token: 0x020000CF RID: 207
	public sealed class DataTableClearEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTableClearEventArgs" /> class.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> whose rows are being cleared.</param>
		// Token: 0x06000D93 RID: 3475 RVA: 0x00072A94 File Offset: 0x00071E94
		public DataTableClearEventArgs(DataTable dataTable)
		{
			this.dataTable = dataTable;
		}

		/// <summary>Gets the table whose rows are being cleared.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> whose rows are being cleared.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00072AB0 File Offset: 0x00071EB0
		public DataTable Table
		{
			get
			{
				return this.dataTable;
			}
		}

		/// <summary>Gets the table name whose rows are being cleared.</summary>
		/// <returns>A <see cref="T:System.String" /> indicating the table name.</returns>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00072AC4 File Offset: 0x00071EC4
		public string TableName
		{
			get
			{
				return this.dataTable.TableName;
			}
		}

		/// <summary>Gets the namespace of the table whose rows are being cleared.</summary>
		/// <returns>A <see cref="T:System.String" /> indicating the namespace name.</returns>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00072ADC File Offset: 0x00071EDC
		public string TableNamespace
		{
			get
			{
				return this.dataTable.Namespace;
			}
		}

		// Token: 0x040003FB RID: 1019
		private readonly DataTable dataTable;
	}
}
