using System;

namespace System.Data
{
	/// <summary>Occurs when a target and source <see langword="DataRow" /> have the same primary key value, and the <see cref="P:System.Data.DataSet.EnforceConstraints" /> property is set to true.</summary>
	// Token: 0x0200010F RID: 271
	public class MergeFailedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of a <see cref="T:System.Data.MergeFailedEventArgs" /> class with the <see cref="T:System.Data.DataTable" /> and a description of the merge conflict.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> object.</param>
		/// <param name="conflict">A description of the merge conflict.</param>
		// Token: 0x060010DA RID: 4314 RVA: 0x00081F6C File Offset: 0x0008136C
		public MergeFailedEventArgs(DataTable table, string conflict)
		{
			this.table = table;
			this.conflict = conflict;
		}

		/// <summary>Returns the <see cref="T:System.Data.DataTable" /> object.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> object.</returns>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x00081F90 File Offset: 0x00081390
		public DataTable Table
		{
			get
			{
				return this.table;
			}
		}

		/// <summary>Returns a description of the merge conflict.</summary>
		/// <returns>A description of the merge conflict.</returns>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x00081FA4 File Offset: 0x000813A4
		public string Conflict
		{
			get
			{
				return this.conflict;
			}
		}

		// Token: 0x04000585 RID: 1413
		private DataTable table;

		// Token: 0x04000586 RID: 1414
		private string conflict;
	}
}
