using System;

namespace Spire.Xls
{
	/// <summary>
	/// Defines the possible settings for vertical alignment of a run of text.
	/// This is used to get superscript or subscript text without altering the
	/// font size properties of the rest of the text run.
	/// </summary>
	// Token: 0x020000DA RID: 218
	public enum FontVertialAlignmentType
	{
		/// <summary>
		/// Returns the text in this run to the baseline, default,
		/// alignment, and returns it to the original font size.
		/// </summary>
		// Token: 0x040008AF RID: 2223
		Baseline,
		/// <summary>
		/// Specifies that this text should be superscript. Raises the text in this
		/// run above the baseline and changes it to a smaller size, if a smaller
		/// size is available.
		/// </summary>
		// Token: 0x040008B0 RID: 2224
		Superscript,
		/// <summary>
		/// Specifies that this text should be subscript. Lowers the text in this
		/// run below the baseline and changes it to a smaller size, if a smaller
		/// size is available.
		/// </summary>
		// Token: 0x040008B1 RID: 2225
		Subscript
	}
}
