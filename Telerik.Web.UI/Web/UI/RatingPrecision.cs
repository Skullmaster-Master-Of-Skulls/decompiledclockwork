using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the possible values for the Precision property of the RadRating control.
	/// </summary>
	// Token: 0x020019D1 RID: 6609
	public enum RatingPrecision
	{
		/// <summary>
		/// The user can select only the entire item (star).
		/// </summary>
		// Token: 0x04004861 RID: 18529
		Item,
		/// <summary>
		/// The user can select half an item (star) or the entire item (star).
		/// </summary>
		// Token: 0x04004862 RID: 18530
		Half,
		/// <summary>
		/// The user can select any portion of an item (star).
		/// </summary>
		// Token: 0x04004863 RID: 18531
		Exact
	}
}
