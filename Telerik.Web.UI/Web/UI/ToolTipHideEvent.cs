using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the event/sequence of events that causes the tooltip to hide. By default this happens when the mouse leaves the target element.
	/// In all cases if another RadToolTip is to be shown the previous one will be hidden.
	/// </summary>
	// Token: 0x0200133D RID: 4925
	public enum ToolTipHideEvent
	{
		/// <summary>
		/// The tooltip is hidden when the mouse leaves the target element.
		/// </summary>
		/// <value>The numeric value is 1</value>
		// Token: 0x040036DE RID: 14046
		Default = 1,
		/// <summary>
		/// The tooltip is hidden when the mouse leaves the tooltip itself.
		/// </summary>
		/// <value>The numeric value is 2</value>
		// Token: 0x040036DF RID: 14047
		LeaveToolTip,
		/// <summary>
		/// The tooltip is hidden when the tooltip's close button is clicked.
		/// </summary>
		/// <value>The numeric value is 4</value>
		// Token: 0x040036E0 RID: 14048
		ManualClose = 4,
		/// <summary>
		/// The tooltip is hidden when the mouse moves over the tooltip, back to the target element and leaves both.
		/// </summary>
		/// <value>The numeric value is 8</value>
		// Token: 0x040036E1 RID: 14049
		LeaveTargetAndToolTip = 8,
		/// <summary>
		/// The tooltip is hidden when explicitly called via JavaScript.
		/// </summary>
		/// <value>The numeric value is 16</value>
		// Token: 0x040036E2 RID: 14050
		FromCode = 16
	}
}
