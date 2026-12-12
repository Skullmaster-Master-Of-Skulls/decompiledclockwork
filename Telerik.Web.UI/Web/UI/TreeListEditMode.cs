using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An enumeration representing the three edit modes in RadTreeList: InPlace, EditForms and PopUp.
	/// </summary>
	// Token: 0x02001266 RID: 4710
	public enum TreeListEditMode
	{
		/// <summary>
		/// RadTreeList will display the column editors inline.
		/// </summary>
		// Token: 0x040033EA RID: 13290
		InPlace,
		/// <summary>
		/// RadTreeList will display the grid column editors in auto-generated 
		/// edit form below the edited item.
		/// </summary>
		// Token: 0x040033EB RID: 13291
		EditForms,
		/// <summary>
		/// RadTreeList will display a floating, movable popup window for editing.
		/// </summary>
		// Token: 0x040033EC RID: 13292
		PopUp
	}
}
