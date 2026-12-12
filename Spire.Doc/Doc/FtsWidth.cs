using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies preferred width type
	/// </summary>
	// Token: 0x020000C5 RID: 197
	internal enum FtsWidth
	{
		/// <summary>
		/// No Preffered Width
		/// </summary>
		// Token: 0x04000BEF RID: 3055
		None,
		/// <summary>
		/// No preferred width is specified.
		/// The width is derived from other table measurements where a preferred size is specified, 
		/// as well as from the size of the table contents, and the constraining size of the
		/// container of the table.
		/// </summary>
		// Token: 0x04000BF0 RID: 3056
		Auto,
		/// <summary>
		/// Preferred table width specified in percentage
		/// </summary>
		// Token: 0x04000BF1 RID: 3057
		Percentage,
		/// <summary>
		/// Preferred table width specified in points
		/// </summary>
		// Token: 0x04000BF2 RID: 3058
		Point
	}
}
