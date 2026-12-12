using System;

namespace Spire.Pdf.Graphics.Images.Metafiles
{
	// Token: 0x02000E46 RID: 3654
	internal enum ObjectRegionInitState
	{
		/// <summary>
		/// Region is from rectangle.
		/// </summary>
		// Token: 0x0400574B RID: 22347
		Rectangle = 268435456,
		/// <summary>
		/// Region is from graphics path.
		/// </summary>
		// Token: 0x0400574C RID: 22348
		GraphpicsPath,
		/// <summary>
		/// Region is empty.
		/// </summary>
		// Token: 0x0400574D RID: 22349
		Empty,
		/// <summary>
		/// Region is infinity.
		/// </summary>
		// Token: 0x0400574E RID: 22350
		Infinity
	}
}
