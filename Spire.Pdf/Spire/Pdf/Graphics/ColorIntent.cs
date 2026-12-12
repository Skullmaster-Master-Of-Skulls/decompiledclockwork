using System;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000F1B RID: 3867
	internal enum ColorIntent
	{
		/// <summary>
		/// Colors are represented solely with respect to the light source;
		/// no correction is made for the output mediums white point
		/// (such as the color of unprinted paper).
		/// </summary>
		// Token: 0x04005E9C RID: 24220
		AbsoluteColorimetric,
		/// <summary>
		/// Colors are represented with respect to the combination of
		/// the light source and the output mediums white point
		/// (such as the color of unprinted paper).
		/// </summary>
		// Token: 0x04005E9D RID: 24221
		RelativeColorimetric,
		/// <summary>
		/// Colors are represented in a manner that preserves
		/// or emphasizes saturation.
		/// </summary>
		// Token: 0x04005E9E RID: 24222
		Saturation,
		/// <summary>
		/// Colors are represented in a manner that provides a pleasing
		/// perceptual appearance.
		/// </summary>
		// Token: 0x04005E9F RID: 24223
		Perceptual
	}
}
