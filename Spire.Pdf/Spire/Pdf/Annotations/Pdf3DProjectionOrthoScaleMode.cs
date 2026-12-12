using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available Ortho projection scaling mode of the 3D annotation.
	/// </summary>
	// Token: 0x020000CE RID: 206
	public enum Pdf3DProjectionOrthoScaleMode
	{
		/// <summary>
		/// Scale to fit the width of the annotation.
		/// </summary>
		// Token: 0x040006B5 RID: 1717
		Width,
		/// <summary>
		/// Scale to fit the height of the annotation.
		/// </summary>
		// Token: 0x040006B6 RID: 1718
		Height,
		/// <summary>
		/// Scale to fit the lesser of width or height of the annotation.
		/// </summary>
		// Token: 0x040006B7 RID: 1719
		Min,
		/// <summary>
		/// Scale to fit the greater of width or height of the annotation.
		/// </summary>
		// Token: 0x040006B8 RID: 1720
		Max,
		/// <summary>
		/// No scaling should occur due to binding.
		/// </summary>
		// Token: 0x040006B9 RID: 1721
		Absolute
	}
}
