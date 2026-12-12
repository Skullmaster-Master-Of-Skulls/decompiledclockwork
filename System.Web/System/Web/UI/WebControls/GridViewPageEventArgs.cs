using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.PageIndexChanging" /> event.</summary>
	// Token: 0x0200041F RID: 1055
	public class GridViewPageEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewPageEventArgs" /> class.</summary>
		/// <param name="newPageIndex">The index of the new page to display. </param>
		// Token: 0x06003387 RID: 13191 RVA: 0x000A8CAE File Offset: 0x000A6EAE
		public GridViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		/// <summary>Gets or sets the index of the new page to display in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The index of the new page to display in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.GridViewPageEventArgs.NewPageIndex" /> property is less than zero.</exception>
		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x000A8CBD File Offset: 0x000A6EBD
		// (set) Token: 0x06003389 RID: 13193 RVA: 0x000A8CC5 File Offset: 0x000A6EC5
		public int NewPageIndex
		{
			get
			{
				return this._newPageIndex;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._newPageIndex = value;
			}
		}

		// Token: 0x04002168 RID: 8552
		private int _newPageIndex;
	}
}
