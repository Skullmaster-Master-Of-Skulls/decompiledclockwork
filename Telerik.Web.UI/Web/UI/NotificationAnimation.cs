using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Chooses the animation through which the notification becomes visible. None by default.
	/// </summary>
	// Token: 0x02000EC6 RID: 3782
	public enum NotificationAnimation
	{
		/// <summary>
		/// No animation is used.
		/// </summary>
		// Token: 0x0400282D RID: 10285
		None,
		/// <summary>
		/// Shows the notification with a size increase from 0 to the size set in its properties.
		/// </summary>
		// Token: 0x0400282E RID: 10286
		Resize,
		/// <summary>
		/// Shows the notification with a change of the opacity from transparent to opaque.
		/// </summary>
		// Token: 0x0400282F RID: 10287
		Fade,
		/// <summary>
		/// Slides the notification down from its titlebar.
		/// </summary>
		// Token: 0x04002830 RID: 10288
		Slide = 4,
		/// <summary>
		/// Shows the notification with a change of position from outside of the viewport to the position specified by its properties.
		/// </summary>
		// Token: 0x04002831 RID: 10289
		FlyIn = 8
	}
}
