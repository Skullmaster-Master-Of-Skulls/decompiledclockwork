using System;

namespace Spire.Doc
{
	/// <summary>
	/// This simple type specifies the different meanings of a group of shapes.
	/// </summary>
	// Token: 0x020000D1 RID: 209
	internal enum EditAs
	{
		/// <summary>
		/// The group shape is a normal group of shapes.
		/// </summary>
		// Token: 0x04000C28 RID: 3112
		Group = -1,
		/// <summary>
		/// Specifies that the group represents a bulls-eye diagram.
		/// </summary>
		// Token: 0x04000C29 RID: 3113
		BullSeye,
		/// <summary>
		/// Specifies that the group is a regular group and does not represent a diagram.
		/// </summary>
		// Token: 0x04000C2A RID: 3114
		Canvas,
		/// <summary>
		/// Specifies that the group represents a cycle diagram.
		/// </summary>
		// Token: 0x04000C2B RID: 3115
		Cycle,
		/// <summary>
		/// Specifies that the group represents an organization chart.
		/// </summary>
		// Token: 0x04000C2C RID: 3116
		OrgChart,
		/// <summary>
		/// Specifies that the group represents a radial diagram.
		/// </summary>
		// Token: 0x04000C2D RID: 3117
		Radial,
		/// <summary>
		/// Specifies that the group represents a pyramid diagram.
		/// </summary>
		// Token: 0x04000C2E RID: 3118
		stacked,
		/// <summary>
		/// Specifies that the group represents a Venn diagram.
		/// </summary>
		// Token: 0x04000C2F RID: 3119
		Venn
	}
}
