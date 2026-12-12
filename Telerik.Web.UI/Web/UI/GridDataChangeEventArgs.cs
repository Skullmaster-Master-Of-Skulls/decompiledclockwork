using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A base class holding properties for all event arguments related with changing the <see cref="T:Telerik.Web.UI.RadGrid" />
	/// data. Examples: <see cref="T:Telerik.Web.UI.GridUpdatedEventHandler" />, <see cref="T:Telerik.Web.UI.GridInsertedEventHandler" />,
	/// <see cref="T:Telerik.Web.UI.GridDeletedEventHandler" />.
	/// </summary>
	// Token: 0x020010C4 RID: 4292
	public class GridDataChangeEventArgs : EventArgs
	{
		// Token: 0x0600AF4C RID: 44876 RVA: 0x0025F688 File Offset: 0x0025D888
		public GridDataChangeEventArgs(int affectedRows, Exception e, GridEditableItem item)
		{
			this._affectedRows = affectedRows;
			this._exceptionHandled = false;
			this._exception = e;
			this._item = item;
		}

		/// <summary>
		/// Gets the rows affected from the operation that changed the <see cref="T:Telerik.Web.UI.RadGrid" /> data.
		/// </summary>
		/// <value>The rows affected from the operation that changed the <see cref="T:Telerik.Web.UI.RadGrid" /> data.</value>
		// Token: 0x17003898 RID: 14488
		// (get) Token: 0x0600AF4D RID: 44877 RVA: 0x0025F6AC File Offset: 0x0025D8AC
		public int AffectedRows
		{
			get
			{
				return this._affectedRows;
			}
		}

		/// <summary>
		/// Gets the exception related with the operation. The property value will be
		/// 'null' if no exception occured during the operation.
		/// </summary>
		/// <value>The exception.</value>
		// Token: 0x17003899 RID: 14489
		// (get) Token: 0x0600AF4E RID: 44878 RVA: 0x0025F6B4 File Offset: 0x0025D8B4
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.GridEditableItem" /> caused the event.
		/// </summary>
		/// <value>The <see cref="T:Telerik.Web.UI.GridEditableItem" /> caused the event.</value>
		// Token: 0x1700389A RID: 14490
		// (get) Token: 0x0600AF4F RID: 44879 RVA: 0x0025F6BC File Offset: 0x0025D8BC
		public GridEditableItem Item
		{
			get
			{
				return this._item;
			}
		}

		/// <summary>
		/// Gets or sets a value which if set to 'true' and exception was thrown
		/// will cause the <see cref="T:Telerik.Web.UI.RadGrid" /> to skip throwing the exception
		/// and will let the user handle it.
		/// </summary>
		/// <value>A value which if set to 'true' and exception was thrown
		/// will cause the <see cref="T:Telerik.Web.UI.RadGrid" /> to skip throwing the exception
		/// and will let the user handle it.</value>
		// Token: 0x1700389B RID: 14491
		// (get) Token: 0x0600AF50 RID: 44880 RVA: 0x0025F6C4 File Offset: 0x0025D8C4
		// (set) Token: 0x0600AF51 RID: 44881 RVA: 0x0025F6CC File Offset: 0x0025D8CC
		public bool ExceptionHandled
		{
			get
			{
				return this._exceptionHandled;
			}
			set
			{
				this._exceptionHandled = value;
			}
		}

		// Token: 0x04002E2C RID: 11820
		private int _affectedRows;

		// Token: 0x04002E2D RID: 11821
		private Exception _exception;

		// Token: 0x04002E2E RID: 11822
		private bool _exceptionHandled;

		// Token: 0x04002E2F RID: 11823
		private GridEditableItem _item;
	}
}
