using System;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     Bit masks of the flags field in a composite glyph.
	/// </summary>
	// Token: 0x02001612 RID: 5650
	internal struct BitMasks
	{
		// Token: 0x04003D7A RID: 15738
		public const short Arg1And2AreWords = 1;

		// Token: 0x04003D7B RID: 15739
		public const short ArgsAreXYValues = 2;

		// Token: 0x04003D7C RID: 15740
		public const short RoundXYToGrid = 4;

		// Token: 0x04003D7D RID: 15741
		public const short WeHaveAScale = 8;

		// Token: 0x04003D7E RID: 15742
		public const short MoreComponents = 32;

		// Token: 0x04003D7F RID: 15743
		public const short WeHaveAnXAndYScale = 64;

		// Token: 0x04003D80 RID: 15744
		public const short WeHaveATwoByTwo = 128;

		// Token: 0x04003D81 RID: 15745
		public const short WeHaveInstructions = 256;

		// Token: 0x04003D82 RID: 15746
		public const short UseMyMetrics = 512;

		// Token: 0x04003D83 RID: 15747
		public const short OverlapCompound = 1024;

		// Token: 0x04003D84 RID: 15748
		public const short ScaledComponentOffset = 2048;

		// Token: 0x04003D85 RID: 15749
		public const short UnscaleComponentOffset = 4096;
	}
}
