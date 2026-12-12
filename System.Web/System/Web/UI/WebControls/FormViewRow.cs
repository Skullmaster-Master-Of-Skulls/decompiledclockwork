using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a row within a <see cref="T:System.Web.UI.WebControls.FormView" /> control.</summary>
	// Token: 0x0200040E RID: 1038
	public class FormViewRow : TableRow
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.FormViewRow" /> class.</summary>
		/// <param name="itemIndex">The index of the data item in the data source.</param>
		/// <param name="rowType">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> enumeration values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> enumeration values.</param>
		// Token: 0x0600322E RID: 12846 RVA: 0x000A359E File Offset: 0x000A179E
		public FormViewRow(int itemIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._itemIndex = itemIndex;
			this._rowType = rowType;
			this._rowState = rowState;
			this.RenderTemplateContainer = true;
		}

		/// <summary>Gets the index of the data item displayed from the data source.</summary>
		/// <returns>The index of the data item displayed from the data source.</returns>
		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x000A35C2 File Offset: 0x000A17C2
		public virtual int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		/// <summary>Gets the state of the <see cref="T:System.Web.UI.WebControls.FormViewRow" /> object.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> enumeration values.</returns>
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x000A35CA File Offset: 0x000A17CA
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
		}

		/// <summary>Gets the row type of the <see cref="T:System.Web.UI.WebControls.FormViewRow" /> object.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> values.</returns>
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x000A35D2 File Offset: 0x000A17D2
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x000A35DA File Offset: 0x000A17DA
		// (set) Token: 0x06003233 RID: 12851 RVA: 0x000A35E2 File Offset: 0x000A17E2
		internal bool RenderTemplateContainer { get; set; }

		/// <summary>Renders the control to the specified HTML writer.</summary>
		/// <param name="writer">The HTML text writer object that receives the control content.</param>
		// Token: 0x06003234 RID: 12852 RVA: 0x000A35EC File Offset: 0x000A17EC
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RenderTemplateContainer)
			{
				base.Render(writer);
				return;
			}
			foreach (object obj in this.Cells)
			{
				TableCell tableCell = (TableCell)obj;
				tableCell.RenderContents(writer);
			}
		}

		/// <summary>Determines whether to pass an event up the page's ASP.NET server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">The event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003235 RID: 12853 RVA: 0x000A3658 File Offset: 0x000A1858
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				FormViewCommandEventArgs e2 = new FormViewCommandEventArgs(source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		// Token: 0x04002103 RID: 8451
		private int _itemIndex;

		// Token: 0x04002104 RID: 8452
		private DataControlRowType _rowType;

		// Token: 0x04002105 RID: 8453
		private DataControlRowState _rowState;
	}
}
