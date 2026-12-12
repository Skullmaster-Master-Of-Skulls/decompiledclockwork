using System;

namespace Spire.Doc.Rendering
{
	// Token: 0x0200054A RID: 1354
	internal enum DrawingTextDirection
	{
		/// <summary>
		/// 从左到右,字符不旋转.
		/// </summary>
		// Token: 0x040036BA RID: 14010
		Horizontal,
		/// <summary>
		/// 从左到右,东亚字符旋转270.
		/// </summary>
		// Token: 0x040036BB RID: 14011
		HorizontalEastAsiaRotation,
		/// <summary>
		///  从右到左,垂直排列,英文字符旋转90.
		/// </summary>
		// Token: 0x040036BC RID: 14012
		Vertical = 3,
		/// <summary>
		/// 从上到下,所有字符旋转90.
		/// </summary>
		// Token: 0x040036BD RID: 14013
		TopToBottom,
		/// <summary>
		/// 从下到上,所有字符旋转270.
		///             </summary>
		// Token: 0x040036BE RID: 14014
		BottomToTop,
		/// <summary>
		/// 从右到左,字符不旋转.
		/// </summary>
		// Token: 0x040036BF RID: 14015
		RightToLeft
	}
}
