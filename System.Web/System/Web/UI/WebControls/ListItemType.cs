using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the type of an item in a list control.</summary>
	// Token: 0x02000457 RID: 1111
	public enum ListItemType
	{
		/// <summary>A header for the list control. It is not data-bound.</summary>
		// Token: 0x040021D1 RID: 8657
		Header,
		/// <summary>A footer for the list control. It is not data-bound.</summary>
		// Token: 0x040021D2 RID: 8658
		Footer,
		/// <summary>An item in the list control. It is data-bound.</summary>
		// Token: 0x040021D3 RID: 8659
		Item,
		/// <summary>An item in alternating (zero-based even-indexed) cells. It is data-bound.</summary>
		// Token: 0x040021D4 RID: 8660
		AlternatingItem,
		/// <summary>A selected item in the list control. It is data-bound.</summary>
		// Token: 0x040021D5 RID: 8661
		SelectedItem,
		/// <summary>An item in a list control currently in edit mode. It is data-bound.</summary>
		// Token: 0x040021D6 RID: 8662
		EditItem,
		/// <summary>A separator between items in a list control. It is not data-bound.</summary>
		// Token: 0x040021D7 RID: 8663
		Separator,
		/// <summary>A pager that displays the controls to navigate to different pages associated with the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. It is not data-bound.</summary>
		// Token: 0x040021D8 RID: 8664
		Pager
	}
}
