using System;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Horizontal alignment for padding layout renderers.
	/// </summary>
	// Token: 0x02000101 RID: 257
	public enum PaddingHorizontalAlignment
	{
		/// <summary>
		/// When layout text is too long, align it to the left
		/// (remove characters from the right).
		/// </summary>
		// Token: 0x04000212 RID: 530
		Left,
		/// <summary>
		/// When layout text is too long, align it to the right
		/// (remove characters from the left).
		/// </summary>
		// Token: 0x04000213 RID: 531
		Right
	}
}
