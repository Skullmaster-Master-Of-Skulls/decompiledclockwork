using System;

namespace System.Web.Configuration
{
	/// <summary>Defines whether to use Coordinated Universal Time (UTC) or local time for the ticket expiration date for forms authentication.</summary>
	// Token: 0x0200075F RID: 1887
	public enum TicketCompatibilityMode
	{
		/// <summary>Specifies that the ticket expiration date is stored as local time. This is the default value.</summary>
		// Token: 0x04003014 RID: 12308
		Framework20,
		/// <summary>Specifies that the ticket expiration date is stored as UTC.</summary>
		// Token: 0x04003015 RID: 12309
		Framework40
	}
}
