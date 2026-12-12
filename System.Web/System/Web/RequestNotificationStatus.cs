using System;

namespace System.Web
{
	/// <summary>
	///
	///     Specifies the state of a notification in the request pipeline.</summary>
	// Token: 0x020000EE RID: 238
	public enum RequestNotificationStatus
	{
		/// <summary>This member supports the ASP.NET infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400058A RID: 1418
		Continue,
		/// <summary>This member supports the ASP.NET infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400058B RID: 1419
		Pending,
		/// <summary>This member supports the ASP.NET infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400058C RID: 1420
		FinishRequest
	}
}
