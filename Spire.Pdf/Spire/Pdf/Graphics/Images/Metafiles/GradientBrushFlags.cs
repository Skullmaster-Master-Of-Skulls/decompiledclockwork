using System;

namespace Spire.Pdf.Graphics.Images.Metafiles
{
	/// <summary>
	/// Flags for a linear gradient brush.
	/// </summary>
	// Token: 0x02000E43 RID: 3651
	[Flags]
	internal enum GradientBrushFlags
	{
		/// <summary>
		/// Minimal data are present.
		/// </summary>
		// Token: 0x04005731 RID: 22321
		Default = 0,
		/// <summary>
		/// The brush applies a transformation matrix to the source image.
		/// </summary>
		// Token: 0x04005732 RID: 22322
		Matrix = 2,
		/// <summary>
		/// The brush contains a ColorBlend object for use with its InterpolationColors property.
		/// </summary>
		// Token: 0x04005733 RID: 22323
		ColorBlend = 4,
		/// <summary>
		/// The brush contains a Blend object for use with its Blend property.
		/// </summary>
		// Token: 0x04005734 RID: 22324
		Blend = 8,
		/// <summary>
		/// The brush has a non-default value for the FocusScales property.
		/// </summary>
		// Token: 0x04005735 RID: 22325
		FocusScales = 64,
		/// <summary>
		/// The brush uses gamma correction.
		/// </summary>
		// Token: 0x04005736 RID: 22326
		GammaCorrection = 128
	}
}
