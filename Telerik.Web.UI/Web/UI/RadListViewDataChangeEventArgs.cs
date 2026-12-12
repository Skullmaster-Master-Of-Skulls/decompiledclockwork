using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when <see cref="T:Telerik.Web.UI.RadListView" />
	/// fires DataChange event.
	/// </summary>
	// Token: 0x02001945 RID: 6469
	public class RadListViewDataChangeEventArgs : EventArgs
	{
		// Token: 0x0600FA73 RID: 64115 RVA: 0x003867E9 File Offset: 0x003849E9
		public RadListViewDataChangeEventArgs(int affectedRows, Exception e, RadListViewDataItem item)
		{
			this.AffectedRows = affectedRows;
			this.ExceptionHandled = false;
			this.Exception = e;
			this.Item = item;
		}

		/// <summary>
		/// Gets or sets the rows affected by the change.
		/// </summary>
		/// <value>The affected rows.</value>
		// Token: 0x17004BAB RID: 19371
		// (get) Token: 0x0600FA74 RID: 64116 RVA: 0x0038680D File Offset: 0x00384A0D
		// (set) Token: 0x0600FA75 RID: 64117 RVA: 0x00386815 File Offset: 0x00384A15
		public int AffectedRows { get; private set; }

		/// <summary>
		/// Gets or sets the exception which could be thrown during the changing of the data.
		/// Otherwise the value is null.
		/// </summary>
		/// <value>The exception which could be thrown during the changing of the data.
		/// Otherwise the value is null.</value>
		// Token: 0x17004BAC RID: 19372
		// (get) Token: 0x0600FA76 RID: 64118 RVA: 0x0038681E File Offset: 0x00384A1E
		// (set) Token: 0x0600FA77 RID: 64119 RVA: 0x00386826 File Offset: 0x00384A26
		public Exception Exception { get; private set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.RadListViewDataItem" />
		/// item which initiated the change.
		/// </summary>
		/// <value>The <see cref="T:Telerik.Web.UI.RadListViewDataItem" />
		/// item which initiated the change.</value>
		// Token: 0x17004BAD RID: 19373
		// (get) Token: 0x0600FA78 RID: 64120 RVA: 0x0038682F File Offset: 0x00384A2F
		// (set) Token: 0x0600FA79 RID: 64121 RVA: 0x00386837 File Offset: 0x00384A37
		public RadListViewDataItem Item { get; private set; }

		/// <summary>
		/// Gets or sets if the thrown expcetion is handled.
		/// </summary>
		/// <value>The value representing if the thrown exception is handeled.</value>
		// Token: 0x17004BAE RID: 19374
		// (get) Token: 0x0600FA7A RID: 64122 RVA: 0x00386840 File Offset: 0x00384A40
		// (set) Token: 0x0600FA7B RID: 64123 RVA: 0x00386848 File Offset: 0x00384A48
		public bool ExceptionHandled { get; set; }
	}
}
