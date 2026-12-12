using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the possible values for the SelectionMode property of the RadRating control.
	/// </summary>
	// Token: 0x020019D2 RID: 6610
	public enum RatingSelectionMode
	{
		/// <summary>
		/// Only one item (star) is marked as selected - the currently selected item (star).
		/// </summary>
		// Token: 0x04004865 RID: 18533
		Single,
		/// <summary>
		/// Default behavior - all items (stars) from the first item (star) to the currently selected one are marked as selected.
		/// </summary>
		// Token: 0x04004866 RID: 18534
		Continuous
	}
}
