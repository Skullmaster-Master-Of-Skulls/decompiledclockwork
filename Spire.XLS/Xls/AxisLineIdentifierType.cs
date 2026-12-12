using System;

namespace Spire.Xls
{
	/// <summary>
	/// Axis line indentifier type.
	/// </summary>
	// Token: 0x020000B5 RID: 181
	public enum AxisLineIdentifierType
	{
		/// <summary>
		/// The axis line itself.
		/// </summary>
		// Token: 0x04000746 RID: 1862
		AxisLineItself,
		/// <summary>
		/// Major grid line along the axis.
		/// </summary>
		// Token: 0x04000747 RID: 1863
		MajorGridLine,
		/// <summary>
		/// Minor grid line along the axis.
		/// </summary>
		// Token: 0x04000748 RID: 1864
		MinorGridLine,
		/// <summary>
		/// Walls or floor -- walls if parent axis is type 0 or 2;
		/// floor if parent axis is type 1.
		/// </summary>
		// Token: 0x04000749 RID: 1865
		WallsOrFloor
	}
}
