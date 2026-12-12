using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// Specifies type of the section break code.
	/// </summary>
	// Token: 0x020004AF RID: 1199
	public enum SectionBreakType
	{
		/// <summary>
		/// Specifies no break code.
		/// </summary>
		// Token: 0x040030F1 RID: 12529
		NoBreak,
		/// <summary>
		/// The section starts from a new column.
		/// </summary>
		// Token: 0x040030F2 RID: 12530
		NewColumn,
		/// <summary>
		/// The section starts from a new page. 
		/// </summary>
		// Token: 0x040030F3 RID: 12531
		NewPage,
		/// <summary>
		/// The section starts on a new even page. 
		/// </summary>
		// Token: 0x040030F4 RID: 12532
		EvenPage,
		/// <summary>
		/// The section starts on a new odd page. 
		/// </summary>
		// Token: 0x040030F5 RID: 12533
		Oddpage
	}
}
