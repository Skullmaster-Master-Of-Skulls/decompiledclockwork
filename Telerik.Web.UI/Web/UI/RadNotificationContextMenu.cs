using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	A context menu control used with the <see cref="T:Telerik.Web.UI.RadNotification" /> control.
	/// 	The menu could have title icon as target if ShowTitleMenu is set to true. A custom target could also be set.
	/// </summary>
	// Token: 0x02000EC0 RID: 3776
	[ToolboxItem(false)]
	[XmlRoot("Menu")]
	public class RadNotificationContextMenu : RadContextMenu
	{
		/// <summary>
		/// Checks whether the provided target ID is already added to the menu
		/// </summary>
		/// <param name="targetID">the target ID to be checked</param>
		/// <returns>true if the target is already added</returns>
		// Token: 0x06009034 RID: 36916 RVA: 0x002074AC File Offset: 0x002056AC
		public bool titleTargetIsAdded(string targetID)
		{
			foreach (object obj in this.Targets)
			{
				ContextMenuTarget contextMenuTarget = (ContextMenuTarget)obj;
				if (contextMenuTarget is ContextMenuElementTarget && ((ContextMenuElementTarget)contextMenuTarget).ElementID == targetID)
				{
					return true;
				}
			}
			return false;
		}
	}
}
