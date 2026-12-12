using System;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Specifies how marker and text block are situated related to each other.
	/// </summary>
	// Token: 0x02001796 RID: 6038
	public enum LabelItemsCompositionTypes
	{
		/// <summary>
		/// Marker at left, TextBlock - at right
		/// </summary>
		// Token: 0x0400440D RID: 17421
		ColumnImageText,
		/// <summary>
		/// Marker at right, TextBlock - at left
		/// </summary>
		// Token: 0x0400440E RID: 17422
		ColumnTextImage,
		/// <summary>
		/// Marker at top, TextBlock - at bottom
		/// </summary>
		// Token: 0x0400440F RID: 17423
		RowImageText,
		/// <summary>
		/// Marker at bottom, TextBlock - at top
		/// </summary>
		// Token: 0x04004410 RID: 17424
		RowTextImage,
		/// <summary>
		/// Marker and TextBlock use Position-AlignedPosition. Default value.
		/// </summary>
		// Token: 0x04004411 RID: 17425
		None
	}
}
