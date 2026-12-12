using System;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>For internal usage only.</summary>
	/// <exclude />
	/// <excludetoc />
	// Token: 0x02001944 RID: 6468
	public static class RadListViewCommandEventArgsFactory
	{
		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600FA71 RID: 64113 RVA: 0x00386698 File Offset: 0x00384898
		public static RadListViewCommandEventArgs CreateCommandEventArgs(RadListViewItem item, object commandSource, CommandEventArgs originalArgs)
		{
			string commandName = originalArgs.CommandName;
			if (string.Compare(commandName, "Page", true) == 0)
			{
				return new RadListViewPageChangedEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			RadListView ownerListView = item.OwnerListView;
			if (string.Compare(commandName, "Sort", true) == 0)
			{
				RadListView radListView = ((item != null) ? ownerListView : null);
				return new RadListViewSortEventArgs(radListView, item, commandSource, originalArgs.CommandArgument);
			}
			RadListViewDataItem radListViewDataItem = item as RadListViewDataItem;
			if (string.Compare(commandName, "Select", true) == 0)
			{
				return new RadListViewSelectCommandEventArgs(radListViewDataItem, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "Deselect", true) == 0)
			{
				return new RadListViewDeselectCommandEventArgs(radListViewDataItem, commandSource, originalArgs.CommandArgument);
			}
			RadListViewCommandEventArgs e = new RadListViewCommandEventArgs(item, commandSource, originalArgs);
			e.Canceled = !ownerListView.ValidationSettings.ValidateCommand(e.CommandName);
			return e;
		}

		// Token: 0x0600FA72 RID: 64114 RVA: 0x0038675C File Offset: 0x0038495C
		internal static bool HandleCommand(RadListView ownerListView, object commandSource, CommandEventArgs originalArgs)
		{
			string commandName = originalArgs.CommandName;
			bool flag = false;
			if (string.Compare(commandName, "Page", true) == 0)
			{
				RadListViewPageChangedEventArgs.HandlePaging(ownerListView, commandSource, (string)originalArgs.CommandArgument);
				flag = true;
			}
			else if (string.Compare(commandName, "Sort", true) == 0)
			{
				RadListViewSortEventArgs.HandleSorting(ownerListView, commandSource, (string)originalArgs.CommandArgument);
				flag = true;
			}
			else if (string.Compare(commandName, "InitInsert", true) == 0)
			{
				ownerListView.ShowInsertItem();
				flag = true;
			}
			else if (string.Compare(commandName, "RebindListView", true) == 0)
			{
				ownerListView.Rebind();
				flag = true;
			}
			return flag;
		}
	}
}
