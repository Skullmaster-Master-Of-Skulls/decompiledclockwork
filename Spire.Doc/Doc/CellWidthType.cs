using System;

namespace Spire.Doc
{
	/// <summary>
	/// Specifies preferred width type
	/// </summary>
	// Token: 0x020000C6 RID: 198
	public enum CellWidthType
	{
		/// <summary>
		/// No preferred width is specified.
		/// The width is derived from other table measurements where a preferred size is specified, 
		/// as well as from the size of the table contents, and the constraining size of the
		/// container of the table.
		/// </summary>
		// Token: 0x04000BF4 RID: 3060
		Auto = 1,
		/// <summary>
		/// Preferred table width specified in percentage
		/// </summary>
		// Token: 0x04000BF5 RID: 3061
		Percentage,
		/// <summary>
		/// Preferred table width specified in points
		/// </summary>
		// Token: 0x04000BF6 RID: 3062
		Point
	}
}
