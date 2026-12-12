using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Specifies the text rendering mode.
	/// </summary>
	// Token: 0x02000F15 RID: 3861
	[Flags]
	internal enum TextRenderingMode
	{
		/// <summary>
		/// Fill text.
		/// </summary>
		// Token: 0x04005E7B RID: 24187
		Fill = 0,
		/// <summary>
		/// Stroke text.
		/// </summary>
		// Token: 0x04005E7C RID: 24188
		Stroke = 1,
		/// <summary>
		/// Fill, then stroke text.
		/// </summary>
		// Token: 0x04005E7D RID: 24189
		FillStroke = 2,
		/// <summary>
		/// Neither fill nor stroke text (invisible).
		/// </summary>
		// Token: 0x04005E7E RID: 24190
		None = 3,
		/// <summary>
		/// The flag showing that the text should be a part of a clipping path.
		/// </summary>
		// Token: 0x04005E7F RID: 24191
		ClipFlag = 4,
		/// <summary>
		/// Fill text and add to path for clipping (see above).
		/// </summary>
		// Token: 0x04005E80 RID: 24192
		ClipFill = 4,
		/// <summary>
		/// Stroke text and add to path for clipping.
		/// </summary>
		// Token: 0x04005E81 RID: 24193
		ClipStroke = 5,
		/// <summary>
		/// Fill, then stroke text and add to path for clipping.
		/// </summary>
		// Token: 0x04005E82 RID: 24194
		ClipFillStroke = 6,
		/// <summary>
		/// Add text to path for clipping.
		/// </summary>
		// Token: 0x04005E83 RID: 24195
		Clip = 7
	}
}
