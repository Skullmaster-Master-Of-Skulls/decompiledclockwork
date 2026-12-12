using System;

namespace Spire.Doc
{
	/// <summary>
	/// Paragraph line spacing rule
	/// </summary>
	// Token: 0x020000BA RID: 186
	public enum LineSpacingRule
	{
		/// <summary>
		/// The line spacing can be greater than or equal to, but never less than,
		/// the value specified in the LineSpacing property. 
		/// </summary>
		// Token: 0x04000AC8 RID: 2760
		AtLeast,
		/// <summary>
		/// The line spacing never changes from the value specified in the LineSpacing property, 
		/// even if a larger font is used within the paragraph. 
		/// </summary>
		// Token: 0x04000AC9 RID: 2761
		Exactly,
		/// <summary>
		/// The line spacing is specified in the LineSpacing property as the number of lines. 
		/// One line equals 12 points. 
		/// </summary>
		// Token: 0x04000ACA RID: 2762
		Multiple
	}
}
