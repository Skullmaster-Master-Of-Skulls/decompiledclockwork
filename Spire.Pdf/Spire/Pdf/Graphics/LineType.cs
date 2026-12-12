using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Break type of the line.
	/// </summary>
	// Token: 0x02000F25 RID: 3877
	[Flags]
	public enum LineType
	{
		/// <summary>
		/// Unknown type line.
		/// </summary>
		// Token: 0x04005EE6 RID: 24294
		None = 0,
		/// <summary>
		/// The line has new line symbol.
		/// </summary>
		// Token: 0x04005EE7 RID: 24295
		NewLineBreak = 1,
		/// <summary>
		/// layout break.
		/// </summary>
		// Token: 0x04005EE8 RID: 24296
		LayoutBreak = 2,
		/// <summary>
		/// The line is the first in the paragraph.
		/// </summary>
		// Token: 0x04005EE9 RID: 24297
		FirstParagraphLine = 4,
		/// <summary>
		/// The line is the last in the paragraph.
		/// </summary>
		// Token: 0x04005EEA RID: 24298
		LastParagraphLine = 8
	}
}
