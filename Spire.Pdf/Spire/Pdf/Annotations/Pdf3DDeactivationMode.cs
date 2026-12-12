using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available modes for deactivating a 3D annotation. 
	/// </summary>
	// Token: 0x020000CA RID: 202
	public enum Pdf3DDeactivationMode
	{
		/// <summary>
		/// Represents that the annotation should be deactivated as soon as the page is closed.
		/// </summary>
		// Token: 0x0400069D RID: 1693
		PageClose,
		/// <summary>
		/// Represents that the annotation should be deactivated as soon as the page containing 
		/// the annotation becomes invisible.
		/// </summary>
		// Token: 0x0400069E RID: 1694
		PageInvisible,
		/// <summary>
		/// Represents that the annotation should remain active until explicitly deactivated by a 
		/// script or user action.
		/// </summary>
		// Token: 0x0400069F RID: 1695
		ExplicitDeactivation
	}
}
