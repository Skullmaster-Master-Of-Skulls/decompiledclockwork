using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.FormView.PageIndexChanging" /> event.</summary>
	// Token: 0x0200040B RID: 1035
	public class FormViewPageEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewPageEventArgs" /> class.</summary>
		/// <param name="newPageIndex">The index of the new page to display.</param>
		// Token: 0x06003226 RID: 12838 RVA: 0x000A3573 File Offset: 0x000A1773
		public FormViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		/// <summary>Gets or sets the index of the new page to display in the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</summary>
		/// <returns>The index of the new page to display in the <see cref="T:System.Web.UI.WebControls.FormView" /> control.</returns>
		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x000A3582 File Offset: 0x000A1782
		// (set) Token: 0x06003228 RID: 12840 RVA: 0x000A358A File Offset: 0x000A178A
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

		// Token: 0x04002102 RID: 8450
		private int _newPageIndex;
	}
}
