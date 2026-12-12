using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents an individual row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
	// Token: 0x02000421 RID: 1057
	public class GridViewRow : TableRow, IDataItemContainer, INamingContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> class.</summary>
		/// <param name="rowIndex">The index of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object in the <see cref="P:System.Web.UI.WebControls.GridView.Rows" /> collection of a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</param>
		/// <param name="dataItemIndex">The index of the <see cref="P:System.Web.UI.WebControls.GridViewRow.DataItem" /> in the underlying <see cref="T:System.Data.DataSet" />.</param>
		/// <param name="rowType">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> enumeration values.</param>
		/// <param name="rowState">A bitwise combination of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> enumeration values.</param>
		// Token: 0x0600338E RID: 13198 RVA: 0x000A8CDD File Offset: 0x000A6EDD
		public GridViewRow(int rowIndex, int dataItemIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._rowIndex = rowIndex;
			this._dataItemIndex = dataItemIndex;
			this._rowType = rowType;
			this._rowState = rowState;
		}

		/// <summary>Gets the underlying data object to which the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object is bound.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the underlying data object to which the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object is bound. </returns>
		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x0600338F RID: 13199 RVA: 0x000A8D02 File Offset: 0x000A6F02
		// (set) Token: 0x06003390 RID: 13200 RVA: 0x000A8D0A File Offset: 0x000A6F0A
		public virtual object DataItem
		{
			get
			{
				return this._dataItem;
			}
			set
			{
				this._dataItem = value;
			}
		}

		/// <summary>Gets the index of the <see cref="P:System.Web.UI.WebControls.GridViewRow.DataItem" /> in the underlying <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>The index of the <see cref="P:System.Web.UI.WebControls.GridViewRow.DataItem" /> in the underlying data source.</returns>
		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06003391 RID: 13201 RVA: 0x000A8D13 File Offset: 0x000A6F13
		public virtual int DataItemIndex
		{
			get
			{
				return this._dataItemIndex;
			}
		}

		/// <summary>Gets the index of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object in the <see cref="P:System.Web.UI.WebControls.GridView.Rows" /> collection of a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The index of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object in the <see cref="P:System.Web.UI.WebControls.GridView.Rows" /> collection of a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06003392 RID: 13202 RVA: 0x000A8D1B File Offset: 0x000A6F1B
		public virtual int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		/// <summary>Gets the state of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</returns>
		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003393 RID: 13203 RVA: 0x000A8D23 File Offset: 0x000A6F23
		// (set) Token: 0x06003394 RID: 13204 RVA: 0x000A8D2B File Offset: 0x000A6F2B
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
			set
			{
				this._rowState = value;
			}
		}

		/// <summary>Gets the row type of the <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> values.</returns>
		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06003395 RID: 13205 RVA: 0x000A8D34 File Offset: 0x000A6F34
		// (set) Token: 0x06003396 RID: 13206 RVA: 0x000A8D3C File Offset: 0x000A6F3C
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
			set
			{
				this._rowType = value;
			}
		}

		/// <summary>Determines whether to pass an event up the page's ASP.NET server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003397 RID: 13207 RVA: 0x000A8D48 File Offset: 0x000A6F48
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				GridViewCommandEventArgs e2 = new GridViewCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, e2);
				return true;
			}
			return false;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItem" />.</summary>
		/// <returns>Returns <see cref="P:System.Web.UI.WebControls.GridViewRow.DataItem" />.</returns>
		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06003398 RID: 13208 RVA: 0x000A8D76 File Offset: 0x000A6F76
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DataItemIndex" />.</summary>
		/// <returns>Returns <see cref="P:System.Web.UI.WebControls.GridViewRow.DataItemIndex" />.</returns>
		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x000A8D7E File Offset: 0x000A6F7E
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataItemIndex;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DisplayIndex" />.</summary>
		/// <returns>Returns <see cref="P:System.Web.UI.WebControls.GridViewRow.RowIndex" />.</returns>
		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x0600339A RID: 13210 RVA: 0x000A8D86 File Offset: 0x000A6F86
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.RowIndex;
			}
		}

		// Token: 0x04002169 RID: 8553
		private int _rowIndex;

		// Token: 0x0400216A RID: 8554
		private int _dataItemIndex;

		// Token: 0x0400216B RID: 8555
		private DataControlRowType _rowType;

		// Token: 0x0400216C RID: 8556
		private DataControlRowState _rowState;

		// Token: 0x0400216D RID: 8557
		private object _dataItem;
	}
}
