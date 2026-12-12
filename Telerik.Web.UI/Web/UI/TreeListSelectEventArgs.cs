using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A base class representing the event args passed when <see cref="T:Telerik.Web.UI.RadTreeList" /> 
	/// fires the ItemCommand event with a Select command.
	/// </summary>
	// Token: 0x0200121B RID: 4635
	public class TreeListSelectEventArgs : TreeListCommandEventArgs
	{
		// Token: 0x0600BF4E RID: 48974 RVA: 0x002A5A14 File Offset: 0x002A3C14
		public TreeListSelectEventArgs(TreeListItem item, object commandSource, object argument)
			: base(item, commandSource, "Select", argument)
		{
		}

		/// <summary>
		/// Forces the execution of the Select command.
		/// </summary>
		/// <param name="source">The RadTreeList object.</param>
		// Token: 0x0600BF4F RID: 48975 RVA: 0x002A5A24 File Offset: 0x002A3C24
		public override void ExecuteCommand(object source)
		{
			RadTreeList ownerTreeList = this.Item.OwnerTreeList;
			if (this.Canceled)
			{
				return;
			}
			TreeListDataItem treeListDataItem = this.Item as TreeListDataItem;
			if (treeListDataItem != null)
			{
				treeListDataItem.Selected = true;
			}
			ownerTreeList.CallOnSelectedIndexChanged(EventArgs.Empty);
		}
	}
}
