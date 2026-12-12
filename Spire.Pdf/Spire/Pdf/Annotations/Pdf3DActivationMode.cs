using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available modes for activating a 3D annotation. 
	/// </summary>
	// Token: 0x020000C9 RID: 201
	public enum Pdf3DActivationMode
	{
		/// <summary>
		/// Represents that the annotation should be activated as soon as the page containing 
		/// the annotation is opened.
		/// </summary>
		// Token: 0x04000699 RID: 1689
		PageOpen,
		/// <summary>
		/// Represents that the annotation should be activated as soon as any part of the page 
		/// containing the annotation becomes visible.
		/// </summary>
		// Token: 0x0400069A RID: 1690
		PageVisible,
		/// <summary>
		/// Represents that the annotation should remain inactive until explicitly activated 
		/// by a script or user action.
		/// </summary>
		// Token: 0x0400069B RID: 1691
		ExplicitActivation
	}
}
