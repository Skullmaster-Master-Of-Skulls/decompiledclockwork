using System;

namespace Spire.Xls
{
	/// <summary>
	/// The Comparison operator for conditional formatting in Excel.
	/// </summary>
	// Token: 0x0200008F RID: 143
	public enum ComparisonOperatorType
	{
		/// <summary>
		///             Represents no option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x0400064B RID: 1611
		None,
		/// <summary>
		///             Represents between option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x0400064C RID: 1612
		Between,
		/// <summary>
		///             Represents not between option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x0400064D RID: 1613
		NotBetween,
		/// <summary>
		///             Represents equal to option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x0400064E RID: 1614
		Equal,
		/// <summary>
		///             Represents not equal to option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x0400064F RID: 1615
		NotEqual,
		/// <summary>
		///             Represents greater than option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x04000650 RID: 1616
		Greater,
		/// <summary>
		///             Represents less than option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x04000651 RID: 1617
		Less,
		/// <summary>
		///             Represents greater than or equal to option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x04000652 RID: 1618
		GreaterOrEqual,
		/// <summary>
		///             Represents less than or equal to option for comparison in conditional formatting.
		/// </summary>
		// Token: 0x04000653 RID: 1619
		LessOrEqual
	}
}
