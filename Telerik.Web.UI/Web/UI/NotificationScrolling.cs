using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls the scrolling of the notification's content element. 
	/// </summary>
	// Token: 0x02000EC7 RID: 3783
	public enum NotificationScrolling
	{
		/// <summary>
		/// Sets overflow to auto
		/// </summary>
		// Token: 0x04002833 RID: 10291
		Auto,
		/// <summary>
		/// Sets overflow to hidden
		/// </summary>
		// Token: 0x04002834 RID: 10292
		None,
		/// <summary>
		/// Sets overflow-x to scroll, overflow-y to hidden
		/// </summary>
		// Token: 0x04002835 RID: 10293
		X,
		/// <summary>
		/// Sets overflow-x to hidden, overflow-y to scroll
		/// </summary>
		// Token: 0x04002836 RID: 10294
		Y,
		/// <summary>
		/// Sets overflow to scroll
		/// </summary>
		// Token: 0x04002837 RID: 10295
		Both,
		/// <summary>
		/// Does nothing, leaves the default browser behavior.
		/// </summary>
		// Token: 0x04002838 RID: 10296
		Default
	}
}
