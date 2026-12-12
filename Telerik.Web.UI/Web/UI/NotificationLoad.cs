using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Used to specify when content is loaded on demand in the notification. PageLoad by default.
	/// </summary>
	// Token: 0x02000EC4 RID: 3780
	public enum NotificationLoad
	{
		/// <summary>
		/// When the page is loaded. This is the default value.
		/// </summary>
		// Token: 0x0400281E RID: 10270
		PageLoad,
		/// <summary>
		/// When the notification is shown for the first time.
		/// </summary>
		// Token: 0x0400281F RID: 10271
		FirstShow,
		/// <summary>
		/// Every time the notification is shown.
		/// </summary>
		// Token: 0x04002820 RID: 10272
		EveryShow,
		/// <summary>
		/// On a time interval specified via the <see cref="P:Telerik.Web.UI.RadNotification.UpdateInterval" /> property.
		/// </summary>
		// Token: 0x04002821 RID: 10273
		TimeInterval
	}
}
