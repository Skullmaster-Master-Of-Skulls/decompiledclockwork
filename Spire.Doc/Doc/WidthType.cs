using System;

namespace Spire.Doc
{
	/// <summary>
	/// The TableWidthType enum specifies how the preferred width for a table,
	/// table indent, table cell, cell margin, or cell spacing is defined.
	/// </summary>
	// Token: 0x020000E2 RID: 226
	public enum WidthType
	{
		/// <summary>
		/// No Preffered Width
		/// </summary>
		// Token: 0x04000CB5 RID: 3253
		None,
		/// <summary>
		/// No preferred width is specified.
		/// The width is derived from other table measurements where a preferred size is specified, 
		/// as well as from the size of the table contents, and the constraining size of the
		/// container of the table.
		/// </summary>
		// Token: 0x04000CB6 RID: 3254
		Auto,
		/// <summary>
		/// When specifying the preferred width of a portion of a table,
		/// such as a cell, spacing or indent, the percentage is relative
		/// to the width of the entire table.
		/// When specifying the preferred width of an entire table, 
		/// the percentage is relative to the width of the page, 
		/// less any margin or gutter space. Alternatively, 
		/// if the table is nested inside another table, 
		/// the percentage is relative to the width of the cell 
		/// in the containing table, less cell margins.
		/// </summary>
		// Token: 0x04000CB7 RID: 3255
		Percentage,
		/// <summary>
		/// The preferred width of the table, indent, cell, 
		/// cell margin, or cell spacing is an absolute width measured in twips.
		/// </summary>
		// Token: 0x04000CB8 RID: 3256
		Twip
	}
}
