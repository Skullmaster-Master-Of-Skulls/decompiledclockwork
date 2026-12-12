using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available styles for applying light to 3D artwork. 
	/// </summary>
	// Token: 0x020000CC RID: 204
	public enum Pdf3DLightingStyle
	{
		/// <summary>
		/// The Lights as specified in the 3D artwork.
		/// </summary>
		// Token: 0x040006A5 RID: 1701
		Artwork,
		/// <summary>
		/// The lighting specified in the 3D artwork is ignored.
		/// </summary>
		// Token: 0x040006A6 RID: 1702
		None,
		/// <summary>
		/// Three blue-grey infinite lights.
		/// </summary>
		// Token: 0x040006A7 RID: 1703
		White,
		/// <summary>
		/// Three light-grey infinite lights.
		/// </summary>
		// Token: 0x040006A8 RID: 1704
		Day,
		/// <summary>
		/// One yellow, one aqua, and one blue infinite light.
		/// </summary>
		// Token: 0x040006A9 RID: 1705
		Night,
		/// <summary>
		/// Three grey infinite lights.
		/// </summary>
		// Token: 0x040006AA RID: 1706
		Hard,
		/// <summary>
		/// One red, one green, and one blue infinite light.
		/// </summary>
		// Token: 0x040006AB RID: 1707
		Primary,
		/// <summary>
		/// Three blue infinite lights.
		/// </summary>
		// Token: 0x040006AC RID: 1708
		Blue,
		/// <summary>
		/// Three red infinite lights.
		/// </summary>
		// Token: 0x040006AD RID: 1709
		Red,
		/// <summary>
		/// Six grey infinite lights aligned with the major axes.
		/// </summary>
		// Token: 0x040006AE RID: 1710
		Cube,
		/// <summary>
		/// Three grey infinite lights and one light attached to the camera.
		/// </summary>
		// Token: 0x040006AF RID: 1711
		CAD,
		/// <summary>
		/// Single infinite light attached to the camera.
		/// </summary>
		// Token: 0x040006B0 RID: 1712
		Headlamp
	}
}
