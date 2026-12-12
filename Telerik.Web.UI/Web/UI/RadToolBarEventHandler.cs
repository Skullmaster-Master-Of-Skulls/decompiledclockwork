using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the method that handles the events of a <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
	/// </summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:Telerik.Web.UI.RadToolBarEventArgs">RadToolBarEventArgs</see> that contains the event data.</param>
	/// <remarks>
	/// When you create a <strong>RadToolBarEventHandler</strong> delegate, you identify the method that will
	/// handle the event. To associate the event with your event handler, add an instance of the delegate to the
	/// event. The event handler is called whenever the event occurs, unless you remove the delegate.
	/// </remarks>
	// Token: 0x02001AE3 RID: 6883
	// (Invoke) Token: 0x06010AD7 RID: 68311
	public delegate void RadToolBarEventHandler(object sender, RadToolBarEventArgs e);
}
