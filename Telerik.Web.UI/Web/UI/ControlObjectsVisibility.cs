using System;

namespace Telerik.Web.UI
{
	/// <summary>Specifies which control objects will be visible on a RadUpload control.</summary>
	// Token: 0x0200134A RID: 4938
	[Flags]
	public enum ControlObjectsVisibility
	{
		/// <summary>Only the file inputs will be visible.</summary>
		// Token: 0x0400370D RID: 14093
		None = 0,
		/// <summary>Display checkboxes for selecting a file input.</summary>
		// Token: 0x0400370E RID: 14094
		CheckBoxes = 1,
		/// <summary>Display buttons for removing a file input.</summary>
		// Token: 0x0400370F RID: 14095
		RemoveButtons = 2,
		/// <summary>Display buttons for clearing a file input.</summary>
		// Token: 0x04003710 RID: 14096
		ClearButtons = 4,
		/// <summary>Display button for adding a file input.</summary>
		// Token: 0x04003711 RID: 14097
		AddButton = 8,
		/// <summary>Display button for removing the file inputs with checked checkboxes.</summary>
		// Token: 0x04003712 RID: 14098
		DeleteSelectedButton = 16,
		/// <summary>CheckBoxes | RemoveButtons | AddButton | DeleteSelectedButton</summary>
		// Token: 0x04003713 RID: 14099
		Default = 27,
		/// <summary>
		/// CheckBoxes | RemoveButtons | ClearButtons | AddButton |
		/// DeleteSelectedButton
		/// </summary>
		// Token: 0x04003714 RID: 14100
		All = 31
	}
}
