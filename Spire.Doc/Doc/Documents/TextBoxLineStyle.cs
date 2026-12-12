using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specify object's line style
	/// </summary>
	// Token: 0x020004B7 RID: 1207
	public enum TextBoxLineStyle
	{
		/// <summary>
		/// Single line (of width lineWidth)
		/// </summary>
		// Token: 0x0400312C RID: 12588
		Simple,
		/// <summary>
		/// Double lines of equal width
		/// </summary>
		// Token: 0x0400312D RID: 12589
		Double,
		/// <summary>
		/// Double lines, one thick, one thin
		/// </summary>
		// Token: 0x0400312E RID: 12590
		ThickThin,
		/// <summary>
		/// Double lines, reverse order
		/// </summary>
		// Token: 0x0400312F RID: 12591
		ThinThick,
		/// <summary>
		/// Three lines, thin, thick, thin
		/// </summary>
		// Token: 0x04003130 RID: 12592
		Triple
	}
}
