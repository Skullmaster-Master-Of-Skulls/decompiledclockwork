using System;

namespace System.Data.Entity
{
	/// <summary>
	/// Controls the transaction creation behavior while executing a database command or query.
	/// </summary>
	// Token: 0x020001D6 RID: 470
	public enum TransactionalBehavior
	{
		/// <summary>
		/// If no transaction is present then a new transaction will be used for the operation.
		/// </summary>
		// Token: 0x040004B0 RID: 1200
		EnsureTransaction,
		/// <summary>
		/// If an existing transaction is present then use it, otherwise execute the command or query without a transaction.
		/// </summary>
		// Token: 0x040004B1 RID: 1201
		DoNotEnsureTransaction
	}
}
