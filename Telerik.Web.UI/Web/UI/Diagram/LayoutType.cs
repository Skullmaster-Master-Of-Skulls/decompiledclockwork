using System;

namespace Telerik.Web.UI.Diagram
{
	/// <summary>
	/// The type of the layout algorythm to use.
	/// </summary>
	// Token: 0x0200025D RID: 605
	public enum LayoutType
	{
		/// <summary>
		/// organizes a diagram in a hierarchical way and is typically used in organizational representations.
		/// </summary>
		// Token: 0x040005D2 RID: 1490
		Tree,
		/// <summary>
		/// The force-directed layout algorithm (also known as the spring-embedder algorithm) is based on a physical simulation of forces acting on the nodes whereby the links define whether two nodes act upon each other. Each link effectively is like a spring embedded in the diagram. The simulation attempts to find a minimum energy state in such a way that the springs are in their base-state and thus do not pull or push any (linked) node.
		/// </summary>
		// Token: 0x040005D3 RID: 1491
		Force,
		/// <summary>
		/// Layered graph layout is a type of graph layout in which the nodes of a (directed) graph are drawn in horizontal or vertical layers with the links directed in the complementary direction. It is also known as Sugiyama or hierarchical graph layout. When the graph is a tree the layout reduces to a standard tree layout and thus can be considered as an extension to the classic tree layout.
		/// </summary>
		// Token: 0x040005D4 RID: 1492
		Layered
	}
}
