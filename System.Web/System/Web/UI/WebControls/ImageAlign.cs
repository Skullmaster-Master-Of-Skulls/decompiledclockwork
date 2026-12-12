using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the alignment of an image in relation to the text of a Web page.</summary>
	// Token: 0x02000441 RID: 1089
	public enum ImageAlign
	{
		/// <summary>The alignment is not set.</summary>
		// Token: 0x0400219C RID: 8604
		NotSet,
		/// <summary>The image is aligned on the left edge of the Web page with text wrapping on the right.</summary>
		// Token: 0x0400219D RID: 8605
		Left,
		/// <summary>The image is aligned on the right edge of the Web page with text wrapping on the left.</summary>
		// Token: 0x0400219E RID: 8606
		Right,
		/// <summary>The lower edge of the image is aligned with the lower edge of the first line of text.</summary>
		// Token: 0x0400219F RID: 8607
		Baseline,
		/// <summary>The upper edge of the image is aligned with the upper edge of the highest element on the same line.</summary>
		// Token: 0x040021A0 RID: 8608
		Top,
		/// <summary>The middle of the image is aligned with the lower edge of the first line of text.</summary>
		// Token: 0x040021A1 RID: 8609
		Middle,
		/// <summary>The lower edge of the image is aligned with the lower edge of the first line of text.</summary>
		// Token: 0x040021A2 RID: 8610
		Bottom,
		/// <summary>The lower edge of the image is aligned with the lower edge of the largest element on the same line.</summary>
		// Token: 0x040021A3 RID: 8611
		AbsBottom,
		/// <summary>The middle of the image is aligned with the middle of the largest element on the same line.</summary>
		// Token: 0x040021A4 RID: 8612
		AbsMiddle,
		/// <summary>The upper edge of the image is aligned with the upper edge of the highest text on the same line.</summary>
		// Token: 0x040021A5 RID: 8613
		TextTop
	}
}
