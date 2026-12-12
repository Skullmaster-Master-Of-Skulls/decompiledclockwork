using System;

namespace System.Data.SqlClient
{
	/// <summary>This enumeration provides additional information about the different notifications that can be received by the dependency event handler.</summary>
	// Token: 0x020001E7 RID: 487
	public enum SqlNotificationInfo
	{
		/// <summary>One or more tables were truncated.</summary>
		// Token: 0x0400114F RID: 4431
		Truncate,
		/// <summary>Data was changed by an INSERT statement.</summary>
		// Token: 0x04001150 RID: 4432
		Insert,
		/// <summary>Data was changed by an UPDATE statement.</summary>
		// Token: 0x04001151 RID: 4433
		Update,
		/// <summary>Data was changed by a DELETE statement.</summary>
		// Token: 0x04001152 RID: 4434
		Delete,
		/// <summary>An underlying object related to the query was dropped.</summary>
		// Token: 0x04001153 RID: 4435
		Drop,
		/// <summary>An underlying server object related to the query was modified.</summary>
		// Token: 0x04001154 RID: 4436
		Alter,
		/// <summary>The server was restarted (notifications are sent during restart.).</summary>
		// Token: 0x04001155 RID: 4437
		Restart,
		/// <summary>An internal server error occurred.</summary>
		// Token: 0x04001156 RID: 4438
		Error,
		/// <summary>A SELECT statement that cannot be notified or was provided.</summary>
		// Token: 0x04001157 RID: 4439
		Query,
		/// <summary>A statement was provided that cannot be notified (for example, an UPDATE statement).</summary>
		// Token: 0x04001158 RID: 4440
		Invalid,
		/// <summary>The SET options were not set appropriately at subscription time.</summary>
		// Token: 0x04001159 RID: 4441
		Options,
		/// <summary>The statement was executed under an isolation mode that was not valid (for example, Snapshot).</summary>
		// Token: 0x0400115A RID: 4442
		Isolation,
		/// <summary>The <see langword="SqlDependency" /> object has expired.</summary>
		// Token: 0x0400115B RID: 4443
		Expired,
		/// <summary>Fires as a result of server resource pressure.</summary>
		// Token: 0x0400115C RID: 4444
		Resource,
		/// <summary>A previous statement has caused query notifications to fire under the current transaction.</summary>
		// Token: 0x0400115D RID: 4445
		PreviousFire,
		/// <summary>The subscribing query causes the number of templates on one of the target tables to exceed the maximum allowable limit.</summary>
		// Token: 0x0400115E RID: 4446
		TemplateLimit,
		/// <summary>Used to distinguish the server-side cause for a query notification firing.</summary>
		// Token: 0x0400115F RID: 4447
		Merge,
		/// <summary>Used when the info option sent by the server was not recognized by the client.</summary>
		// Token: 0x04001160 RID: 4448
		Unknown = -1,
		/// <summary>The <see langword="SqlDependency" /> object already fired, and new commands cannot be added to it.</summary>
		// Token: 0x04001161 RID: 4449
		AlreadyChanged = -2
	}
}
