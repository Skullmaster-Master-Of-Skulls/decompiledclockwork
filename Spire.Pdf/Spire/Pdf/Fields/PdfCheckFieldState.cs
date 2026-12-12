using System;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents states of the check field.
	/// </summary>
	// Token: 0x020000A6 RID: 166
	internal enum PdfCheckFieldState
	{
		/// <summary>
		/// Indicated unchecked/unpressed state.
		/// </summary>
		// Token: 0x040005CE RID: 1486
		Unchecked,
		/// <summary>
		/// Indicated checked unpressed state.
		/// </summary>
		// Token: 0x040005CF RID: 1487
		Checked,
		/// <summary>
		/// Indicated pressed unchecked state.
		/// </summary>
		// Token: 0x040005D0 RID: 1488
		PressedUnchecked,
		/// <summary>
		/// Indicated pressed checked state.
		/// </summary>
		// Token: 0x040005D1 RID: 1489
		PressedChecked
	}
}
