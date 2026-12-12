using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Defines the direction of text.
	/// </summary>
	// Token: 0x020004CA RID: 1226
	public enum TextDirection
	{
		/// <summary>
		/// Specifies that text in the parent object shall flow from bottom to top vertically,
		/// then from left to right horizontally on the page.
		/// </summary>
		// Token: 0x04003191 RID: 12689
		LeftToRight,
		/// <summary>
		/// Specifies that text in the parent object shall flow from left to right horizontally,
		/// then top to bottom vertically on the page.
		/// </summary>
		// Token: 0x04003192 RID: 12690
		TopToBottom,
		/// <summary>
		/// Specifies that text in the parent object shall flow from top to bottom vertically,
		/// then left to right horizontally on the page.
		/// This flow is also rotated such that all text is rotated 90 degrees when displayed on a page.
		/// </summary>      
		// Token: 0x04003193 RID: 12691
		LeftToRightRotated,
		/// <summary>
		/// Specifies that text in the parent object shall flow from left to right horizontally,
		/// then top to bottom vertically on the page.
		/// This flow is also rotated such that any East Asian text shall be rotated 270 degrees when displayed on a page.
		/// </summary>
		// Token: 0x04003194 RID: 12692
		TopToBottomRotated,
		/// <summary>
		/// Specifies that text in the parent object shall flow from right to left horizontally, 
		/// then top to bottom vertically on the page.
		/// </summary>
		// Token: 0x04003195 RID: 12693
		RightToLeft,
		/// <summary>
		/// Specifies that text in the parent object shall flow from top to bottom vertically, 
		/// then right to left horizontally on the page.
		/// This flow is also rotated such that all text is rotated 90 degrees when displayed on a page.
		/// </summary>
		// Token: 0x04003196 RID: 12694
		RightToLeftRotated
	}
}
