using System;

namespace Spire.Pdf.General
{
	/// <summary>
	/// Enumeration that represents fit mode.
	/// </summary>
	// Token: 0x02000E7F RID: 3711
	public enum PdfDestinationMode
	{
		/// <summary>
		/// Display the page designated by page, with the coordinates (left, top) positioned
		/// at the top-left corner of the window and the contents of the page magnified
		/// by the factor zoom. A NULL value for any of the parameters left, top, or
		/// zoom specifies that the current value of that parameter is to be retained unchanged.
		/// A zoom value of 0 has the same meaning as a NULL value.
		/// </summary>
		// Token: 0x04005A99 RID: 23193
		Location,
		/// <summary>
		/// Display the page designated by page, with its contents magnified just enough
		/// to fit the entire page within the window both horizontally and vertically. If
		/// the required horizontal and vertical magnification factors are different, use
		/// the smaller of the two, centering the page within the window in the other
		/// dimension.
		/// </summary>
		// Token: 0x04005A9A RID: 23194
		FitToPage
	}
}
