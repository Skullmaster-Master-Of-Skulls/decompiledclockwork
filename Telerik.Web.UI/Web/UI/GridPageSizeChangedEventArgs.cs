using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when page size have changed and <see cref="T:Telerik.Web.UI.RadGrid" />
	/// fires PageSizeChanged event.
	/// </summary>
	// Token: 0x02001156 RID: 4438
	public class GridPageSizeChangedEventArgs : GridCommandEventArgs
	{
		// Token: 0x0600B4AB RID: 46251 RVA: 0x0027CB04 File Offset: 0x0027AD04
		public GridPageSizeChangedEventArgs(GridItem item, object commandSource, object argument, int newPageSize)
			: base(item, commandSource, "ChangePageSize", argument)
		{
			base.SetCommandSource(commandSource);
			this.newPageSize = newPageSize;
		}

		/// <summary>
		/// Gets the new selected page size that will be applied.
		/// </summary>
		/// <value>The new selected page size.</value>
		// Token: 0x17003A53 RID: 14931
		// (get) Token: 0x0600B4AC RID: 46252 RVA: 0x0027CB23 File Offset: 0x0027AD23
		public int NewPageSize
		{
			get
			{
				return this.newPageSize;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600B4AD RID: 46253 RVA: 0x0027CB2B File Offset: 0x0027AD2B
		public override void ExecuteCommand(object source)
		{
			(source as GridTableView).OwnerGrid.CallOnPageSizeChanged(this);
		}

		// Token: 0x04002F9C RID: 12188
		private int newPageSize;
	}
}
