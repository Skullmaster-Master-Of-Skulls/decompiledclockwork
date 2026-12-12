using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available rendering style of the 3D artwork. 
	/// </summary>
	// Token: 0x020000D0 RID: 208
	public enum Pdf3DRenderStyle
	{
		/// <summary>
		/// Displays textured and lit geometric shapes. In the case of artwork 
		/// that conforms to the Universal 3D File Format specification, these 
		/// shapes are triangles.
		/// </summary>
		// Token: 0x040006BE RID: 1726
		Solid,
		/// <summary>
		/// Displays textured and lit geometric shapes (triangles) with single 
		/// color edges on top of them.
		/// </summary>
		// Token: 0x040006BF RID: 1727
		SolidWireframe,
		/// <summary>
		/// Displays textured and lit geometric shapes (triangles) with an added 
		/// level of transparency.
		/// </summary>
		// Token: 0x040006C0 RID: 1728
		Transparent,
		/// <summary>
		/// Displays textured and lit geometric shapes (triangles) with an added 
		/// level of transparency, with single color opaque edges on top of it.
		/// </summary>
		// Token: 0x040006C1 RID: 1729
		TransparentWireframe,
		/// <summary>
		/// Displays the bounding box edges of each node, aligned with the axes 
		/// of the local coordinate space for that node.
		/// </summary>
		// Token: 0x040006C2 RID: 1730
		BoundingBox,
		/// <summary>
		/// Displays bounding boxes faces of each node, aligned with the axes of 
		/// the local coordinate space for that node, with an added level of transparency.
		/// </summary>
		// Token: 0x040006C3 RID: 1731
		TransparentBoundingBox,
		/// <summary>
		/// Displays bounding boxes edges and faces of each node, aligned with the axes of 
		/// the local coordinate space for that node, with an added level of transparency.
		/// </summary>
		// Token: 0x040006C4 RID: 1732
		TransparentBoundingBoxOutline,
		/// <summary>
		/// Displays only edges in a single color.
		/// </summary>
		// Token: 0x040006C5 RID: 1733
		Wireframe,
		/// <summary>
		/// Displays only edges, though interpolates their color between their two vertices 
		/// and applies lighting.
		/// </summary>
		// Token: 0x040006C6 RID: 1734
		ShadedWireframe,
		/// <summary>
		/// Displays edges in a single color, though removes back-facing and obscured edges.
		/// </summary>
		// Token: 0x040006C7 RID: 1735
		HiddenWireframe,
		/// <summary>
		/// Displays only vertices in a single color.
		/// </summary>
		// Token: 0x040006C8 RID: 1736
		Vertices,
		/// <summary>
		/// Displays only vertices, though uses their vertex color and applies lighting.
		/// </summary>
		// Token: 0x040006C9 RID: 1737
		ShadedVertices,
		/// <summary>
		/// Displays silhouette edges with surfaces, removes obscured lines.
		/// </summary>
		// Token: 0x040006CA RID: 1738
		Illustration,
		/// <summary>
		/// Displays silhouette edges with lit and textured surfaces, removes obscured lines.
		/// </summary>
		// Token: 0x040006CB RID: 1739
		SolidOutline,
		/// <summary>
		/// Displays silhouette edges with lit and textured surfaces and an additional emissive 
		/// term to remove poorly lit areas of the artwork.
		/// </summary>
		// Token: 0x040006CC RID: 1740
		ShadedIllustration
	}
}
