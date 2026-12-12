using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents the method that will handle the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.SelectedWebPartChanging" /> event, <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartClosing" /> event, or <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.WebPartDeleting" /> event of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> class. </summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartCancelEventArgs" /> that contains the event data. </param>
	// Token: 0x0200057D RID: 1405
	// (Invoke) Token: 0x06004743 RID: 18243
	public delegate void WebPartCancelEventHandler(object sender, WebPartCancelEventArgs e);
}
