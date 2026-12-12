using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available animation style for rendering the 3D artwork. 
	/// </summary>
	// Token: 0x020000D1 RID: 209
	public enum PDF3DAnimationType
	{
		/// <summary>
		/// Represents that the Keyframe animations should not be driven directly by 
		/// the viewer application. This value is used by documents that are intended 
		/// to drive animations through an alternate means, such as JavaScript.
		/// </summary>
		// Token: 0x040006CE RID: 1742
		None,
		/// <summary>
		/// Represents that the Keyframe animations are driven linearly from beginning to end. 
		/// This animation style results in a repetitive playthrough of the animation, 
		/// such as in a walking motion.
		/// </summary>
		// Token: 0x040006CF RID: 1743
		Linear,
		/// <summary>
		/// Represents that the Keyframe animations should oscillate along their time range. 
		/// This animation style results in a back-and-forth playing of the animation, 
		/// such as exploding or collapsing parts.
		/// </summary>
		// Token: 0x040006D0 RID: 1744
		Oscillating
	}
}
