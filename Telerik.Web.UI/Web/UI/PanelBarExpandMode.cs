using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the different ways RadPanelbar behaves when an item is
	/// expanded.
	/// </summary>
	// Token: 0x02001B45 RID: 6981
	public enum PanelBarExpandMode
	{
		/// <summary>More than one item can be expanded at a time.</summary>
		// Token: 0x04004B8D RID: 19341
		MultipleExpandedItems,
		/// <summary>
		/// Only one item can be expanded at a time. Expanding another item collapses the
		/// previously expanded one.
		/// </summary>
		// Token: 0x04004B8E RID: 19342
		SingleExpandedItem,
		/// <summary>
		/// Only one item can be expanded at a time. The expanded area occupies the entire height of the RadPanelbar.
		/// </summary>
		// Token: 0x04004B8F RID: 19343
		FullExpandedItem
	}
}
