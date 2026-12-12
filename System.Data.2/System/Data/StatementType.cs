using System;

namespace System.Data
{
	/// <summary>Specifies the type of SQL query to be used by the <see cref="T:System.Data.OleDb.OleDbRowUpdatedEventArgs" />, <see cref="T:System.Data.OleDb.OleDbRowUpdatingEventArgs" />, <see cref="T:System.Data.SqlClient.SqlRowUpdatedEventArgs" />, or <see cref="T:System.Data.SqlClient.SqlRowUpdatingEventArgs" /> class.</summary>
	// Token: 0x02000131 RID: 305
	public enum StatementType
	{
		/// <summary>An SQL query that is a SELECT statement.</summary>
		// Token: 0x04000640 RID: 1600
		Select,
		/// <summary>An SQL query that is an INSERT statement.</summary>
		// Token: 0x04000641 RID: 1601
		Insert,
		/// <summary>An SQL query that is an UPDATE statement.</summary>
		// Token: 0x04000642 RID: 1602
		Update,
		/// <summary>An SQL query that is a DELETE statement.</summary>
		// Token: 0x04000643 RID: 1603
		Delete,
		/// <summary>A SQL query that is a batch statement.</summary>
		// Token: 0x04000644 RID: 1604
		Batch
	}
}
