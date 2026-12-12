using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DetailsView.PageIndexChanging" /> event.</summary>
	// Token: 0x020003E3 RID: 995
	public class DetailsViewPageEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewPageEventArgs" /> class.</summary>
		/// <param name="newPageIndex">The index of the new page to display.</param>
		// Token: 0x0600304C RID: 12364 RVA: 0x0009E26F File Offset: 0x0009C46F
		public DetailsViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		/// <summary>Gets or sets the index of the new page to display in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The index of the new page to display in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x0009E27E File Offset: 0x0009C47E
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x0009E286 File Offset: 0x0009C486
		public int NewPageIndex
		{
			get
			{
				return this._newPageIndex;
			}
			set
			{
				this._newPageIndex = value;
			}
		}

		// Token: 0x04002080 RID: 8320
		private int _newPageIndex;
	}
}
