using System;

namespace System.Data.SqlClient
{
	/// <summary>Indicates the source of the notification received by the dependency event handler.</summary>
	// Token: 0x020001E8 RID: 488
	public enum SqlNotificationSource
	{
		/// <summary>Data has changed; for example, an insert, update, delete, or truncate operation occurred.</summary>
		// Token: 0x04001163 RID: 4451
		Data,
		/// <summary>The subscription time-out expired.</summary>
		// Token: 0x04001164 RID: 4452
		Timeout,
		/// <summary>A database object changed; for example, an underlying object related to the query was dropped or modified.</summary>
		// Token: 0x04001165 RID: 4453
		Object,
		/// <summary>The database state changed; for example, the database related to the query was dropped or detached.</summary>
		// Token: 0x04001166 RID: 4454
		Database,
		/// <summary>A system-related event occurred. For example, there was an internal error, the server was restarted, or resource pressure caused the invalidation.</summary>
		// Token: 0x04001167 RID: 4455
		System,
		/// <summary>The Transact-SQL statement is not valid for notifications; for example, a SELECT statement that could not be notified or a non-SELECT statement was executed.</summary>
		// Token: 0x04001168 RID: 4456
		Statement,
		/// <summary>The run-time environment was not compatible with notifications; for example, the isolation level was set to snapshot, or one or more SET options are not compatible.</summary>
		// Token: 0x04001169 RID: 4457
		Environment,
		/// <summary>A run-time error occurred during execution.</summary>
		// Token: 0x0400116A RID: 4458
		Execution,
		/// <summary>Internal only; not intended to be used in your code.</summary>
		// Token: 0x0400116B RID: 4459
		Owner,
		/// <summary>Used when the source option sent by the server was not recognized by the client.</summary>
		// Token: 0x0400116C RID: 4460
		Unknown = -1,
		/// <summary>A client-initiated notification occurred, such as a client-side time-out or as a result of attempting to add a command to a dependency that has already fired.</summary>
		// Token: 0x0400116D RID: 4461
		Client = -2
	}
}
