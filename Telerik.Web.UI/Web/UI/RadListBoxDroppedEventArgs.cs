using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadListBox.Dropped" /> event of the <see cref="T:Telerik.Web.UI.RadListBox" /> control.
	/// </summary>
	// Token: 0x02001927 RID: 6439
	public class RadListBoxDroppedEventArgs : RadListBoxDropEventArgs
	{
		// Token: 0x0600F975 RID: 63861 RVA: 0x0038504E File Offset: 0x0038324E
		public RadListBoxDroppedEventArgs(RadListBoxDropEventArgs droppingEventArgs)
			: base(droppingEventArgs.HtmlElementID, droppingEventArgs.SourceDragItems)
		{
		}
	}
}
