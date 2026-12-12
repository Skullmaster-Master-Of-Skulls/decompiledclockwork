using System;

namespace Spire.Xls
{
	/// <summary>
	/// Reading order types.
	/// </summary>
	// Token: 0x020000AA RID: 170
	[Flags]
	public enum ReadingOrderType
	{
		/// <summary>
		/// Represents the Context reading order type.
		/// </summary>
		// Token: 0x04000713 RID: 1811
		Context = 0,
		/// <summary>
		/// Represents the LeftToRight reading order type.
		/// </summary>
		// Token: 0x04000714 RID: 1812
		LeftToRight = 1,
		/// <summary>
		/// Represents the RightToLeft reading order type.
		/// </summary>
		// Token: 0x04000715 RID: 1813
		RightToLeft = 2
	}
}
