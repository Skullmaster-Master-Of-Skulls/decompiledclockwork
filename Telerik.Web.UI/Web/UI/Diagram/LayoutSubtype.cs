using System;

namespace Telerik.Web.UI.Diagram
{
	/// <summary>
	/// The subtype further defines the layout type by specifying in greater detail the behaviour expected by the layout algorithm.
	/// </summary>
	// Token: 0x0200025C RID: 604
	public enum LayoutSubtype
	{
		/// <summary>
		/// tree layout specific subtype. The tree is arranged with the root at the top and its children downwards.
		/// </summary>
		// Token: 0x040005C7 RID: 1479
		Down,
		/// <summary>
		/// tree layout specific subtype. The tree is arranged with the root at the bottom and its children upwards.
		/// </summary>
		// Token: 0x040005C8 RID: 1480
		Up,
		/// <summary>
		/// tree layout specific subtype. The tree is arranged with the root at the left and its children sideways to the right.
		/// </summary>
		// Token: 0x040005C9 RID: 1481
		Left,
		/// <summary>
		/// tree layout specific subtype. The tree is arranged with the root at the right and its children sideways to the left.
		/// </summary>
		// Token: 0x040005CA RID: 1482
		Right,
		/// <summary>
		/// tree layout specific subtype. The root sits at the center and its children are spread equally to the left and right.
		/// </summary>
		// Token: 0x040005CB RID: 1483
		MindmapHorizontal,
		/// <summary>
		/// tree layout specific subtype. The root sits at the center and its children are spread equally above and below.
		/// </summary>
		// Token: 0x040005CC RID: 1484
		MindmapVertical,
		/// <summary>
		/// tree layout specific subtype. The root sits at the center and its children are spread radially around.
		/// </summary>
		// Token: 0x040005CD RID: 1485
		Radial,
		/// <summary>
		/// tree layout specific subtype. A special version of the tree-down layout where the grand-children (and iteratively) are arranged vertically while the direct children are arranged horizontally. This arrangement has the advantage that it doesn't spread as much as the classic tree-down layout. See below for a concrete example.
		/// </summary>
		// Token: 0x040005CE RID: 1486
		TipOver,
		/// <summary>
		/// layered layout specific subtype. The preferred direction of the links is horizontal.
		/// </summary>
		// Token: 0x040005CF RID: 1487
		Horizontal,
		/// <summary>
		/// layered layout specific subtype. The preferred direction of the links is vertical.
		/// </summary>
		// Token: 0x040005D0 RID: 1488
		Vertical
	}
}
