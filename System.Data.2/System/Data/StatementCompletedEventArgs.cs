using System;

namespace System.Data
{
	/// <summary>Provides additional information for the <see cref="E:System.Data.SqlClient.SqlCommand.StatementCompleted" /> event.</summary>
	// Token: 0x0200011E RID: 286
	public sealed class StatementCompletedEventArgs : EventArgs
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Data.StatementCompletedEventArgs" /> class.</summary>
		/// <param name="recordCount">Indicates the number of rows affected by the statement that caused the <see cref="E:System.Data.SqlClient.SqlCommand.StatementCompleted" /> event to occur.</param>
		// Token: 0x06001153 RID: 4435 RVA: 0x00085894 File Offset: 0x00084C94
		public StatementCompletedEventArgs(int recordCount)
		{
			this._recordCount = recordCount;
		}

		/// <summary>Indicates the number of rows affected by the statement that caused the <see cref="E:System.Data.SqlClient.SqlCommand.StatementCompleted" /> event to occur.</summary>
		/// <returns>The number of rows affected.</returns>
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000858B0 File Offset: 0x00084CB0
		public int RecordCount
		{
			get
			{
				return this._recordCount;
			}
		}

		// Token: 0x040005CB RID: 1483
		private readonly int _recordCount;
	}
}
