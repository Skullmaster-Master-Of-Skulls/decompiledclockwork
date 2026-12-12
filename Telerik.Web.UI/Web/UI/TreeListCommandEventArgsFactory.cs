using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>For internal usage only.</summary>
	/// <exclude />
	// Token: 0x0200120C RID: 4620
	public static class TreeListCommandEventArgsFactory
	{
		/// <summary>For internal usage only.</summary>
		/// <exclude />
		// Token: 0x0600BF10 RID: 48912 RVA: 0x002A533C File Offset: 0x002A353C
		[SuppressMessage("Microsoft.Globalization", "CA1304:SpecifyCultureInfo", MessageId = "System.String.Compare(System.String,System.String,System.Boolean)")]
		[SuppressMessage("Microsoft.Globalization", "CA1307:SpecifyStringComparison", MessageId = "System.String.Compare(System.String,System.String,System.Boolean)")]
		public static TreeListCommandEventArgs CreateCommandEventArgs(TreeListItem item, object commandSource, CommandEventArgs originalArgs)
		{
			string commandName = originalArgs.CommandName;
			RadTreeList ownerTreeList = item.OwnerTreeList;
			if (string.Compare(commandName, "Page", true) == 0)
			{
				return new TreeListPageChangedEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "ExpandCollapse", true) == 0)
			{
				return new TreeListExpandCollapseEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "Select", true) == 0)
			{
				return new TreeListSelectEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "Deselect", true) == 0)
			{
				return new TreeListDeselectEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "SelectAll", true) == 0)
			{
				return new TreeListSelectAllEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "DeselectAll", true) == 0)
			{
				return new TreeListDeselectAllEventArgs(item, commandSource, originalArgs.CommandArgument);
			}
			if (string.Compare(commandName, "Sort", true) == 0)
			{
				RadTreeList radTreeList = ((item != null) ? ownerTreeList : null);
				return new TreeListSortEventArgs(radTreeList, item, commandSource, originalArgs.CommandArgument);
			}
			TreeListCommandEventArgs e = new TreeListCommandEventArgs(item, commandSource, originalArgs);
			e.Canceled = !item.OwnerTreeList.ValidationSettings.ValidateCommandName(e.CommandName);
			return e;
		}

		// Token: 0x0600BF11 RID: 48913 RVA: 0x002A5450 File Offset: 0x002A3650
		[SuppressMessage("Microsoft.Globalization", "CA1307:SpecifyStringComparison", MessageId = "System.String.Compare(System.String,System.String,System.Boolean)")]
		[SuppressMessage("Microsoft.Globalization", "CA1304:SpecifyCultureInfo", MessageId = "System.String.Compare(System.String,System.String,System.Boolean)")]
		internal static bool HandleCommand(RadTreeList ownerTreeList, object commandSource, CommandEventArgs originalArgs)
		{
			string commandName = originalArgs.CommandName;
			bool flag = false;
			if (string.Compare(commandName, "RebindTreeList", true) == 0)
			{
				ownerTreeList.Rebind();
				flag = true;
			}
			else if (string.Compare(commandName, "Sort", true) == 0)
			{
				TreeListSortEventArgs.HandleSorting(ownerTreeList, commandSource, (string)originalArgs.CommandArgument);
				flag = true;
			}
			return flag;
		}
	}
}
