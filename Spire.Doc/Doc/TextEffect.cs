using System;

namespace Spire.Doc
{
	/// <summary>
	/// Animation effect for text.
	/// </summary>
	// Token: 0x020000B0 RID: 176
	public enum TextEffect
	{
		/// <summary>
		/// specifies no animation.
		/// </summary>
		// Token: 0x04000A7D RID: 2685
		None,
		/// <summary>
		/// Specifies that this text shall be surrounded by a border consisting of a series of
		/// colored lights, which constantly change colors in sequence.
		/// </summary>
		// Token: 0x04000A7E RID: 2686
		LasVegasLights,
		/// <summary>
		/// Specifies that this text shall be surrounded by a background 
		/// color which alternates between black and white.
		/// </summary>
		// Token: 0x04000A7F RID: 2687
		BlinkingBackground,
		/// <summary>
		/// Specifies that this text shall have a background consisting of a random pattern of
		/// colored lights, which constantly change colors in sequence.
		/// </summary>
		// Token: 0x04000A80 RID: 2688
		SparkleText,
		/// <summary>
		/// Specifies that this text shall be surrounded by an animated black dashed line border.
		/// </summary>
		// Token: 0x04000A81 RID: 2689
		MarchingBlackAnts,
		/// <summary>
		/// Specifies that this text shall be surrounded by an animated red dashed line border.
		/// </summary>
		// Token: 0x04000A82 RID: 2690
		MarchingRedAnts,
		/// <summary>
		/// Specifies that this text shall be animated by alternating between normal and blurry states.
		/// </summary>
		// Token: 0x04000A83 RID: 2691
		Shimmer
	}
}
