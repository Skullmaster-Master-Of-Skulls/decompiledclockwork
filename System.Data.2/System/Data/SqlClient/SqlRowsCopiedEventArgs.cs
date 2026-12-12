using System;

namespace System.Data.SqlClient
{
	/// <summary>Represents the set of arguments passed to the <see cref="T:System.Data.SqlClient.SqlRowsCopiedEventHandler" />.</summary>
	// Token: 0x020001A2 RID: 418
	public class SqlRowsCopiedEventArgs : EventArgs
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.SqlClient.SqlRowsCopiedEventArgs" /> object.</summary>
		/// <param name="rowsCopied">An <see cref="T:System.Int64" /> that indicates the number of rows copied during the current bulk copy operation.</param>
		// Token: 0x0600184E RID: 6222 RVA: 0x000AC2E0 File Offset: 0x000AB6E0
		public SqlRowsCopiedEventArgs(long rowsCopied)
		{
			this._rowsCopied = rowsCopied;
		}

		/// <summary>Gets or sets a value that indicates whether the bulk copy operation should be aborted.</summary>
		/// <returns>
		///   <see langword="true" /> if the bulk copy operation should be aborted; otherwise <see langword="false" />.</returns>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x000AC2FC File Offset: 0x000AB6FC
		// (set) Token: 0x06001850 RID: 6224 RVA: 0x000AC310 File Offset: 0x000AB710
		public bool Abort
		{
			get
			{
				return this._abort;
			}
			set
			{
				this._abort = value;
			}
		}

		/// <summary>Gets a value that returns the number of rows copied during the current bulk copy operation.</summary>
		/// <returns>
		///   <see langword="int" /> that returns the number of rows copied.</returns>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000AC324 File Offset: 0x000AB724
		public long RowsCopied
		{
			get
			{
				return this._rowsCopied;
			}
		}

		// Token: 0x04000EA7 RID: 3751
		private bool _abort;

		// Token: 0x04000EA8 RID: 3752
		private long _rowsCopied;
	}
}
