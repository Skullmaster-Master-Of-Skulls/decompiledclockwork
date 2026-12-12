using System;

namespace Spire.Xls
{
	/// <summary>
	///             Specifies border and diagonal line types in Excel.
	/// </summary>
	// Token: 0x02000067 RID: 103
	public enum BordersLineType
	{
		/// <summary>
		///             Border running from the upper left-hand corner to the lower right of each cell in the range.
		/// </summary>
		// Token: 0x04000274 RID: 628
		DiagonalDown = 5,
		/// <summary>
		///             Border running from the lower left-hand corner to the upper right of each cell in the range.
		/// </summary>
		// Token: 0x04000275 RID: 629
		DiagonalUp,
		/// <summary>
		///             Border at the bottom of the range.
		/// </summary>
		// Token: 0x04000276 RID: 630
		EdgeBottom = 9,
		/// <summary>
		///             Border at the left-hand edge of the range.
		/// </summary>
		// Token: 0x04000277 RID: 631
		EdgeLeft = 7,
		/// <summary>
		///             Border at the right-hand edge of the range.
		/// </summary>
		// Token: 0x04000278 RID: 632
		EdgeRight = 10,
		/// <summary>
		///             Border at the top of the range.
		/// </summary>
		// Token: 0x04000279 RID: 633
		EdgeTop = 8
	}
}
