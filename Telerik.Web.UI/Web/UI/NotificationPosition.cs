using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the position of the notification according to the browser viewport. BottomRight by default
	/// </summary>
	// Token: 0x02000EC5 RID: 3781
	public enum NotificationPosition
	{
		/// <summary>
		/// The notification is in the top left corner of the viewport
		/// </summary>
		// Token: 0x04002823 RID: 10275
		TopLeft = 11,
		/// <summary>
		/// The notification is in the middle of the browser attached to the top
		/// </summary>
		// Token: 0x04002824 RID: 10276
		TopCenter,
		/// <summary>
		/// The notification is in the top right corner of the viewport
		/// </summary>
		// Token: 0x04002825 RID: 10277
		TopRight,
		/// <summary>
		/// The notification is in the middle of the left side of the viewport attached to the left border
		/// </summary>
		// Token: 0x04002826 RID: 10278
		MiddleLeft = 21,
		/// <summary>
		/// The notification is in the center of the viewport
		/// </summary>
		// Token: 0x04002827 RID: 10279
		Center,
		/// <summary>
		/// The notification is in the middle of the right side of the viewport attached to the right border
		/// </summary>
		// Token: 0x04002828 RID: 10280
		MiddleRight,
		/// <summary>
		/// The notification is in the bottom left corner of the viewport
		/// </summary>
		// Token: 0x04002829 RID: 10281
		BottomLeft = 31,
		/// <summary>
		/// The notification is in the middle of the browser attached to the bottom
		/// </summary>
		// Token: 0x0400282A RID: 10282
		BottomCenter,
		/// <summary>
		/// The notification is in the bottom right corner of the viewport
		/// </summary>
		// Token: 0x0400282B RID: 10283
		BottomRight
	}
}
