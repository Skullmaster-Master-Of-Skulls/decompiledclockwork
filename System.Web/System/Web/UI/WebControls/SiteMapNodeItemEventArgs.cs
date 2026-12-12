using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.SiteMapPath.ItemCreated" /> and <see cref="E:System.Web.UI.WebControls.SiteMapPath.ItemDataBound" /> events.</summary>
	// Token: 0x020004CA RID: 1226
	public class SiteMapNodeItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SiteMapNodeItemEventArgs" /> class, setting the specified <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> object as the source of the event.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> that is the source of the event. </param>
		// Token: 0x06003CE9 RID: 15593 RVA: 0x000C4C59 File Offset: 0x000C2E59
		public SiteMapNodeItemEventArgs(SiteMapNodeItem item)
		{
			this._item = item;
		}

		/// <summary>Gets the node item that is the source of the event.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.SiteMapNodeItem" /> that is the source of the event.</returns>
		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x000C4C68 File Offset: 0x000C2E68
		public SiteMapNodeItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x0400239B RID: 9115
		private SiteMapNodeItem _item;
	}
}
