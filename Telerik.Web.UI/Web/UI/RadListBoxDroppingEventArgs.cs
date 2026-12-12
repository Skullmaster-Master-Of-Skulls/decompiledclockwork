using System;
using System.Collections.Generic;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadListBox.Dropping" /> event of the <see cref="T:Telerik.Web.UI.RadListBox" /> control.
	/// </summary>
	// Token: 0x02001929 RID: 6441
	public class RadListBoxDroppingEventArgs : RadListBoxDropEventArgs
	{
		// Token: 0x0600F97A RID: 63866 RVA: 0x00385062 File Offset: 0x00383262
		public RadListBoxDroppingEventArgs(string htmlElementId, IList<RadListBoxItem> sourceDragItems)
			: base(htmlElementId, sourceDragItems)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether the <see cref="E:Telerik.Web.UI.RadListBox.Dropping" /> event is canceled.
		/// </summary>
		/// <value><c>true</c> if cancel; otherwise, <c>false</c>.</value>
		/// <remarks>
		/// If the <see cref="E:Telerik.Web.UI.RadListBox.Deleting" /> event is canceled the Dropped event will not fire.
		/// </remarks>
		// Token: 0x17004B5B RID: 19291
		// (get) Token: 0x0600F97B RID: 63867 RVA: 0x0038506C File Offset: 0x0038326C
		// (set) Token: 0x0600F97C RID: 63868 RVA: 0x00385074 File Offset: 0x00383274
		public bool Cancel { get; set; }
	}
}
