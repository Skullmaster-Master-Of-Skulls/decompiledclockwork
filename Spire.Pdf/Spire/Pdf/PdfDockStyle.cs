using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Specifies the docking style of the page template.
	/// </summary>
	/// <remarks>This enumeration is used in  class.</remarks>
	// Token: 0x02000DD5 RID: 3541
	public enum PdfDockStyle
	{
		/// <summary>
		/// The page template is not docked.
		/// </summary>
		// Token: 0x0400535C RID: 21340
		None,
		/// <summary>
		/// The page template edge is docked to the bottom page's side.
		/// </summary>
		// Token: 0x0400535D RID: 21341
		Bottom,
		/// <summary>
		/// The page template edge is docked to the top page's side.
		/// </summary>
		// Token: 0x0400535E RID: 21342
		Top,
		/// <summary>
		/// The page template edge is docked to the left page's side.
		/// </summary>
		// Token: 0x0400535F RID: 21343
		Left,
		/// <summary>
		/// The page template edge is docked to the right page's side.
		/// </summary>
		// Token: 0x04005360 RID: 21344
		Right,
		/// <summary>
		/// The page template stretch on full page.
		/// </summary>
		// Token: 0x04005361 RID: 21345
		Fill
	}
}
