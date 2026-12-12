using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// ttf composite glyph flags.
	/// </summary>
	// Token: 0x02000F02 RID: 3842
	[Flags]
	internal enum TtfCompositeGlyphFlags : ushort
	{
		/// <summary>
		/// The ARG_1_AND_2_ARE_WORDS.
		/// </summary>
		// Token: 0x04005E0E RID: 24078
		ARG_1_AND_2_ARE_WORDS = 1,
		/// <summary>
		/// The ARGS_ARE_XY_VALUES.
		/// </summary>
		// Token: 0x04005E0F RID: 24079
		ARGS_ARE_XY_VALUES = 2,
		/// <summary>
		/// The ROUND_XY_TO_GRID.
		/// </summary>
		// Token: 0x04005E10 RID: 24080
		ROUND_XY_TO_GRID = 4,
		/// <summary>
		/// The WE_HAVE_A_SCALE.
		/// </summary>
		// Token: 0x04005E11 RID: 24081
		WE_HAVE_A_SCALE = 8,
		/// <summary>
		/// The RESERVED.
		/// </summary>
		// Token: 0x04005E12 RID: 24082
		RESERVED = 16,
		/// <summary>
		/// The MORE_COMPONENTS.
		/// </summary>
		// Token: 0x04005E13 RID: 24083
		MORE_COMPONENTS = 32,
		/// <summary>
		/// The WE_HAVE_AN_X_AND_Y_SCALE.
		/// </summary>
		// Token: 0x04005E14 RID: 24084
		WE_HAVE_AN_X_AND_Y_SCALE = 64,
		/// <summary>
		/// The WE_HAVE_A_TWO_BY_TWO.
		/// </summary>
		// Token: 0x04005E15 RID: 24085
		WE_HAVE_A_TWO_BY_TWO = 128,
		/// <summary>
		/// The WE_HAVE_INSTRUCTIONS.
		/// </summary>
		// Token: 0x04005E16 RID: 24086
		WE_HAVE_INSTRUCTIONS = 256,
		/// <summary>
		/// The USE_MY_METRICS.
		/// </summary>
		// Token: 0x04005E17 RID: 24087
		USE_MY_METRICS = 512
	}
}
