using System;

namespace System.Web.Management
{
	/// <summary>Specifies the type of event notification.</summary>
	// Token: 0x0200017F RID: 383
	public enum EventNotificationType
	{
		/// <summary>The notification of an event is triggered on a regularly scheduled interval.</summary>
		// Token: 0x040015A6 RID: 5542
		Regular,
		/// <summary>Notification triggered by exceeding the urgent event threshold.</summary>
		// Token: 0x040015A7 RID: 5543
		Urgent,
		/// <summary>The notification of an event is triggered by a requested flush.</summary>
		// Token: 0x040015A8 RID: 5544
		Flush,
		/// <summary>Every event is treated as if a flush has occurred.</summary>
		// Token: 0x040015A9 RID: 5545
		Unbuffered
	}
}
