using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a row within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
	// Token: 0x020003E6 RID: 998
	public class DetailsViewRow : TableRow
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> class.</summary>
		/// <param name="rowIndex">The index of the row in the <see cref="P:System.Web.UI.WebControls.DetailsView.Rows" /> collection of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		/// <param name="rowType">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> enumeration values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> enumeration values.</param>
		// Token: 0x06003054 RID: 12372 RVA: 0x0009E29A File Offset: 0x0009C49A
		public DetailsViewRow(int rowIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._rowIndex = rowIndex;
			this._rowType = rowType;
			this._rowState = rowState;
		}

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object in the <see cref="P:System.Web.UI.WebControls.DetailsView.Rows" /> collection of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> in the <see cref="P:System.Web.UI.WebControls.DetailsView.Rows" /> collection of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x0009E2B7 File Offset: 0x0009C4B7
		public virtual int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		/// <summary>Gets the state of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> enumeration values.</returns>
		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x0009E2BF File Offset: 0x0009C4BF
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
		}

		/// <summary>Gets the row type of the <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> values.</returns>
		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x0009E2C7 File Offset: 0x0009C4C7
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
		}

		/// <summary>Determines whether to pass an event up the page's ASP.NET server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003058 RID: 12376 RVA: 0x0009E2D0 File Offset: 0x0009C4D0
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DetailsViewCommandEventArgs e2 = new DetailsViewCommandEventArgs(source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		// Token: 0x04002081 RID: 8321
		private int _rowIndex;

		// Token: 0x04002082 RID: 8322
		private DataControlRowType _rowType;

		// Token: 0x04002083 RID: 8323
		private DataControlRowState _rowState;
	}
}
